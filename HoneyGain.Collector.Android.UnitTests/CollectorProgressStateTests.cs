using System;
using System.Collections.Generic;
using System.Threading.Tasks;

using HoneyGain.Collector.Android.Platform;
using HoneyGain.ImageRuntime.Logging;

using NUnit.Framework;

namespace HoneyGain.Collector.Android.UnitTests
{
    [TestFixture]
    public sealed class CollectorProgressStateTests
    {
        [SetUp]
        public void SetUp()
            => CollectorProgressState.Clear();

        [TearDown]
        public void TearDown()
            => CollectorProgressState.Clear();

        [Test]
        public void GivenAProgress_WhenSet_ThenCurrentReturnsTheSameInstance()
        {
            ImageRuntimeProgress progress = new("Downloading", 0.5);

            CollectorProgressState.Set(progress);

            Assert.That(CollectorProgressState.Current, Is.SameAs(progress));
        }

        [TestCase("", null)]
        [TestCase("Starting", 0)]
        [TestCase("Complete", 1)]
        public void GivenAProgress_WhenSet_ThenItsValuesAreAvailable(string message, double? fraction)
        {
            ImageRuntimeProgress progress = new(message, fraction);

            CollectorProgressState.Set(progress);

            Assert.Multiple(() =>
            {
                Assert.That(CollectorProgressState.Current.Message, Is.EqualTo(message));
                Assert.That(CollectorProgressState.Current.Fraction, Is.EqualTo(fraction));
            });
        }

        [Test]
        public void GivenSeveralProgressValues_WhenSetRepeatedly_ThenTheNewestValueIsCurrent()
        {
            ImageRuntimeProgress first = new("First", 0.25);
            ImageRuntimeProgress second = new("Second", 0.75);

            CollectorProgressState.Set(first);
            CollectorProgressState.Set(second);

            Assert.That(CollectorProgressState.Current, Is.SameAs(second));
        }

        [Test]
        public void GivenProgress_WhenCleared_ThenTheDefaultProgressIsCurrent()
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
        public void GivenANullProgress_WhenSet_ThenAnArgumentNullExceptionIsThrown()
            => Assert.That(
                () => CollectorProgressState.Set(null!),
                Throws.TypeOf<ArgumentNullException>());

        [Test]
        public async Task GivenConcurrentWriters_WhenSettingProgress_ThenTheStateRemainsACompleteProgressObject()
        {
            ImageRuntimeProgress[] progressValues =
            [
                new("First", 0.25),
                new("Second", 0.5),
                new("Third", 0.75),
                new("Complete", 1)
            ];

            Task[] writers = [
                Task.Run(() => CollectorProgressState.Set(progressValues[0])),
                Task.Run(() => CollectorProgressState.Set(progressValues[1])),
                Task.Run(() => CollectorProgressState.Set(progressValues[2])),
                Task.Run(() => CollectorProgressState.Set(progressValues[3]))
            ];

            await Task.WhenAll(writers);

            Assert.That(CollectorProgressState.Current, Is.AnyOf(progressValues));
        }
    }
}
