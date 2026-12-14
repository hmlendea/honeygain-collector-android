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
    /// Assigns the orchestrator account to the settings before every image run.
    /// </summary>
    internal sealed class CredentialApplyingImageRunner : IImageRunner
    {
        private readonly IImageRunner runner;
        private readonly IOrchestratorClient orchestratorClient;
        private readonly OrchestratorSettings orchestratorSettings;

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
        {
            ArgumentNullException.ThrowIfNull(runner);
            ArgumentNullException.ThrowIfNull(orchestratorClient);
            ArgumentNullException.ThrowIfNull(orchestratorSettings);

            this.runner = runner;
            this.orchestratorClient = orchestratorClient;
            this.orchestratorSettings = orchestratorSettings;
        }

        /// <inheritdoc/>
        public async Task<ImageRunReport> RunAsync(
            ImageRuntimeSettings settings,
            CancellationToken cancellationToken)
        {
            ArgumentNullException.ThrowIfNull(settings);

            AccountCredentials account = await orchestratorClient
                .GetAccountAsync(orchestratorSettings, cancellationToken)
                .ConfigureAwait(false);

            settings.EmailAddress = account.EmailAddress;
            settings.Password = account.Password;

            return await runner
                .RunAsync(settings, cancellationToken)
                .ConfigureAwait(false);
        }
    }
}
