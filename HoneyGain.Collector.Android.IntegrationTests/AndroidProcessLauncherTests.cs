using System;
using System.ComponentModel;

using HoneyGain.Collector.Android.Platform;
using HoneyGain.ImageRuntime.Processes;

using NUnit.Framework;

namespace HoneyGain.Collector.Android.IntegrationTests
{
    [TestFixture]
    public sealed class AndroidProcessLauncherTests
    {
        [Test]
        public void GivenMissingExecutable_WhenStart_ThenThrowsBeforeStartingProcess()
        {
            AndroidProcessLauncher launcher = new();
            ProcessLaunchRequest request = new();

            Assert.That(
                () => launcher.Start(request),
                Throws.TypeOf<ArgumentException>());
        }

        [Test]
        public void GivenNullRequest_WhenStart_ThenThrows()
        {
            AndroidProcessLauncher launcher = new();

            Assert.That(
                () => launcher.Start(null!),
                Throws.TypeOf<ArgumentNullException>());
        }

        [Test]
        public void GivenInvalidExecutable_WhenStart_ThenReportsStartFailure()
        {
            AndroidProcessLauncher launcher = new();
            ProcessLaunchRequest request = new()
            {
                ExecutablePath = "/path/that/does/not/exist"
            };

            Assert.That(
                () => launcher.Start(request),
                Throws.TypeOf<Win32Exception>());
        }
    }
}