using System;
using System.Threading;
using System.Threading.Tasks;

using HoneyGain.Collector.Android.Platform;

using NUnit.Framework;

namespace HoneyGain.Collector.Android.IntegrationTests
{
    [TestFixture]
    public sealed class CollectorRunCoordinatorTests
    {
        [Test]
        public async Task GivenOperation_WhenRunExclusiveAsync_ThenStateIsRunningOnlyDuringOperation()
        {
            CollectorRunCoordinator coordinator = new();
            TaskCompletionSource<bool> entered = new(TaskCreationOptions.RunContinuationsAsynchronously);
            TaskCompletionSource<bool> release = new(TaskCreationOptions.RunContinuationsAsynchronously);

            Task run = coordinator.RunExclusiveAsync(
                async cancellationToken =>
                {
                    Assert.That(coordinator.IsRunning, Is.True);
                    entered.SetResult(true);
                    await release.Task.WaitAsync(cancellationToken);
                },
                CancellationToken.None);

            await entered.Task;
            Assert.That(coordinator.IsRunning, Is.True);
            release.SetResult(true);
            await run;

            Assert.That(coordinator.IsRunning, Is.False);
        }

        [Test]
        public async Task GivenConcurrentOperations_WhenRunExclusiveAsync_ThenSecondWaitsForFirst()
        {
            CollectorRunCoordinator coordinator = new();
            TaskCompletionSource<bool> firstEntered = new(TaskCreationOptions.RunContinuationsAsynchronously);
            TaskCompletionSource<bool> releaseFirst = new(TaskCreationOptions.RunContinuationsAsynchronously);
            bool secondEntered = false;

            Task first = coordinator.RunExclusiveAsync(
                async cancellationToken =>
                {
                    firstEntered.SetResult(true);
                    await releaseFirst.Task.WaitAsync(cancellationToken);
                },
                CancellationToken.None);
            await firstEntered.Task;

            Task second = coordinator.RunExclusiveAsync(
                cancellationToken =>
                {
                    secondEntered = true;
                    return Task.CompletedTask;
                },
                CancellationToken.None);

            await Task.Yield();
            Assert.That(secondEntered, Is.False);
            releaseFirst.SetResult(true);
            await Task.WhenAll(first, second);

            Assert.That(secondEntered, Is.True);
        }

        [Test]
        public async Task GivenFailingOperation_WhenRunExclusiveAsync_ThenStateIsReleasedAndExceptionPropagates()
        {
            CollectorRunCoordinator coordinator = new();
            InvalidOperationException expected = new("failure");

            Task run = coordinator.RunExclusiveAsync(
                cancellationToken => Task.FromException(expected),
                CancellationToken.None);

            InvalidOperationException? actual = await Assert.ThrowsAsync<InvalidOperationException>(async () => await run);

            Assert.Multiple(() =>
            {
                Assert.That(actual, Is.SameAs(expected));
                Assert.That(coordinator.IsRunning, Is.False);
            });
        }

        [Test]
        public async Task GivenCancelledWait_WhenRunExclusiveAsync_ThenOperationIsNotStarted()
        {
            CollectorRunCoordinator coordinator = new();
            using CancellationTokenSource source = new();
            source.Cancel();
            bool started = false;

            Task run = coordinator.RunExclusiveAsync(
                cancellationToken =>
                {
                    started = true;
                    return Task.CompletedTask;
                },
                source.Token);

            await Assert.ThrowsAsync<TaskCanceledException>(async () => await run);
            Assert.That(started, Is.False);
        }
    }
}