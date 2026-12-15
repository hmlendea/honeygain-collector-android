using System;

using Android.App;
using Android.Content;
using Android.Net;
using Android.Net.Wifi;
using Android.OS;

namespace HoneyGain.Collector.Android.Platform
{
    /// <summary>
    /// Supplies the current device conditions from the Android platform services.
    /// </summary>
    public sealed class AndroidCollectingConditionsSource : ICollectingConditionsSource
    {
        private readonly Context context;

        /// <summary>
        /// Initialises a new instance of the <see cref="AndroidCollectingConditionsSource"/> class.
        /// </summary>
        /// <param name="context">The context that is used to reach the system services.</param>
        public AndroidCollectingConditionsSource(Context context)
        {
            ArgumentNullException.ThrowIfNull(context);

            this.context = context;
        }

        /// <inheritdoc/>
        public CollectingConditions Conditions => ReadConditions();

        private CollectingConditions ReadConditions()
        {
            CollectingConditions conditions = new()
            {
                BatteryLevel = ReadBatteryLevel(),
                IsOnWifi = false,
                IsOnMobileData = false,
                IsRoaming = false,
                WifiSsid = null
            };

            ConnectivityManager? connectivityManager =
                context.GetSystemService(Context.ConnectivityService) as ConnectivityManager;
            Network? activeNetwork = connectivityManager?.ActiveNetwork;

            if (activeNetwork is null)
            {
                return conditions;
            }

            NetworkCapabilities? capabilities = connectivityManager!.GetNetworkCapabilities(activeNetwork);

            if (capabilities is null)
            {
                return conditions;
            }

            if (capabilities.HasTransport(TransportType.Wifi))
            {
                conditions.IsOnWifi = true;
                conditions.WifiSsid = ReadWifiSsid();
            }
            else if (capabilities.HasTransport(TransportType.Cellular))
            {
                conditions.IsOnMobileData = true;
                conditions.IsRoaming = !capabilities.HasCapability(NetCapability.NotRoaming);
            }

            return conditions;
        }

        private int ReadBatteryLevel()
        {
            Intent? intent = context.RegisterReceiver(null, new IntentFilter(Intent.ActionBatteryChanged));

            if (intent is null)
            {
                return 0;
            }

            int level = intent.GetIntExtra(BatteryManager.ExtraLevel, -1);
            int scale = intent.GetIntExtra(BatteryManager.ExtraScale, 100);

            if (level < 0 || scale <= 0)
            {
                return 0;
            }

            return (int)Math.Round(level * 100d / scale);
        }

        private string? ReadWifiSsid()
        {
            WifiManager? wifiManager = context.GetSystemService(Context.WifiService) as WifiManager;
            WifiInfo? wifiInfo = wifiManager?.ConnectionInfo;

            if (wifiInfo is null)
            {
                return null;
            }

            string? ssid = wifiInfo.SSID;

            if (ssid is null || ssid.Length == 0 || string.Equals(ssid, "<unknown ssid>", StringComparison.Ordinal))
            {
                return null;
            }

            return ssid.Trim('"');
        }
    }
}
