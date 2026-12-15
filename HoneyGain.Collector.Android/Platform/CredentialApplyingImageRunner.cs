using System;
using System.Threading;
using System.Threading.Tasks;

using HoneyGain.ImageRuntime.Configuration;
using HoneyGain.ImageRuntime.Service;

using HoneyGain.Orchestrator.Client.Configuration;
using HoneyGain.Orchestrator.Client.Service;

namespace HoneyGain.Collector.Android.Platform
{
    /// <summary>
    /// Assigns the orchestrator account and collecting settings to the settings before every image run.
    /// </summary>
    internal sealed class CredentialApplyingImageRunner : IImageRunner
    {
        private readonly IImageRunner runner;
        private readonly IOrchestratorClient orchestratorClient;
        private readonly OrchestratorSettings orchestratorSettings;
        private readonly ICollectingConditionsSource? conditionsSource;
        private readonly Action<DeviceSettings>? deviceSettingsApplied;

        /// <summary>
        /// Initialises a new instance of the <see cref="CredentialApplyingImageRunner"/> class.
        /// </summary>
        /// <param name="runner">The runner that downloads and starts one image.</param>
        /// <param name="orchestratorClient">The client that retrieves the account assigned to the device.</param>
        /// <param name="orchestratorSettings">The endpoint and device settings used to retrieve the account.</param>
        public CredentialApplyingImageRunner(
            IImageRunner runner,
            IOrchestratorClient orchestratorClient,
            OrchestratorSettings orchestratorSettings)
            : this(runner, orchestratorClient, orchestratorSettings, null, null)
        {
        }

        /// <summary>
        /// Initialises a new instance of the <see cref="CredentialApplyingImageRunner"/> class.
        /// </summary>
        /// <param name="runner">The runner that downloads and starts one image.</param>
        /// <param name="orchestratorClient">The client that retrieves the account and collecting settings assigned to the device.</param>
        /// <param name="orchestratorSettings">The endpoint and device settings used to contact the orchestrator.</param>
        /// <param name="conditionsSource">The source of the current collecting conditions, or <c>null</c> to skip condition evaluation.</param>
        /// <param name="deviceSettingsApplied">Receives the collecting settings retrieved from the orchestrator, or <c>null</c> when not required.</param>
        public CredentialApplyingImageRunner(
            IImageRunner runner,
            IOrchestratorClient orchestratorClient,
            OrchestratorSettings orchestratorSettings,
            ICollectingConditionsSource? conditionsSource,
            Action<DeviceSettings>? deviceSettingsApplied)
        {
            ArgumentNullException.ThrowIfNull(runner);
            ArgumentNullException.ThrowIfNull(orchestratorClient);
            ArgumentNullException.ThrowIfNull(orchestratorSettings);

            this.runner = runner;
            this.orchestratorClient = orchestratorClient;
            this.orchestratorSettings = orchestratorSettings;
            this.conditionsSource = conditionsSource;
            this.deviceSettingsApplied = deviceSettingsApplied;
        }

        /// <inheritdoc/>
        public async Task<ImageRunReport> RunAsync(
            ImageRuntimeSettings settings,
            CancellationToken cancellationToken)
        {
            ArgumentNullException.ThrowIfNull(settings);

            DeviceSettings deviceSettings = await orchestratorClient
                .GetDeviceSettingsAsync(orchestratorSettings, cancellationToken)
                .ConfigureAwait(false);

            deviceSettingsApplied?.Invoke(deviceSettings);

            if (conditionsSource is not null &&
                !CollectingConditionsEvaluator.IsCollectingPermitted(deviceSettings, conditionsSource.Conditions))
            {
                return new ImageRunReport(
                    string.Empty,
                    false,
                    0,
                    CollectingConditionsDeferredImageRunner.DeferredMessage,
                    null);
            }

            AccountCredentials account = await orchestratorClient
                .GetAccountAsync(orchestratorSettings, cancellationToken)
                .ConfigureAwait(false);

            settings.EmailAddress = account.EmailAddress;
            settings.Password = account.Password;
            settings.RetryIntervalMinutes = deviceSettings.RetryIntervalMinutes;

            return await runner
                .RunAsync(settings, cancellationToken)
                .ConfigureAwait(false);
        }
    }
}
