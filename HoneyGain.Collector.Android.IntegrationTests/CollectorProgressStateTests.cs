using System;

using HoneyGain.Collector.Android.Platform;
using HoneyGain.ImageRuntime.Logging;

using NUnit.Framework;

namespace HoneyGain.Collector.Android.IntegrationTests
{
    [TestFixture]
    public sealed class CollectorProgressStateTests
    {
        [SetUp]
        public void SetUp()
        {
            CollectorProgressState.Clear();
        }

        [Test]
        public void GivenProgress_WhenSet_ThenCurrentReturnsTheSameProgress()
        {
            ImageRuntimeProgress progress = new("Downloading", 0.5);

            CollectorProgressState.Set(progress);

            Assert.That(CollectorProgressState.Current, Is.SameAs(progress));
        }

        [Test]
        public void GivenProgress_WhenClear_ThenCurrentIsReset()
        {
            CollectorProgressState.Set(new ImageRuntimeProgress("Running", 1));

            CollectorProgressState.Clear();

            Assert.Multiple(() =>
            {
                Assert.That(CollectorProgressState.Current.Message, Is.Empty);
                Assert.That(CollectorProgressState.Current.Fraction, Is.Null);
            });
        }

        [Test]
        public void GivenNullProgress_WhenSet_ThenThrows()
        {
            Assert.That(
                () => CollectorProgressState.Set(null!),
                Throws.TypeOf<ArgumentNullException>());
        }
    }
}