using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;

using HoneyGain.Collector.Android.Platform;
using HoneyGain.ImageRuntime.Configuration;
using HoneyGain.ImageRuntime.Service;
using HoneyGain.Orchestrator.Client.Configuration;
using HoneyGain.Orchestrator.Client.Service;

using NUnit.Framework;

namespace HoneyGain.Collector.Android.IntegrationTests
{
    [TestFixture]
    public sealed class CredentialApplyingImageRunnerTests
    {
        private static OrchestratorSettings CreateOrchestratorSettings()
            => new()
            {
                DeviceName = "my-android",
                Url = "https://orchestrator.example.org/api",
                ApiKey = "test-api-key"
            };

        [Test]
        public async Task GivenPermittedConditions_WhenRun_ThenAccountAndRetryIntervalAreApplied()
        {
            FakeOrchestratorClient client = new();
            FakeImageRunner inner = new();
            CredentialApplyingImageRunner runner = new(
                inner,
                client,
                CreateOrchestratorSettings(),
                new FakeConditionsSource(new CollectingConditions { BatteryLevel = 80, IsOnWifi = true, WifiSsid = "HomeWifi" }),
                deviceSettings => { });
            ImageRuntimeSettings settings = new() { RetryIntervalMinutes = 10 };

            await runner.RunAsync(settings, CancellationToken.None);

            Assert.Multiple(() =>
            {
                Assert.That(client.DeviceSettingsCallCount, Is.EqualTo(1));
                Assert.That(client.AccountCallCount, Is.EqualTo(1));
                Assert.That(settings.EmailAddress, Is.EqualTo("account@example.org"));
                Assert.That(settings.Password, Is.EqualTo("test-password"));
                Assert.That(settings.RetryIntervalMinutes, Is.EqualTo(3));
                Assert.That(inner.RunCount, Is.EqualTo(1));
            });
        }

        [Test]
        public async Task GivenDeferredConditions_WhenRun_ThenImageIsNotStartedAndAccountIsNotRetrieved()
        {
            FakeOrchestratorClient client = new();
            FakeImageRunner inner = new();
            CredentialApplyingImageRunner runner = new(
                inner,
                client,
                CreateOrchestratorSettings(),
                new FakeConditionsSource(new CollectingConditions { BatteryLevel = 10, IsOnWifi = true, WifiSsid = "HomeWifi" }),
                deviceSettings => { });

            ImageRunReport report = await runner.RunAsync(new ImageRuntimeSettings(), CancellationToken.None);

            Assert.Multiple(() =>
            {
                Assert.That(client.AccountCallCount, Is.EqualTo(0));
                Assert.That(inner.RunCount, Is.EqualTo(0));
                Assert.That(report.Execution, Is.Null);
                Assert.That(report.Message, Is.EqualTo(CollectingConditionsDeferredImageRunner.DeferredMessage));
            });
        }

        [Test]
        public void GivenNullArguments_WhenConstructed_ThenArgumentNullExceptionIsThrown()
            => Assert.That(
                () => new CredentialApplyingImageRunner(null!, new FakeOrchestratorClient(), CreateOrchestratorSettings()),
                Throws.TypeOf<ArgumentNullException>());

        private sealed class FakeImageRunner : IImageRunner
        {
            public int RunCount { get; private set; }

            public Task<ImageRunReport> RunAsync(ImageRuntimeSettings settings, CancellationToken cancellationToken)
            {
                RunCount++;

                return Task.FromResult(new ImageRunReport("digest", false, 0, "started", null));
            }
        }

        private sealed class FakeConditionsSource : ICollectingConditionsSource
        {
            public FakeConditionsSource(CollectingConditions conditions)
            {
                Conditions = conditions;
            }

            public CollectingConditions Conditions { get; }
        }

        private sealed class FakeOrchestratorClient : IOrchestratorClient
        {
            public int AccountCallCount { get; private set; }

            public int DeviceSettingsCallCount { get; private set; }

            public Task<AccountCredentials> GetAccountAsync(
                OrchestratorSettings settings,
                CancellationToken cancellationToken)
            {
                AccountCallCount++;

                return Task.FromResult(new AccountCredentials("account@example.org", "test-password"));
            }

            public Task<DeviceSettings> GetDeviceSettingsAsync(
                OrchestratorSettings settings,
                CancellationToken cancellationToken)
            {
                DeviceSettingsCallCount++;

                return Task.FromResult(new DeviceSettings
                {
                    BatteryLevelLimit = 50,
                    CollectingNetwork = CollectingNetwork.Any,
                    IsCollectingOnMobileDataWhileRoamingAllowed = false,
                    RetryIntervalMinutes = 3,
                    WifiSsidBlacklist = Array.Empty<string>()
                });
            }

            public Task SetDeviceSettingsAsync(
                OrchestratorSettings settings,
                DeviceSettingsRequest deviceSettings,
                CancellationToken cancellationToken)
                => Task.CompletedTask;
        }
    }
}
