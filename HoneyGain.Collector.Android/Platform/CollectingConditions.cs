namespace HoneyGain.Collector.Android.Platform
{
    /// <summary>
    /// Describes the current device conditions against which the collecting settings are evaluated.
    /// </summary>
    public sealed class CollectingConditions
    {
        /// <summary>
        /// Gets or sets the current battery level, as a percentage.
        /// </summary>
        public int BatteryLevel { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether the device is connected over Wi-Fi.
        /// </summary>
        public bool IsOnWifi { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether the device is connected over mobile data.
        /// </summary>
        public bool IsOnMobileData { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether the mobile data connection is roaming.
        /// </summary>
        public bool IsRoaming { get; set; }

        /// <summary>
        /// Gets or sets the SSID of the connected Wi-Fi network, or <c>null</c> when unknown.
        /// </summary>
        public string? WifiSsid { get; set; }
    }
}
