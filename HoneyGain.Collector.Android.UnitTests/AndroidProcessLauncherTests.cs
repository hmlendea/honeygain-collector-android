using System;
using System.ComponentModel;

using HoneyGain.Collector.Android.Platform;
using HoneyGain.ImageRuntime.Processes;

using NUnit.Framework;

namespace HoneyGain.Collector.Android.UnitTests
{
    [TestFixture]
    public sealed class AndroidProcessLauncherTests
    {
        [Test]
        public void GivenANullRequest_WhenStartingAProcess_ThenAnArgumentNullExceptionIsThrown()
            => Assert.That(
                () => new AndroidProcessLauncher().Start(null!),
                Throws.TypeOf<ArgumentNullException>());

        [TestCase(null)]
        [TestCase("")]
        [TestCase(" ")]
        [TestCase("\t")]
        public void GivenAnInvalidExecutablePath_WhenStartingAProcess_ThenAnArgumentExceptionIsThrown(string? executablePath)
        {
            ProcessLaunchRequest request = new() { ExecutablePath = executablePath };

            Assert.That(
                () => new AndroidProcessLauncher().Start(request),
                Throws.TypeOf<ArgumentException>());
        }

        [Test]
        public void GivenANonexistentExecutablePath_WhenStartingAProcess_ThenAStartFailureIsReported()
        {
            ProcessLaunchRequest request = new()
            {
                ExecutablePath = "dummy-executable-that-does-not-exist"
            };

            Assert.That(
                () => new AndroidProcessLauncher().Start(request),
                Throws.TypeOf<Win32Exception>());
        }
    }
}
