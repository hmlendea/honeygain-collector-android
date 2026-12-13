using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;

using HoneyGain.Collector.Android.Platform;
using HoneyGain.ImageRuntime.Storage;

using NUnit.Framework;

namespace HoneyGain.Collector.Android.IntegrationTests
{
    [TestFixture]
    public sealed class CollectorLogReaderTests
    {
        private string baseDirectory = string.Empty;

        [SetUp]
        public void SetUp()
        {
            baseDirectory = IntegrationTestResources.CreateTemporaryDirectory();
        }

        [TearDown]
        public void TearDown()
        {
            IntegrationTestResources.DeleteTemporaryDirectory(baseDirectory);
        }

        [Test]
        public void GivenMissingLog_WhenReadRecentEntries_ThenReturnsEmpty()
        {
            IEnumerable<string> entries = CollectorLogReader.ReadRecentEntries(baseDirectory, 4);

            Assert.That(entries, Is.Empty);
        }

        [Test]
        public void GivenLogWithBlankAndNonBlankLines_WhenReadRecentEntries_ThenReturnsNewestNonBlankLines()
        {
            ImageRuntimePaths paths = new(baseDirectory);
            paths.EnsureCreated();
            File.WriteAllLines(
                Path.Combine(paths.LogsDirectory, "collector.log"),
                ["old", "", "middle", "new", "   "]);

            IEnumerable<string> entries = CollectorLogReader.ReadRecentEntries(baseDirectory, 2);

            Assert.That(entries, Is.EqualTo(new[] { "new" }));
        }

        [Test]
        public void GivenRotatedLogs_WhenClear_ThenDeletesCurrentAndRotatedFiles()
        {
            ImageRuntimePaths paths = new(baseDirectory);
            paths.EnsureCreated();
            File.WriteAllText(Path.Combine(paths.LogsDirectory, "collector.log"), "current");
            File.WriteAllText(Path.Combine(paths.LogsDirectory, "collector.log.1"), "rotated");
            File.WriteAllText(Path.Combine(paths.LogsDirectory, "other.log"), "keep");

            CollectorLogReader.Clear(baseDirectory);

            Assert.Multiple(() =>
            {
                Assert.That(File.Exists(Path.Combine(paths.LogsDirectory, "collector.log")), Is.False);
                Assert.That(File.Exists(Path.Combine(paths.LogsDirectory, "collector.log.1")), Is.False);
                Assert.That(File.Exists(Path.Combine(paths.LogsDirectory, "other.log")), Is.True);
            });
        }

        [TestCase(null)]
        [TestCase("")]
        [TestCase(" ")]
        public void GivenInvalidBaseDirectory_WhenReadRecentEntries_ThenThrows(string? invalidBaseDirectory)
        {
            Assert.That(
                () => CollectorLogReader.ReadRecentEntries(invalidBaseDirectory!, 4),
                Throws.InstanceOf<ArgumentException>());
        }

        [Test]
        public void GivenZeroMaximumLines_WhenReadRecentEntries_ThenThrows()
        {
            Assert.That(
                () => CollectorLogReader.ReadRecentEntries(baseDirectory, 0),
                Throws.TypeOf<ArgumentOutOfRangeException>());
        }
    }
}