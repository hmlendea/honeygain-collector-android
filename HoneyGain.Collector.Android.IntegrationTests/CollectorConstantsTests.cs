using HoneyGain.Collector.Android.Platform;

using NUnit.Framework;

namespace HoneyGain.Collector.Android.IntegrationTests
{
    [TestFixture]
    public sealed class CollectorConstantsTests
    {
        [Test]
        public void GivenCollectorConstants_WhenRead_ThenApplicationContractValuesAreStable()
        {
            Assert.Multiple(() =>
            {
                Assert.That(CollectorConstants.DonationUrl, Is.EqualTo("https://hmlendea.go.ro/funding"));
                Assert.That(CollectorConstants.NotificationChannelId, Is.EqualTo("collector"));
                Assert.That(CollectorConstants.NotificationId, Is.EqualTo(1));
                Assert.That(CollectorConstants.LogTag, Is.EqualTo("HoneyGain.Collector.Android"));
                Assert.That(CollectorConstants.PackageName, Is.EqualTo("ro.nucilandia.honeygaincollector"));
            });
        }
    }
}