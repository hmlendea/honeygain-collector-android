using System.Threading;
using System.Threading.Tasks;

using HoneyGain.Collector.Android.Platform;
using HoneyGain.ImageRuntime.Configuration;
using HoneyGain.ImageRuntime.Service;

using NUnit.Framework;

namespace HoneyGain.Collector.Android.IntegrationTests
{
    [TestFixture]
    public sealed class CollectingConditionsDeferredImageRunnerTests
    {
        [Test]
        public async Task GivenCollectingNotPermitted_WhenRun_ThenRunIsDeferredWithoutStartingImage()
        {
            FakeImageRunner inner = new();
            CollectingConditionsDeferredImageRunner runner = new(inner, () => false);

            ImageRunReport report = await runner.RunAsync(new ImageRuntimeSettings(), CancellationToken.None);

            Assert.Multiple(() =>
            {
                Assert.That(inner.RunCount, Is.EqualTo(0));
                Assert.That(report.Execution, Is.Null);
                Assert.That(report.Message, Is.EqualTo(CollectingConditionsDeferredImageRunner.DeferredMessage));
            });
        }

        [Test]
        public async Task GivenCollectingPermitted_WhenRun_ThenInnerRunnerIsInvoked()
        {
            FakeImageRunner inner = new();
            CollectingConditionsDeferredImageRunner runner = new(inner, () => true);

            ImageRunReport report = await runner.RunAsync(new ImageRuntimeSettings(), CancellationToken.None);

            Assert.Multiple(() =>
            {
                Assert.That(inner.RunCount, Is.EqualTo(1));
                Assert.That(report, Is.SameAs(inner.Report));
            });
        }

        private sealed class FakeImageRunner : IImageRunner
        {
            public int RunCount { get; private set; }

            public ImageRunReport Report { get; } = new("digest", false, 0, "started", null);

            public Task<ImageRunReport> RunAsync(ImageRuntimeSettings settings, CancellationToken cancellationToken)
            {
                RunCount++;

                return Task.FromResult(Report);
            }
        }
    }
}
