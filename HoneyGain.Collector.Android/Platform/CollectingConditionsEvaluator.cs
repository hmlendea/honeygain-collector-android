using System;
using System.Collections.Generic;

using HoneyGain.Orchestrator.Client.Service;

namespace HoneyGain.Collector.Android.Platform
{
    /// <summary>
    /// Evaluates the collecting conditions assigned by the orchestrator against the current device state.
    /// </summary>
    public static class CollectingConditionsEvaluator
    {
        /// <summary>
        /// Evaluates whether collecting is permitted under the given settings.
        /// </summary>
        /// <param name="deviceSettings">The collecting settings assigned by the orchestrator.</param>
        /// <param name="conditions">The current device conditions.</param>
        /// <returns><c>true</c> when collecting is permitted; otherwise, <c>false</c>.</returns>
        public static bool IsCollectingPermitted(DeviceSettings deviceSettings, CollectingConditions conditions)
        {
            ArgumentNullException.ThrowIfNull(deviceSettings);
            ArgumentNullException.ThrowIfNull(conditions);

            if (conditions.BatteryLevel < deviceSettings.BatteryLevelLimit)
            {
                return false;
            }

            if (!IsNetworkPermitted(deviceSettings, conditions))
            {
                return false;
            }

            return true;
        }

        private static bool IsNetworkPermitted(DeviceSettings deviceSettings, CollectingConditions conditions)
        {
            if (conditions.IsOnWifi)
            {
                if (IsOnBlacklistedWifi(deviceSettings, conditions.WifiSsid))
                {
                    return false;
                }

                return deviceSettings.CollectingNetwork is CollectingNetwork.Wifi or CollectingNetwork.Any;
            }

            if (conditions.IsOnMobileData)
            {
                if (conditions.IsRoaming && !deviceSettings.IsCollectingOnMobileDataWhileRoamingAllowed)
                {
                    return false;
                }

                return deviceSettings.CollectingNetwork is CollectingNetwork.MobileData or CollectingNetwork.Any;
            }

            return false;
        }

        private static bool IsOnBlacklistedWifi(DeviceSettings deviceSettings, string? wifiSsid)
        {
            if (string.IsNullOrEmpty(wifiSsid))
            {
                return false;
            }

            foreach (string blacklistedSsid in deviceSettings.WifiSsidBlacklist)
            {
                if (string.Equals(blacklistedSsid, wifiSsid, StringComparison.Ordinal))
                {
                    return true;
                }
            }

            return false;
        }
    }
}
