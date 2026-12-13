using System;
using System.Threading;
using System.Threading.Tasks;

using HoneyGain.Collector.Android.Platform;

using NUnit.Framework;

namespace HoneyGain.Collector.Android.UnitTests
{
    [TestFixture]
    public sealed class CollectorRunCoordinatorTests
    {
        [Test]
        public void GivenANullOperation_WhenRunExclusiveAsyncIsCalled_ThenAnArgumentNullExceptionIsThrown()
            => Assert.That(
                () => new CollectorRunCoordinator().RunExclusiveAsync(null!, CancellationToken.None),
                Throws.TypeOf<ArgumentNullException>());

        [Test]
        public async Task GivenACompletedOperation_WhenRunExclusiveAsyncCompletes_ThenTheCoordinatorIsNotRunning()
        {
            CollectorRunCoordinator coordinator = new();

            await coordinator.RunExclusiveAsync(
                cancellationToken => Task.CompletedTask,
                CancellationToken.None);

            Assert.That(coordinator.IsRunning, Is.False);
        }

        [Test]
        public async Task GivenAnOperation_WhenItIsExecuting_ThenTheCoordinatorIsRunning()
        {
            CollectorRunCoordinator coordinator = new();
            TaskCompletionSource<bool> entered = NewSignal();
            TaskCompletionSource<bool> release = NewSignal();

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
        }

        [Test]
        public async Task GivenAnOperationThatThrows_WhenRunExclusiveAsyncCompletes_ThenTheExceptionIsPropagatedAndTheSlotIsReleased()
        {
            CollectorRunCoordinator coordinator = new();
            InvalidOperationException expected = new("failure");

            InvalidOperationException actual = await Assert.ThrowsAsync<InvalidOperationException>(
                async () => await coordinator.RunExclusiveAsync(
                    cancellationToken => Task.FromException(expected),
                    CancellationToken.None))!;

            Assert.Multiple(() =>
            {
                Assert.That(actual, Is.SameAs(expected));
                Assert.That(coordinator.IsRunning, Is.False);
            });

            await coordinator.RunExclusiveAsync(
                cancellationToken => Task.CompletedTask,
                CancellationToken.None);
        }

        [Test]
        public async Task GivenACancelledTokenBeforeAcquisition_WhenRunExclusiveAsyncIsCalled_ThenTheOperationIsNotStarted()
        {
            CollectorRunCoordinator coordinator = new();
            using CancellationTokenSource cancellationSource = new();
            cancellationSource.Cancel();
            bool started = false;

            Task run = coordinator.RunExclusiveAsync(
                cancellationToken =>
                {
                    started = true;
                    return Task.CompletedTask;
                },
                cancellationSource.Token);

            Assert.That(async () => await run, Throws.InstanceOf<OperationCanceledException>());

            Assert.Multiple(() =>
            {
                Assert.That(started, Is.False);
                Assert.That(coordinator.IsRunning, Is.False);
            });
        }

        [Test]
        public async Task GivenACancelledTokenDuringAnOperation_WhenTheOperationObservesIt_ThenTheSlotIsReleased()
        {
            CollectorRunCoordinator coordinator = new();
            using CancellationTokenSource cancellationSource = new();
            TaskCompletionSource<bool> entered = NewSignal();

            Task run = coordinator.RunExclusiveAsync(
                async cancellationToken =>
                {
                    entered.SetResult(true);
                    await Task.Delay(Timeout.InfiniteTimeSpan, cancellationToken);
                },
                cancellationSource.Token);

            await entered.Task;
            cancellationSource.Cancel();
            Assert.That(async () => await run, Throws.InstanceOf<OperationCanceledException>());

            Assert.That(coordinator.IsRunning, Is.False);
        }

        [Test]
        public async Task GivenConcurrentOperations_WhenTheFirstIsActive_ThenTheSecondWaitsForTheExclusiveSlot()
        {
            CollectorRunCoordinator coordinator = new();
            TaskCompletionSource<bool> firstEntered = NewSignal();
            TaskCompletionSource<bool> releaseFirst = NewSignal();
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
        public async Task GivenAWaitingOperationWithACancelledToken_WhenTheFirstCompletes_ThenTheWaitingOperationIsCancelled()
        {
            CollectorRunCoordinator coordinator = new();
            TaskCompletionSource<bool> firstEntered = NewSignal();
            TaskCompletionSource<bool> releaseFirst = NewSignal();
            using CancellationTokenSource secondCancellationSource = new();

            Task first = coordinator.RunExclusiveAsync(
                async cancellationToken =>
                {
                    firstEntered.SetResult(true);
                    await releaseFirst.Task.WaitAsync(cancellationToken);
                },
                CancellationToken.None);
            await firstEntered.Task;

            Task second = coordinator.RunExclusiveAsync(
                cancellationToken => Task.CompletedTask,
                secondCancellationSource.Token);
            secondCancellationSource.Cancel();
            Assert.That(async () => await second, Throws.InstanceOf<OperationCanceledException>());

            releaseFirst.SetResult(true);
            await first;
            Assert.That(coordinator.IsRunning, Is.False);
        }

        private static TaskCompletionSource<bool> NewSignal()
            => new(TaskCreationOptions.RunContinuationsAsynchronously);
    }
}
