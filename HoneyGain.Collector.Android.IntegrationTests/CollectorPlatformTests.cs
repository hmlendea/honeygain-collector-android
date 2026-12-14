using System;
using System.IO;
using System.Runtime.InteropServices;

using HoneyGain.Collector.Android.Platform;
using HoneyGain.ImageRuntime.Configuration;
using HoneyGain.ImageRuntime.Runtime;
using HoneyGain.ImageRuntime.Storage;

using OrchestratorSettings = HoneyGain.Orchestrator.Client.Configuration.OrchestratorSettings;
using OrchestratorSettingsStore = HoneyGain.Orchestrator.Client.Configuration.ISettingsStore;

using NUnit.Framework;

namespace HoneyGain.Collector.Android.IntegrationTests
{
    [TestFixture]
    public sealed class CollectorPlatformTests
    {
        [Test]
        public void GivenTemporaryDirectory_WhenCreateSettingsStore_ThenStoreUsesPrivateSettingsFile()
        {
            string baseDirectory = IntegrationTestResources.CreateTemporaryDirectory();

            try
            {
                ISettingsStore store = CollectorPlatform.CreateSettingsStore(baseDirectory);
                JsonSettingsStore? jsonStore = store as JsonSettingsStore;

                Assert.That(jsonStore, Is.Not.Null);
                Assert.That(jsonStore?.FilePath, Is.EqualTo(Path.Combine(baseDirectory, "image-runtime-settings.json")));
            }
            finally
            {
                IntegrationTestResources.DeleteTemporaryDirectory(baseDirectory);
            }
        }

        [Test]
        public void GivenSettingsStore_WhenSaveAndLoad_ThenPersistedIntentAndLimitsRoundTrip()
        {
            string baseDirectory = IntegrationTestResources.CreateTemporaryDirectory();

            try
            {
                ISettingsStore store = CollectorPlatform.CreateSettingsStore(baseDirectory);
                OrchestratorSettingsStore orchestratorStore = CollectorPlatform.CreateOrchestratorSettingsStore(baseDirectory);
                ImageRuntimeSettings settings = new()
                {
                    DeviceName = "Angetenar",
                    IsAutoStartEnabled = true,
                    IsGatheringEnabled = true,
                    MaximumExtractedBytes = 8192,
                    MaximumArchiveEntries = 64,
                    MaximumLogLines = 16,
                    RetryIntervalMinutes = 4
                };

                OrchestratorSettings orchestratorSettings = new()
                {
                    DeviceName = "Angetenar",
                    Url = "https://orchestrator.example.org/api",
                    ApiKey = "test-key"
                };
                store.Save(settings);
                orchestratorStore.Save(orchestratorSettings);
                ImageRuntimeSettings loaded = store.Load();
                OrchestratorSettings loadedOrchestratorSettings = orchestratorStore.Load();

                Assert.Multiple(() =>
                {
                    Assert.That(loaded.DeviceName, Is.EqualTo("Angetenar"));
                    Assert.That(loadedOrchestratorSettings.Url, Is.EqualTo("https://orchestrator.example.org/api"));
                    Assert.That(loaded.IsAutoStartEnabled, Is.True);
                    Assert.That(loaded.IsGatheringEnabled, Is.True);
                    Assert.That(loaded.MaximumExtractedBytes, Is.EqualTo(8192));
                    Assert.That(loaded.MaximumArchiveEntries, Is.EqualTo(64));
                    Assert.That(loaded.MaximumLogLines, Is.EqualTo(16));
                    Assert.That(loaded.RetryIntervalMinutes, Is.EqualTo(4));
                    Assert.That(loaded.EmailAddress, Is.Null.Or.Empty);
                    Assert.That(loaded.Password, Is.Null.Or.Empty);
                    Assert.That(loadedOrchestratorSettings.ApiKey, Is.EqualTo("test-key"));
                });
            }
            finally
            {
                IntegrationTestResources.DeleteTemporaryDirectory(baseDirectory);
            }
        }

        [Test]
        public void GivenMalformedSettingsFile_WhenLoad_ThenDefaultsAreReturned()
        {
            string baseDirectory = IntegrationTestResources.CreateTemporaryDirectory();

            try
            {
                ISettingsStore store = CollectorPlatform.CreateSettingsStore(baseDirectory);
                JsonSettingsStore jsonStore = (JsonSettingsStore)store;
                Directory.CreateDirectory(Path.GetDirectoryName(jsonStore.FilePath)!);
                File.WriteAllText(jsonStore.FilePath, "{ malformed");

                ImageRuntimeSettings loaded = store.Load();

                Assert.Multiple(() =>
                {
                    Assert.That(loaded.IsGatheringEnabled, Is.False);
                    Assert.That(loaded.RetryIntervalMinutes, Is.EqualTo(10));
                    Assert.That(loaded.RegistryHost, Is.EqualTo("registry-1.docker.io"));
                });
            }
            finally
            {
                IntegrationTestResources.DeleteTemporaryDirectory(baseDirectory);
            }
        }

        [Test]
        public void GivenHostArchitecture_WhenCreateRuntimePlatform_ThenReturnsSupportedPlatform()
        {
            if (RuntimeInformation.OSArchitecture is Architecture.Arm64 or Architecture.Arm)
            {
                RuntimePlatform platform = CollectorPlatform.CreateRuntimePlatform();

                Assert.That(platform.Architecture, Is.Not.Null.And.Not.Empty);
                Assert.That(platform.CreateLabel(), Does.StartWith("linux-"));

                return;
            }

            Assert.That(
                () => CollectorPlatform.CreateRuntimePlatform(),
                Throws.TypeOf<PlatformNotSupportedException>());
        }

        [TestCase(null)]
        [TestCase("")]
        [TestCase(" ")]
        public void GivenInvalidDirectory_WhenCreateSettingsStore_ThenThrows(string? directory)
        {
            Assert.That(
                () => CollectorPlatform.CreateSettingsStore(directory!),
                Throws.InstanceOf<ArgumentException>());
        }
    }
}