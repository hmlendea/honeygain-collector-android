using System;
using System.Text.RegularExpressions;

using HoneyGain.Collector.Android.Platform;

using NUnit.Framework;

namespace HoneyGain.Collector.Android.UnitTests
{
    [TestFixture]
    public sealed class CollectorConstantsTests
    {
        private static readonly Regex PackageNamePattern = new(
            "^[a-z][a-z0-9_]*(\\.[a-z][a-z0-9_]*)+$",
            RegexOptions.CultureInvariant);

        [Test]
        public void GivenCollectorConstants_WhenRead_ThenTheDonationUrlIsStable()
            => Assert.That(
                CollectorConstants.DonationUrl,
                Is.EqualTo("https://hmlendea.go.ro/funding"));

        [Test]
        public void GivenTheDonationUrl_WhenParsed_ThenItIsAnAbsoluteHttpsUri()
        {
            Uri destination = new(CollectorConstants.DonationUrl, UriKind.Absolute);

            Assert.Multiple(() =>
            {
                Assert.That(destination.IsAbsoluteUri, Is.True);
                Assert.That(destination.Scheme, Is.EqualTo(Uri.UriSchemeHttps));
            });
        }

        [Test]
        public void GivenCollectorConstants_WhenRead_ThenTheNotificationValuesAreStable()
            => Assert.Multiple(() =>
            {
                Assert.That(CollectorConstants.NotificationChannelId, Is.EqualTo("collector"));
                Assert.That(CollectorConstants.NotificationId, Is.EqualTo(1));
            });

        [Test]
        public void GivenTheNotificationId_WhenRead_ThenItIsPositive()
            => Assert.That(CollectorConstants.NotificationId, Is.Positive);

        [Test]
        public void GivenCollectorConstants_WhenRead_ThenTheLogTagIsStable()
            => Assert.That(
                CollectorConstants.LogTag,
                Is.EqualTo("HoneyGain.Collector.Android"));

        [Test]
        public void GivenCollectorConstants_WhenRead_ThenThePackageNameIsStable()
            => Assert.That(
                CollectorConstants.PackageName,
                Is.EqualTo("ro.nucilandia.honeygaincollector"));

        [Test]
        public void GivenThePackageName_WhenValidated_ThenItFollowsTheReverseDomainForm()
            => Assert.That(
                PackageNamePattern.IsMatch(CollectorConstants.PackageName),
                Is.True);

        [Test]
        public void GivenCollectorConstants_WhenRead_ThenNoTextValueIsBlank()
            => Assert.Multiple(() =>
            {
                Assert.That(CollectorConstants.DonationUrl, Is.Not.Null.And.Not.Empty);
                Assert.That(CollectorConstants.NotificationChannelId, Is.Not.Null.And.Not.Empty);
                Assert.That(CollectorConstants.LogTag, Is.Not.Null.And.Not.Empty);
                Assert.That(CollectorConstants.PackageName, Is.Not.Null.And.Not.Empty);
            });
    }
}
