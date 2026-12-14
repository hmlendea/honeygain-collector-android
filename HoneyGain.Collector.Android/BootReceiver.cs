using Android.App;
using Android.Content;
using Android.OS;
using Java.IO;

using HoneyGain.ImageRuntime.Configuration;
using HoneyGain.Collector.Android.Platform;

using OrchestratorSettings = HoneyGain.Orchestrator.Client.Configuration.OrchestratorSettings;
using OrchestratorSettingsStore = HoneyGain.Orchestrator.Client.Configuration.ISettingsStore;

namespace HoneyGain.Collector.Android
{
    /// <summary>
    /// Starts the collector after the device boots or the application is updated.
    /// </summary>
    [BroadcastReceiver(
        Exported = true,
        Enabled = true,
        Name = "ro.nucilandia.honeygaincollector.BootReceiver")]
    [IntentFilter(
        [
            Intent.ActionBootCompleted,
            Intent.ActionMyPackageReplaced,
            "android.intent.action.QUICKBOOT_POWERON"
        ],
        Priority = 1000)]
    public sealed class BootReceiver : BroadcastReceiver
    {
        /// <inheritdoc/>
        public override void OnReceive(Context? context, Intent? intent)
        {
            if (context is null)
            {
                return;
            }

            string baseDirectory = GetBaseDirectory(context);
            ISettingsStore store = CollectorPlatform.CreateSettingsStore(baseDirectory);
            ImageRuntimeSettings settings = store.Load();
            OrchestratorSettingsStore orchestratorStore =
                CollectorPlatform.CreateOrchestratorSettingsStore(baseDirectory);
            OrchestratorSettings orchestratorSettings = orchestratorStore.Load();

            // Automatic start resumes gathering that the owner keeps enabled; it never enables or
            // disables gathering on its own.
            if (!settings.IsAutoStartEnabled ||
                !settings.IsGatheringEnabled ||
                !CollectorPlatform.HasOrchestratorCredentials(orchestratorSettings))
            {
                return;
            }

            Intent serviceIntent = new(context, typeof(CollectorForegroundService));
            serviceIntent.SetAction(CollectorForegroundService.ActionStart);

            if (Build.VERSION.SdkInt >= BuildVersionCodes.O)
            {
                context.StartForegroundService(serviceIntent);
            }
            else
            {
                context.StartService(serviceIntent);
            }
        }

        private static string GetBaseDirectory(Context context)
        {
            File? filesDirectory = context.FilesDir;

            if (filesDirectory is null)
            {
                return string.Empty;
            }

            string? absolutePath = filesDirectory.AbsolutePath;

            if (absolutePath is null)
            {
                return string.Empty;
            }

            return absolutePath;
        }
    }
}