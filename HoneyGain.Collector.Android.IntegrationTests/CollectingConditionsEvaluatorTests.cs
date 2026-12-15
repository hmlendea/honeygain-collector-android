using System.Collections.Generic;

using HoneyGain.Collector.Android.Platform;
using HoneyGain.Orchestrator.Client.Service;

using NUnit.Framework;

namespace HoneyGain.Collector.Android.IntegrationTests
{
    [TestFixture]
    public sealed class CollectingConditionsEvaluatorTests
    {
        private static DeviceSettings CreateSettings(
            CollectingNetwork network = CollectingNetwork.Any,
            int batteryLevelLimit = 50,
            bool roamingAllowed = false,
            IEnumerable<string>? blacklist = null)
            => new()
            {
                BatteryLevelLimit = batteryLevelLimit,
                CollectingNetwork = network,
                IsCollectingOnMobileDataWhileRoamingAllowed = roamingAllowed,
                WifiSsidBlacklist = blacklist ?? []
            };

        private static CollectingConditions CreateOnWifi(string? ssid = "HomeWifi", int battery = 80)
            => new()
            {
                BatteryLevel = battery,
                IsOnWifi = true,
                WifiSsid = ssid
            };

        private static CollectingConditions CreateOnMobileData(bool roaming = false, int battery = 80)
            => new()
            {
                BatteryLevel = battery,
                IsOnMobileData = true,
                IsRoaming = roaming
            };

        [Test]
        public void GivenBatteryAboveLimitOnWifi_WhenAnyNetwork_ThenCollectingIsPermitted()
            => Assert.That(
                CollectingConditionsEvaluator.IsCollectingPermitted(CreateSettings(), CreateOnWifi()),
                Is.True);

        [Test]
        public void GivenBatteryAtLimit_WhenAnyNetwork_ThenCollectingIsPermitted()
            => Assert.That(
                CollectingConditionsEvaluator.IsCollectingPermitted(CreateSettings(batteryLevelLimit: 50), CreateOnWifi(battery: 50)),
                Is.True);

        [Test]
        public void GivenBatteryBelowLimit_WhenOnWifi_ThenCollectingIsNotPermitted()
            => Assert.That(
                CollectingConditionsEvaluator.IsCollectingPermitted(CreateSettings(batteryLevelLimit: 50), CreateOnWifi(battery: 49)),
                Is.False);

        [Test]
        public void GivenWifiOnly_WhenOnMobileData_ThenCollectingIsNotPermitted()
            => Assert.That(
                CollectingConditionsEvaluator.IsCollectingPermitted(
                    CreateSettings(CollectingNetwork.Wifi),
                    CreateOnMobileData()),
                Is.False);

        [Test]
        public void GivenMobileDataOnly_WhenOnWifi_ThenCollectingIsNotPermitted()
            => Assert.That(
                CollectingConditionsEvaluator.IsCollectingPermitted(
                    CreateSettings(CollectingNetwork.MobileData),
                    CreateOnWifi()),
                Is.False);

        [Test]
        public void GivenMobileDataOnly_WhenOnMobileData_ThenCollectingIsPermitted()
            => Assert.That(
                CollectingConditionsEvaluator.IsCollectingPermitted(
                    CreateSettings(CollectingNetwork.MobileData),
                    CreateOnMobileData()),
                Is.True);

        [Test]
        public void GivenRoamingDisallowed_WhenRoamingOnMobileData_ThenCollectingIsNotPermitted()
            => Assert.That(
                CollectingConditionsEvaluator.IsCollectingPermitted(
                    CreateSettings(roamingAllowed: false),
                    CreateOnMobileData(roaming: true)),
                Is.False);

        [Test]
        public void GivenRoamingAllowed_WhenRoamingOnMobileData_ThenCollectingIsPermitted()
            => Assert.That(
                CollectingConditionsEvaluator.IsCollectingPermitted(
                    CreateSettings(roamingAllowed: true),
                    CreateOnMobileData(roaming: true)),
                Is.True);

        [Test]
        public void GivenBlacklistedSsid_WhenOnThatWifi_ThenCollectingIsNotPermitted()
            => Assert.That(
                CollectingConditionsEvaluator.IsCollectingPermitted(
                    CreateSettings(blacklist: ["HomeWifi"]),
                    CreateOnWifi("HomeWifi")),
                Is.False);

        [Test]
        public void GivenNonBlacklistedSsid_WhenOnWifi_ThenCollectingIsPermitted()
            => Assert.That(
                CollectingConditionsEvaluator.IsCollectingPermitted(
                    CreateSettings(blacklist: ["OtherWifi"]),
                    CreateOnWifi("HomeWifi")),
                Is.True);

        [Test]
        public void GivenUnknownSsid_WhenOnWifi_ThenCollectingIsPermitted()
            => Assert.That(
                CollectingConditionsEvaluator.IsCollectingPermitted(
                    CreateSettings(blacklist: ["HomeWifi"]),
                    CreateOnWifi(ssid: null)),
                Is.True);

        [Test]
        public void GivenNoNetwork_WhenAnyNetwork_ThenCollectingIsNotPermitted()
            => Assert.That(
                CollectingConditionsEvaluator.IsCollectingPermitted(
                    CreateSettings(),
                    new CollectingConditions { BatteryLevel = 80 }),
                Is.False);
    }
}
