using System;
using System.Reflection;

using NUnit.Framework;

namespace HoneyGain.Collector.Android.IntegrationTests
{
    [TestFixture]
    public sealed class CollectorLogEntryTests
    {
        [TestCase("plain line", "plain line")]
        [TestCase("2026-12-13T10:11:12.0000000+00:00｜x｜x｜Message＝Hello", "10:11:12  Hello")]
        [TestCase("2026-12-13T10:11:12.0000000+00:00｜x｜x｜Operation＝Run͵OperationStatus＝Success", "10:11:12  Run Success")]
        public void GivenRawLog_WhenConstructed_ThenSummaryContainsExpectedDescription(string rawLog, string expectedSummary)
        {
            Type type = typeof(HoneyGain.Collector.Android.Platform.CollectorLogReader).Assembly
                .GetType("HoneyGain.Collector.Android.Platform.CollectorLogEntry")!;
            ConstructorInfo constructor = type.GetConstructor(
                BindingFlags.Instance | BindingFlags.NonPublic,
                null,
                [typeof(string)],
                null)!;
            object entry = constructor.Invoke([rawLog]);
            string summary = (string)type.GetProperty("Summary", BindingFlags.Instance | BindingFlags.NonPublic)!.GetValue(entry)!;

            Assert.That(summary, Is.EqualTo(expectedSummary));
        }

        [Test]
        public void GivenNullRawLog_WhenConstructed_ThenThrows()
        {
            Type type = typeof(HoneyGain.Collector.Android.Platform.CollectorLogReader).Assembly
                .GetType("HoneyGain.Collector.Android.Platform.CollectorLogEntry")!;
            ConstructorInfo constructor = type.GetConstructor(
                BindingFlags.Instance | BindingFlags.NonPublic,
                null,
                [typeof(string)],
                null)!;

            TargetInvocationException exception = Assert.Throws<TargetInvocationException>(() => constructor.Invoke([null]))!;

            Assert.That(exception.InnerException, Is.TypeOf<ArgumentNullException>());
        }
    }
}