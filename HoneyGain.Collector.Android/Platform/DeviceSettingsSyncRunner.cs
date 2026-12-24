using System;
using System.Threading;
using System.Threading.Tasks;

using HoneyGain.ImageRuntime.Service;
using HoneyGain.Orchestrator.Client.Configuration;
using HoneyGain.Orchestrator.Client.Service;

namespace HoneyGain.Collector.Android.Platform
{
    /// <summary>
    /// Retrieves server settings hourly while delegating image runs to the background runner.
    /// </summary>
    internal sealed class DeviceSettingsSyncRunner : IBackgroundImageRunner
    {
        private static readonly TimeSpan SettingsSyncInterval = TimeSpan.FromHours(1);

        private readonly IBackgroundImageRunner runner;
        private readonly IOrchestratorClient orchestratorClient;
        private readonly OrchestratorSettings orchestratorSettings;
        private readonly Action<DeviceSettings> applySettings;
        private readonly Action<Exception> reportFailure;

        public DeviceSettingsSyncRunner(
            IBackgroundImageRunner runner,
            IOrchestratorClient orchestratorClient,
            OrchestratorSettings orchestratorSettings,
            Action<DeviceSettings> applySettings,
            Action<Exception> reportFailure)
        {
            ArgumentNullException.ThrowIfNull(runner);
            ArgumentNullException.ThrowIfNull(orchestratorClient);
            ArgumentNullException.ThrowIfNull(orchestratorSettings);
            ArgumentNullException.ThrowIfNull(applySettings);
            ArgumentNullException.ThrowIfNull(reportFailure);

            this.runner = runner;
            this.orchestratorClient = orchestratorClient;
            this.orchestratorSettings = orchestratorSettings;
            this.applySettings = applySettings;
            this.reportFailure = reportFailure;
        }

        public async Task RunContinuouslyAsync(
            HoneyGain.ImageRuntime.Configuration.ImageRuntimeSettings settings,
            CancellationToken cancellationToken)
        {
            using CancellationTokenSource syncCancellation = CancellationTokenSource.CreateLinkedTokenSource(cancellationToken);
            Task syncTask = SyncSettingsAsync(syncCancellation.Token);

            try
            {
                try
                {
                    await runner.RunContinuouslyAsync(settings, cancellationToken).ConfigureAwait(false);
                }
                catch (OperationCanceledException) when (cancellationToken.IsCancellationRequested)
                {
                    // Cancellation ends the background runner.
                }
            }
            finally
            {
                syncCancellation.Cancel();

                try
                {
                    await syncTask.ConfigureAwait(false);
                }
                catch (OperationCanceledException) when (syncCancellation.IsCancellationRequested)
                {
                    // The sync task is cancelled with the enclosing run loop.
                }
            }
        }

        private async Task SyncSettingsAsync(CancellationToken cancellationToken)
        {
            while (true)
            {
                try
                {
                    DeviceSettings deviceSettings = await orchestratorClient
                        .GetDeviceSettingsAsync(orchestratorSettings, cancellationToken)
                        .ConfigureAwait(false);
                    applySettings(deviceSettings);
                }
                catch (OperationCanceledException) when (cancellationToken.IsCancellationRequested)
                {
                    return;
                }
                catch (Exception exception)
                {
                    reportFailure(exception);
                }

                try
                {
                    await Task.Delay(SettingsSyncInterval, cancellationToken).ConfigureAwait(false);
                }
                catch (TaskCanceledException)
                {
                    return;
                }
            }
        }
    }
}
