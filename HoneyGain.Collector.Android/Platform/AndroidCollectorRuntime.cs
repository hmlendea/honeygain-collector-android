using System;
using System.Collections.Generic;
using System.IO;
using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;

using Android.App;
using Android.Content;

using HoneyGain.ImageRuntime.Configuration;
using HoneyGain.ImageRuntime.Logging;
using HoneyGain.ImageRuntime.Processes;
using HoneyGain.ImageRuntime.Registry;
using HoneyGain.ImageRuntime.Runtime;
using HoneyGain.ImageRuntime.Service;
using HoneyGain.ImageRuntime.Storage;

using HoneyGain.Orchestrator.Client.Configuration;
using HoneyGain.Orchestrator.Client.Service;

using NuciLog;
using NuciLog.Configuration;
using NuciLog.Core;

using NuciWeb.HTTP;

namespace HoneyGain.Collector.Android.Platform
{
    /// <summary>
    /// Composes and runs the collector on the Android platform.
    /// </summary>
    public sealed class AndroidCollectorRuntime : IAndroidCollectorRuntime
    {
        private const int StartupWindowSeconds = 20;

        private readonly ImageRuntimeLog log;
        private readonly ImageRuntimePaths paths;
        private readonly ImageRuntimeSettings settings;
        private readonly OrchestratorSettings orchestratorSettings;
        private readonly RuntimePlatform platform;
        private readonly HttpClient httpClient;
        private readonly ILogger logger;
        private readonly string baseDirectory;
        private readonly ISettingsStore settingsStore;
        private readonly CollectorRunCoordinator coordinator = new();

        /// <summary>
        /// Gets the log that records the progress and the output of the collector.
        /// </summary>
        public IImageRuntimeLog Log => log;

        /// <summary>
        /// Gets a value indicating whether a run is in progress.
        /// </summary>
        public bool IsRunning => coordinator.IsRunning;

        /// <summary>
        /// Initialises a new instance of the <see cref="AndroidCollectorRuntime"/> class.
        /// </summary>
        /// <param name="baseDirectory">The private application directory.</param>
        /// <param name="settings">The effective image runtime settings.</param>
        /// <param name="orchestratorSettings">The endpoint and device settings used to retrieve the account.</param>
        /// <param name="platform">The platform of the device.</param>
        public AndroidCollectorRuntime(
            string baseDirectory,
            ImageRuntimeSettings settings,
            OrchestratorSettings orchestratorSettings,
            RuntimePlatform platform)
        {
            ArgumentException.ThrowIfNullOrWhiteSpace(baseDirectory);
            ArgumentNullException.ThrowIfNull(settings);
            ArgumentNullException.ThrowIfNull(orchestratorSettings);
            ArgumentNullException.ThrowIfNull(platform);

            this.settings = settings;
            this.orchestratorSettings = orchestratorSettings;
            this.platform = platform;
            this.baseDirectory = baseDirectory;
            settingsStore = CollectorPlatform.CreateSettingsStore(baseDirectory);

            paths = new ImageRuntimePaths(baseDirectory);

            NuciLoggerSettings loggerSettings = new()
            {
                IsFileOutputEnabled = true,
                IsWriteFailureTolerated = true,
                LogFilePath = Path.Combine(paths.LogsDirectory, "collector.log"),
                MaximumRetainedLogFiles = 7,
                MinimumLevel = LogLevel.Info
            };

            NuciLogger loggerInstance = new(loggerSettings);
            loggerInstance.SetSourceContext<AndroidCollectorRuntime>();
            logger = loggerInstance;
            log = new ImageRuntimeLog(loggerInstance);
            log.ProgressChanged += (sender, progress) => CollectorProgressState.Set(progress);

            httpClient = HttpClientCreator.Create();
            httpClient.Timeout = TimeSpan.FromMinutes(10);
        }

        /// <summary>
        /// Runs the image continuously until cancellation.
        /// </summary>
        /// <param name="cancellationToken">The token that cancels the loop.</param>
        public Task RunContinuouslyAsync(CancellationToken cancellationToken)
        {
            IImageExtractor extractor = new ImageExtractor(
                settings.MaximumExtractedBytes,
                settings.MaximumArchiveEntries);

            IRuntimeExecutor runtimeExecutor = CreateRuntimeExecutor();

            ImageRunner runner = new(
                new RegistryClient(httpClient),
                extractor,
                runtimeExecutor,
                log,
                paths,
                platform,
                startupWindow: TimeSpan.FromSeconds(StartupWindowSeconds));

            IImageRunner credentialRunner = new CredentialApplyingImageRunner(
                runner,
                new OrchestratorClient(httpClient, logger),
                orchestratorSettings,
                new AndroidCollectingConditionsSource(Application.Context),
                deviceSettings => settings.RetryIntervalMinutes = deviceSettings.RetryIntervalMinutes);
            BackgroundImageRunner background = new(
                credentialRunner,
                log,
                TimeSpan.FromMinutes(settings.RetryIntervalMinutes));
            DeviceSettingsSyncRunner synchronisedBackground = new(
                background,
                new OrchestratorClient(httpClient, logger),
                orchestratorSettings,
                ApplyServerDeviceSettings,
                exception => log.WriteError(
                    ImageRuntimeOperation.ImageRuntime,
                    OperationStatus.Failure,
                    "Synchronising device settings with the orchestrator failed.",
                    exception));

            return coordinator.RunExclusiveAsync(
                token => synchronisedBackground.RunContinuouslyAsync(settings, token),
                cancellationToken);
        }

        private void ApplyServerDeviceSettings(DeviceSettings deviceSettings)
        {
            settings.RetryIntervalMinutes = deviceSettings.RetryIntervalMinutes;
            ImageRuntimeSettings persistedSettings = settingsStore.Load();
            persistedSettings.RetryIntervalMinutes = deviceSettings.RetryIntervalMinutes;
            settingsStore.Save(persistedSettings);
        }

        /// <summary>
        /// Creates the executor that starts the image through the bundled proot user-space chroot.
        /// </summary>
        /// <returns>The executor that starts the image on this device.</returns>
        private IRuntimeExecutor CreateRuntimeExecutor()
        {
            INameServerSource nameServerSource = new NetworkInterfaceNameServerSource();

            Context context = Application.Context;
            string nativeLibraryDirectory = GetNativeLibraryDirectory(context, baseDirectory);

            return new ProotRuntimeExecutor(
                new SystemProcessLauncher(),
                log,
                Path.Combine(nativeLibraryDirectory, "libproot.so"),
                Path.Combine(nativeLibraryDirectory, "libprootloader.so"),
                Path.Combine(baseDirectory, "proot-tmp"),
                nameServerSource.GetAddresses());
        }

        private static string GetNativeLibraryDirectory(Context context, string baseDirectory)
        {
            string? nativeLibraryDirectory = context.ApplicationInfo?.NativeLibraryDir;

            if (nativeLibraryDirectory is not null)
            {
                return nativeLibraryDirectory;
            }

            string? dataDirectory = context.ApplicationInfo?.DataDir;

            if (dataDirectory is null)
            {
                dataDirectory = baseDirectory;
            }

            return Path.Combine(dataDirectory, "lib");
        }

        /// <summary>
        /// Records the failure of a run.
        /// </summary>
        /// <param name="exception">The exception that terminated the run.</param>
        public void ReportFailure(Exception exception)
        {
            ArgumentNullException.ThrowIfNull(exception);

            log.WriteError(ImageRuntimeOperation.ImageRuntime, OperationStatus.Failure, "The collector failed.", exception);
        }

        /// <inheritdoc/>
        public void Dispose()
        {
            httpClient.Dispose();
            log.WriteInfo(ImageRuntimeOperation.ImageRuntime, OperationStatus.Success, "The collector stopped.");
        }
    }
}