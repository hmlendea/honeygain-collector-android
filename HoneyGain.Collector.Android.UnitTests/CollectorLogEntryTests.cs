using System;

using HoneyGain.Collector.Android.Platform;

using NUnit.Framework;

namespace HoneyGain.Collector.Android.UnitTests
{
    [TestFixture]
    public sealed class CollectorLogEntryTests
    {
        private const char FieldSeparator = '\uFF5C';
        private const char PropertySeparator = '\u0375';
        private const char KeyValueSeparator = '\uFF1D';

        private const string FullTimestamp = "2026-12-13T10:11:12.0000000+00:00";
        private const string ShortTimestamp = "10:11:12";
        private const string MessageKey = "Message";
        private const string OperationKey = "Operation";
        private const string StatusKey = "OperationStatus";

        [Test]
        public void GivenANullRawLog_WhenConstructed_ThenAnArgumentNullExceptionIsThrown()
            => Assert.That(
                () => new CollectorLogEntry(null!),
                Throws.TypeOf<ArgumentNullException>());

        [TestCase("")]
        [TestCase("plain line")]
        [TestCase("no separators at all")]
        public void GivenALineWithoutFourFields_WhenConstructed_ThenTheRawLineIsReturned(string rawLog)
            => Assert.That(
                Summarise(rawLog),
                Is.EqualTo(rawLog));

        [Test]
        public void GivenALineWithExactlyThreeFields_WhenConstructed_ThenTheRawLineIsReturned()
        {
            string rawLog = $"{FullTimestamp}{FieldSeparator}Information{FieldSeparator}Collector";

            Assert.That(Summarise(rawLog), Is.EqualTo(rawLog));
        }

        [Test]
        public void GivenAFourFieldLine_WhenConstructed_ThenTheRawLogIsExposedUnchanged()
        {
            string rawLog = BuildLine(Property(MessageKey, "Hello"));
            CollectorLogEntry entry = new(rawLog);

            Assert.That(entry.RawLog, Is.EqualTo(rawLog));
        }

        [Test]
        public void GivenAMessageProperty_WhenConstructed_ThenTheShortTimestampAndMessageAreReturned()
            => Assert.That(
                Summarise(BuildLine(Property(MessageKey, "Hello"))),
                Is.EqualTo($"{ShortTimestamp}  Hello"));

        [Test]
        public void GivenAMessageWithSurroundingSpaces_WhenConstructed_ThenTheSpacesArePreserved()
            => Assert.That(
                Summarise(BuildLine(Property(MessageKey, " Hello "))),
                Is.EqualTo($"{ShortTimestamp}   Hello "));

        [Test]
        public void GivenAnEmptyMessageAndNoOtherProperties_WhenConstructed_ThenOnlyTheTimestampIsReturned()
            => Assert.That(
                Summarise(BuildLine(Property(MessageKey, string.Empty))),
                Is.EqualTo($"{ShortTimestamp}  "));

        [Test]
        public void GivenAWhitespaceOnlyMessageWithOperationAndStatus_WhenConstructed_ThenTheOperationAndStatusAreReturned()
        {
            string properties = string.Concat(
                Property(MessageKey, "   "),
                PropertySeparator,
                Property(OperationKey, "Run"),
                PropertySeparator,
                Property(StatusKey, "Success"));

            Assert.That(
                Summarise(BuildLine(properties)),
                Is.EqualTo($"{ShortTimestamp}  Run Success"));
        }

        [Test]
        public void GivenAMessageAlongsideOperationAndStatus_WhenConstructed_ThenTheMessageTakesPrecedence()
        {
            string properties = string.Concat(
                Property(MessageKey, "Resolved"),
                PropertySeparator,
                Property(OperationKey, "Run"),
                PropertySeparator,
                Property(StatusKey, "Success"));

            Assert.That(
                Summarise(BuildLine(properties)),
                Is.EqualTo($"{ShortTimestamp}  Resolved"));
        }

        [Test]
        public void GivenAnOperationAndAStatus_WhenConstructed_ThenBothAreReturned()
        {
            string properties = string.Concat(
                Property(OperationKey, "Run"),
                PropertySeparator,
                Property(StatusKey, "Success"));

            Assert.That(
                Summarise(BuildLine(properties)),
                Is.EqualTo($"{ShortTimestamp}  Run Success"));
        }

        [Test]
        public void GivenAnOperationOnly_WhenConstructed_ThenTheOperationIsReturned()
            => Assert.That(
                Summarise(BuildLine(Property(OperationKey, "Run"))),
                Is.EqualTo($"{ShortTimestamp}  Run"));

        [Test]
        public void GivenAStatusOnly_WhenConstructed_ThenALeadingSpacePrecedesTheStatus()
            => Assert.That(
                Summarise(BuildLine(Property(StatusKey, "Success"))),
                Is.EqualTo($"{ShortTimestamp}   Success"));

        [Test]
        public void GivenAPropertyWithoutAKeyValueSeparator_WhenConstructed_ThenNoDescriptionIsReturned()
            => Assert.That(
                Summarise(BuildLine("NotAProperty")),
                Is.EqualTo($"{ShortTimestamp}  "));

        [Test]
        public void GivenAnUnknownProperty_WhenConstructed_ThenNoDescriptionIsReturned()
            => Assert.That(
                Summarise(BuildLine(Property("Device", "Phone"))),
                Is.EqualTo($"{ShortTimestamp}  "));

        [Test]
        public void GivenALowerCaseMessageProperty_WhenConstructed_ThenThePropertyIsIgnored()
            => Assert.That(
                Summarise(BuildLine(Property("message", "Hello"))),
                Is.EqualTo($"{ShortTimestamp}  "));

        [Test]
        public void GivenDuplicateMessageProperties_WhenConstructed_ThenTheLastValueWins()
        {
            string properties = string.Concat(
                Property(MessageKey, "first"),
                PropertySeparator,
                Property(MessageKey, "second"));

            Assert.That(
                Summarise(BuildLine(properties)),
                Is.EqualTo($"{ShortTimestamp}  second"));
        }

        [Test]
        public void GivenAMessageValueContainingAKeyValueSeparator_WhenConstructed_ThenTheWholeRemainderIsTheValue()
        {
            string properties = Property(MessageKey, $"a{KeyValueSeparator}b");

            Assert.That(
                Summarise(BuildLine(properties)),
                Is.EqualTo($"{ShortTimestamp}  a{KeyValueSeparator}b"));
        }

        [Test]
        public void GivenAMessageValueContainingAPropertySeparator_WhenConstructed_ThenOnlyTheFirstSegmentIsKept()
        {
            string properties = string.Concat(
                Property(MessageKey, "a"),
                PropertySeparator,
                "b");

            Assert.That(
                Summarise(BuildLine(properties)),
                Is.EqualTo($"{ShortTimestamp}  a"));
        }

        [Test]
        public void GivenMoreThanFourFields_WhenConstructed_ThenTheTrailingSeparatorsBecomePartOfTheValue()
        {
            string rawLog = string.Concat(BuildLine(Property(MessageKey, "Hi")), FieldSeparator, "extra");

            Assert.That(
                Summarise(rawLog),
                Is.EqualTo($"{ShortTimestamp}  Hi{FieldSeparator}extra"));
        }

        [Test]
        public void GivenATrailingPropertySeparator_WhenConstructed_ThenTheMessageIsStillReturned()
        {
            string properties = string.Concat(Property(MessageKey, "Hi"), PropertySeparator);

            Assert.That(
                Summarise(BuildLine(properties)),
                Is.EqualTo($"{ShortTimestamp}  Hi"));
        }

        [Test]
        public void GivenAShortTimestampField_WhenConstructed_ThenTheWholeFieldIsUsedAsTheTimestamp()
            => Assert.That(
                Summarise(BuildLine("abc", Property(MessageKey, "Hi"))),
                Is.EqualTo("abc  Hi"));

        [Test]
        public void GivenANineteenCharacterTimestampField_WhenConstructed_ThenOnlyTheTimePartIsUsed()
            => Assert.That(
                Summarise(BuildLine("2026-12-13T10:11:12", Property(MessageKey, "Hi"))),
                Is.EqualTo("10:11:12  Hi"));

        [Test]
        public void GivenAUnicodeMessage_WhenConstructed_ThenItIsPreserved()
            => Assert.That(
                Summarise(BuildLine(Property(MessageKey, "Florești"))),
                Is.EqualTo($"{ShortTimestamp}  Florești"));

        [Test]
        public void GivenAFourFieldLineWithNoProperties_WhenConstructed_ThenOnlyTheTimestampIsReturned()
            => Assert.That(
                Summarise(BuildLine(string.Empty)),
                Is.EqualTo($"{ShortTimestamp}  "));

        private static string BuildLine(string properties)
            => $"{FullTimestamp}{FieldSeparator}Information{FieldSeparator}Collector{FieldSeparator}{properties}";

        private static string BuildLine(string timestamp, string properties)
            => $"{timestamp}{FieldSeparator}Information{FieldSeparator}Collector{FieldSeparator}{properties}";

        private static string Property(string name, string value)
            => $"{name}{KeyValueSeparator}{value}";

        private static string Summarise(string rawLog)
            => new CollectorLogEntry(rawLog).Summary;
    }
}
