using System;
using System.Collections.Generic;
using System.Globalization;
using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;

using Android.App;
using Android.OS;
using Android.Views;
using Android.Widget;
using Java.IO;

using HoneyGain.ImageRuntime.Configuration;

using HoneyGain.Orchestrator.Client.Service;

using NuciWeb.HTTP;

using OrchestratorSettings = HoneyGain.Orchestrator.Client.Configuration.OrchestratorSettings;
using OrchestratorSettingsStore = HoneyGain.Orchestrator.Client.Configuration.ISettingsStore;

using HoneyGain.Collector.Android.Platform;

namespace HoneyGain.Collector.Android
{
    /// <summary>
    /// Provides the editable settings of the collector: the device name, the account, and the start behaviour.
    /// </summary>
    [Activity(
        Label = "@string/settings_title",
        Exported = false,
        Name = "ro.nucilandia.honeygaincollector.SettingsActivity",
        WindowSoftInputMode = SoftInput.AdjustResize)]
    public sealed class SettingsActivity : Activity
    {
        private ISettingsStore? store;
        private OrchestratorSettingsStore? orchestratorStore;

        private EditText? deviceNameInput;
        private EditText? orchestratorUrlInput;
        private EditText? orchestratorApiKeyInput;
        private EditText? retryIntervalInput;
        private Spinner? collectingNetworkSpinner;
        private EditText? batteryLevelLimitInput;
        private CheckBox? roamingCheckBox;
        private EditText? wifiSsidBlacklistInput;
        private CheckBox? autoStartCheckBox;
        private ScrollView? settingsScroll;

        /// <inheritdoc/>
        protected override void OnCreate(Bundle? savedInstanceState)
        {
            base.OnCreate(savedInstanceState);

            SetContentView(Resource.Layout.activity_settings);

            orchestratorStore = CollectorPlatform.CreateOrchestratorSettingsStore(GetBaseDirectory());
            store = CollectorPlatform.CreateSettingsStore(GetBaseDirectory());

            ResolveViews();
            BindButtons();
            LoadSettings();

            SystemBarPadding.EnableEdgeToEdge(this);
            SystemBarPadding.ApplyTo(settingsScroll!);

            ScrollToTop();
        }

        private void ScrollToTop()
        {
            if (settingsScroll is null)
            {
                return;
            }

            // The scroll offset is reset after the first layout pass, and the first field takes
            // focus so that the screen always opens at the device name rather than at whichever
            // row the platform focused last.
            settingsScroll.Post(() =>
            {
                settingsScroll.ScrollTo(0, 0);
                deviceNameInput?.RequestFocus();
                settingsScroll.ScrollTo(0, 0);
            });
        }

        private void ResolveViews()
        {
            deviceNameInput = FindViewById<EditText>(Resource.Id.deviceNameInput);
            orchestratorUrlInput = FindViewById<EditText>(Resource.Id.orchestratorUrlInput);
            orchestratorApiKeyInput = FindViewById<EditText>(Resource.Id.orchestratorApiKeyInput);
            retryIntervalInput = FindViewById<EditText>(Resource.Id.retryIntervalInput);
            collectingNetworkSpinner = FindViewById<Spinner>(Resource.Id.collectingNetworkSpinner);
            batteryLevelLimitInput = FindViewById<EditText>(Resource.Id.batteryLevelLimitInput);
            roamingCheckBox = FindViewById<CheckBox>(Resource.Id.roamingCheckBox);
            wifiSsidBlacklistInput = FindViewById<EditText>(Resource.Id.wifiSsidBlacklistInput);
            autoStartCheckBox = FindViewById<CheckBox>(Resource.Id.autoStartCheckBox);

            BindCollectingNetworkSpinner();
            settingsScroll = FindViewById<ScrollView>(Resource.Id.settingsScroll);
        }

        private void BindButtons()
        {
            Button? saveButton = FindViewById<Button>(Resource.Id.saveButton);

            if (saveButton is not null)
            {
                saveButton.Click += (sender, arguments) => SaveSettings();
            }
        }

        private void LoadSettings()
        {
            if (store is null)
            {
                return;
            }

            ImageRuntimeSettings settings = store.Load();
            OrchestratorSettings orchestratorSettings = orchestratorStore?.Load() ?? new OrchestratorSettings();

            SetText(deviceNameInput, orchestratorSettings.DeviceName);
            SetText(orchestratorUrlInput, orchestratorSettings.Url);
            SetText(orchestratorApiKeyInput, orchestratorSettings.ApiKey);
            SetText(retryIntervalInput, settings.RetryIntervalMinutes.ToString(CultureInfo.CurrentCulture));

            if (autoStartCheckBox is not null)
            {
                autoStartCheckBox.Checked = settings.IsAutoStartEnabled;
            }

            _ = LoadDeviceSettingsAsync(orchestratorSettings, settings);
        }

        private void BindCollectingNetworkSpinner()
        {
            if (collectingNetworkSpinner is null)
            {
                return;
            }

            string[] labels =
            [
                GetString(Resource.String.collecting_network_wifi),
                GetString(Resource.String.collecting_network_mobile_data),
                GetString(Resource.String.collecting_network_any)
            ];

            ArrayAdapter<string> adapter = new(this, global::Android.Resource.Layout.SimpleSpinnerItem, labels);
            adapter.SetDropDownViewResource(global::Android.Resource.Layout.SimpleSpinnerDropDownItem);
            collectingNetworkSpinner.Adapter = adapter;
            collectingNetworkSpinner.SetSelection((int)CollectingNetwork.Any);
        }

        private async Task LoadDeviceSettingsAsync(
            OrchestratorSettings orchestratorSettings,
            ImageRuntimeSettings settings)
        {
            DeviceSettings deviceSettings = new()
            {
                RetryIntervalMinutes = settings.RetryIntervalMinutes
            };

            if (CollectorPlatform.HasOrchestratorCredentials(orchestratorSettings))
            {
                try
                {
                    using HttpClient httpClient = HttpClientCreator.Create();
                    OrchestratorClient client = new(httpClient);
                    deviceSettings = await client
                        .GetDeviceSettingsAsync(orchestratorSettings, CancellationToken.None)
                        .ConfigureAwait(false);
                }
                catch (Exception)
                {
                    RunOnUiThread(() => ShowMessage(GetString(Resource.String.settings_loading_server_failed)));
                }
            }

            DeviceSettings loadedSettings = deviceSettings;
            RunOnUiThread(() => ApplyDeviceSettings(loadedSettings));
        }

        private void ApplyDeviceSettings(DeviceSettings deviceSettings)
        {
            SetText(retryIntervalInput, deviceSettings.RetryIntervalMinutes.ToString(CultureInfo.CurrentCulture));
            SetText(batteryLevelLimitInput, deviceSettings.BatteryLevelLimit.ToString(CultureInfo.CurrentCulture));

            if (collectingNetworkSpinner is not null)
            {
                collectingNetworkSpinner.SetSelection((int)deviceSettings.CollectingNetwork);
            }

            if (roamingCheckBox is not null)
            {
                roamingCheckBox.Checked = deviceSettings.IsCollectingOnMobileDataWhileRoamingAllowed;
            }

            SetText(wifiSsidBlacklistInput, string.Join(System.Environment.NewLine, deviceSettings.WifiSsidBlacklist));
        }

        private async void SaveSettings()
        {
            if (store is null)
            {
                return;
            }

            ImageRuntimeSettings settings = store.Load();
            OrchestratorSettings orchestratorSettings = orchestratorStore?.Load() ?? new OrchestratorSettings();
            string deviceName = GetTrimmedText(deviceNameInput);
            string orchestratorUrl = GetTrimmedText(orchestratorUrlInput);
            string orchestratorApiKey = GetText(orchestratorApiKeyInput);

            settings.DeviceName = deviceName;
            orchestratorSettings.DeviceName = deviceName;
            orchestratorSettings.Url = orchestratorUrl;
            orchestratorSettings.ApiKey = orchestratorApiKey;
            settings.IsAutoStartEnabled = autoStartCheckBox is not null && autoStartCheckBox.Checked;

            string retryIntervalText = GetTrimmedText(retryIntervalInput);
            string batteryLevelText = GetTrimmedText(batteryLevelLimitInput);

            if (!int.TryParse(retryIntervalText, CultureInfo.CurrentCulture, out int retryInterval) ||
                !int.TryParse(batteryLevelText, CultureInfo.CurrentCulture, out int batteryLevelLimit))
            {
                ShowMessage(GetString(Resource.String.settings_invalid));

                return;
            }

            settings.RetryIntervalMinutes = retryInterval;

            DeviceSettingsRequest deviceSettingsRequest = new()
            {
                RetryIntervalMinutes = retryInterval,
                CollectingNetwork = GetCollectingNetwork(),
                BatteryLevelLimit = batteryLevelLimit,
                IsCollectingOnMobileDataWhileRoamingAllowed = roamingCheckBox is not null && roamingCheckBox.Checked,
                WifiSsidBlacklist = ParseWifiSsidBlacklist(GetText(wifiSsidBlacklistInput))
            };

            DeviceSettings deviceSettings = new()
            {
                RetryIntervalMinutes = retryInterval,
                CollectingNetwork = deviceSettingsRequest.CollectingNetwork.Value,
                BatteryLevelLimit = batteryLevelLimit,
                IsCollectingOnMobileDataWhileRoamingAllowed = deviceSettingsRequest.IsCollectingOnMobileDataWhileRoamingAllowed.Value,
                WifiSsidBlacklist = deviceSettingsRequest.WifiSsidBlacklist
            };

            try
            {
                settings.Validate();
                orchestratorSettings.Validate();
                deviceSettings.Validate();
                deviceSettingsRequest.Validate();
            }
            catch
            {
                ShowMessage(GetString(Resource.String.settings_network_invalid));

                return;
            }

            store.Save(settings);
            orchestratorStore?.Save(orchestratorSettings);

            bool savedOnServer = await SaveDeviceSettingsOnServerAsync(
                orchestratorSettings,
                deviceSettingsRequest).ConfigureAwait(false);

            ShowMessage(GetString(
                savedOnServer
                    ? Resource.String.settings_saved
                    : Resource.String.settings_saved_server_failed));

            if (savedOnServer)
            {
                Finish();
            }
        }

        private CollectingNetwork GetCollectingNetwork()
        {
            if (collectingNetworkSpinner is null)
            {
                return CollectingNetwork.Any;
            }

            int selected = collectingNetworkSpinner.SelectedItemPosition;

            if (selected < 0 || selected > (int)CollectingNetwork.Any)
            {
                return CollectingNetwork.Any;
            }

            return (CollectingNetwork)selected;
        }

        private static List<string> ParseWifiSsidBlacklist(string text)
        {
            List<string> ssids = [];

            if (string.IsNullOrWhiteSpace(text))
            {
                return ssids;
            }

            string[] lines = text.Split(['\r', '\n'], StringSplitOptions.RemoveEmptyEntries);

            foreach (string line in lines)
            {
                string ssid = line.Trim();

                if (ssid.Length > 0 && !ssids.Contains(ssid))
                {
                    ssids.Add(ssid);
                }
            }

            return ssids;
        }

        private static async Task<bool> SaveDeviceSettingsOnServerAsync(
            OrchestratorSettings orchestratorSettings,
            DeviceSettingsRequest deviceSettingsRequest)
        {
            try
            {
                using HttpClient httpClient = HttpClientCreator.Create();
                OrchestratorClient client = new(httpClient);
                await client
                    .SetDeviceSettingsAsync(orchestratorSettings, deviceSettingsRequest, CancellationToken.None)
                    .ConfigureAwait(false);

                return true;
            }
            catch (Exception)
            {
                return false;
            }
        }

        private string GetBaseDirectory()
        {
            File? filesDirectory = FilesDir;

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

        private static string GetText(EditText? input)
        {
            if (input is null || input.Text is null)
            {
                return string.Empty;
            }

            return input.Text;
        }

        private static string GetTrimmedText(EditText? input)
            => GetText(input).Trim();

        private static void SetText(EditText? input, string value)
        {
            if (input is null)
            {
                return;
            }

            input.Text = value;
            input.SetSelection(value.Length);
        }

        private void ShowMessage(string message)
            => Toast.MakeText(this, message, ToastLength.Long)?.Show();
    }
}