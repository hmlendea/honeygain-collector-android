using System;
using System.Runtime.InteropServices;

using HoneyGain.ImageRuntime.Configuration;
using HoneyGain.ImageRuntime.Runtime;

using OrchestratorSettings = HoneyGain.Orchestrator.Client.Configuration.OrchestratorSettings;
using OrchestratorSettingsStore = HoneyGain.Orchestrator.Client.Configuration.ISettingsStore;

namespace HoneyGain.Collector.Android.Platform
{
    /// <summary>
    /// Provides the settings store and the platform description of the running device.
    /// </summary>
    public static class CollectorPlatform
    {
        /// <summary>
        /// Creates the store that loads and persists the settings.
        /// </summary>
        /// <param name="baseDirectory">The private application directory.</param>
        /// <returns>The settings store.</returns>
        public static ISettingsStore CreateSettingsStore(string baseDirectory)
        {
            ArgumentException.ThrowIfNullOrWhiteSpace(baseDirectory);

            return new JsonSettingsStore(baseDirectory, new ImageRuntimeSettings());
        }

        /// <summary>
        /// Creates the store that loads and persists the orchestrator settings.
        /// </summary>
        /// <param name="baseDirectory">The private application directory.</param>
        /// <returns>The orchestrator settings store.</returns>
        public static OrchestratorSettingsStore CreateOrchestratorSettingsStore(string baseDirectory)
        {
            ArgumentException.ThrowIfNullOrWhiteSpace(baseDirectory);

            return new HoneyGain.Orchestrator.Client.Configuration.JsonSettingsStore(
                baseDirectory,
                new OrchestratorSettings());
        }

        /// <summary>
        /// Determines whether the orchestrator account settings are complete.
        /// </summary>
        /// <param name="orchestratorSettings">The orchestrator settings to inspect.</param>
        /// <returns><c>true</c> when every required orchestrator value is present; otherwise, <c>false</c>.</returns>
        public static bool HasOrchestratorCredentials(OrchestratorSettings orchestratorSettings)
        {
            ArgumentNullException.ThrowIfNull(orchestratorSettings);

            return !string.IsNullOrWhiteSpace(orchestratorSettings.DeviceName) &&
                !string.IsNullOrWhiteSpace(orchestratorSettings.Url) &&
                !string.IsNullOrWhiteSpace(orchestratorSettings.ApiKey);
        }

        /// <summary>
        /// Describes the processor architecture on which the application runs.
        /// </summary>
        /// <returns>The platform description.</returns>
        /// <exception cref="PlatformNotSupportedException">Thrown when the processor architecture cannot host the image.</exception>
        public static RuntimePlatform CreateRuntimePlatform()
        {
            string architecture = RuntimeInformation
                .OSArchitecture
                .ToString()
                .ToLowerInvariant();

            try
            {
                return RuntimePlatform.FromArchitecture(architecture);
            }
            catch (ArgumentOutOfRangeException exception)
            {
                throw new PlatformNotSupportedException(
                    string.Concat("The image cannot run on the ", architecture, " architecture."),
                    exception);
            }
        }
    }
}