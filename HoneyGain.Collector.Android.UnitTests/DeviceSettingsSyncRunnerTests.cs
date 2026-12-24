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

namespace HoneyGain.Collector.Android.UnitTests
{
    [TestFixture]
    public sealed class DeviceSettingsSyncRunnerTests
    {
        [Test]
        public async Task GivenAStartedLoop_WhenServerSettingsAreRetrieved_ThenTheyAreAppliedAndTheLoopKeepsRunningUntilCancelled()
        {
            FakeBackgroundRunner backgroundRunner = new();
            FakeOrchestratorClient orchestratorClient = new();
            TaskCompletionSource<bool> settingsApplied = new(TaskCreationOptions.RunContinuationsAsynchronously);
            DeviceSettingsSyncRunner runner = new(
                backgroundRunner,
                orchestratorClient,
                new OrchestratorSettings(),
                settings => settingsApplied.SetResult(true),
                exception => Assert.Fail(exception.Message));
            using CancellationTokenSource cancellationSource = new();

            Task run = runner.RunContinuouslyAsync(new ImageRuntimeSettings(), cancellationSource.Token);
            await settingsApplied.Task.WaitAsync(TimeSpan.FromSeconds(5));
            cancellationSource.Cancel();
            await run;

            Assert.That(orchestratorClient.DeviceSettingsCallCount, Is.EqualTo(1));
            Assert.That(backgroundRunner.RunCount, Is.EqualTo(1));
        }

        private sealed class FakeBackgroundRunner : IBackgroundImageRunner
        {
            public int RunCount { get; private set; }

            public Task RunContinuouslyAsync(ImageRuntimeSettings settings, CancellationToken cancellationToken)
            {
                RunCount++;
                return Task.Delay(Timeout.InfiniteTimeSpan, cancellationToken);
            }
        }

        private sealed class FakeOrchestratorClient : IOrchestratorClient
        {
            public int DeviceSettingsCallCount { get; private set; }

            public Task<AccountCredentials> GetAccountAsync(OrchestratorSettings settings, CancellationToken cancellationToken)
                => Task.FromResult(new AccountCredentials("account@example.org", "password"));

            public Task<DeviceSettings> GetDeviceSettingsAsync(OrchestratorSettings settings, CancellationToken cancellationToken)
            {
                DeviceSettingsCallCount++;
                return Task.FromResult(new DeviceSettings { RetryIntervalMinutes = 7 });
            }

            public Task SetDeviceSettingsAsync(
                OrchestratorSettings settings,
                DeviceSettingsRequest deviceSettings,
                CancellationToken cancellationToken)
                => Task.CompletedTask;
        }
    }
}
