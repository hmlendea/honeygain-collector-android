using System;
using System.IO;
using System.Runtime.InteropServices;

using HoneyGain.Collector.Android.Platform;
using HoneyGain.ImageRuntime.Configuration;
using HoneyGain.ImageRuntime.Runtime;

using NUnit.Framework;

namespace HoneyGain.Collector.Android.UnitTests
{
    [TestFixture]
    public sealed class CollectorPlatformTests
    {
        [TestCase(null)]
        [TestCase("")]
        [TestCase(" ")]
        [TestCase("\t")]
        public void GivenAnInvalidBaseDirectory_WhenCreatingASettingsStore_ThenAnArgumentExceptionIsThrown(string? baseDirectory)
            => Assert.That(
                () => CollectorPlatform.CreateSettingsStore(baseDirectory!),
                Throws.InstanceOf<ArgumentException>());

        [Test]
        public void GivenABaseDirectory_WhenCreatingASettingsStore_ThenAJsonSettingsStoreIsReturned()
        {
            ISettingsStore store = CollectorPlatform.CreateSettingsStore("settings");

            Assert.That(store, Is.TypeOf<JsonSettingsStore>());
        }

        [Test]
        public void GivenABaseDirectory_WhenCreatingASettingsStore_ThenTheStoreUsesTheExpectedFilePath()
        {
            JsonSettingsStore store = (JsonSettingsStore)CollectorPlatform.CreateSettingsStore("settings");

            Assert.That(
                store.FilePath,
                Is.EqualTo(Path.Combine("settings", "image-runtime-settings.json")));
        }

        [Test]
        public void GivenTheHostArchitecture_WhenCreatingARuntimePlatform_ThenTheResultMatchesSupportedArchitectureRules()
        {
            if (RuntimeInformation.OSArchitecture is Architecture.Arm64 or Architecture.Arm)
            {
                RuntimePlatform platform = CollectorPlatform.CreateRuntimePlatform();

                Assert.Multiple(() =>
                {
                    Assert.That(platform.Architecture, Is.Not.Null.And.Not.Empty);
                    Assert.That(platform.CreateLabel(), Does.StartWith("linux-"));
                });
                return;
            }

            Assert.That(
                () => CollectorPlatform.CreateRuntimePlatform(),
                Throws.TypeOf<PlatformNotSupportedException>());
        }
    }
}
