using System;
using System.IO;
using System.Linq;
using System.Xml.Linq;

using NUnit.Framework;

namespace HoneyGain.Collector.Android.IntegrationTests
{
    [TestFixture]
    public sealed class IntegrationProjectConventionTests
    {
        [Test]
        public void GivenIntegrationProject_WhenInspected_ThenItUsesTheDedicatedTestProjectContract()
        {
            string rootDirectory = FindRootDirectory();
            XDocument document = XDocument.Load(Path.Combine(
                rootDirectory,
                "HoneyGain.Collector.Android.IntegrationTests",
                "HoneyGain.Collector.Android.IntegrationTests.csproj"));
            XElement project = document.Root!;
            string[] packages = project.Descendants("PackageReference")
                .Select(element => (string)element.Attribute("Include")!)
                .ToArray();

            Assert.Multiple(() =>
            {
                Assert.That(project.Descendants("TargetFramework").Single().Value, Is.EqualTo("net10.0"));
                Assert.That(project.Descendants("IsTestProject").Single().Value, Is.EqualTo("true"));
                Assert.That(project.Descendants("IsPackable").Single().Value, Is.EqualTo("false"));
                Assert.That(project.Descendants("Nullable").Single().Value, Is.EqualTo("enable"));
                Assert.That(packages, Does.Contain("NUnit"));
                Assert.That(packages, Does.Contain("Microsoft.NET.Test.Sdk"));
                Assert.That(packages, Does.Contain("HoneyGain.ImageRuntime"));
            });
        }

        private static string FindRootDirectory()
        {
            DirectoryInfo? directory = new(AppContext.BaseDirectory);

            while (directory is not null)
            {
                if (File.Exists(Path.Combine(directory.FullName, "HoneyGain.Collector.Android.slnx")))
                {
                    return directory.FullName;
                }

                directory = directory.Parent;
            }

            throw new DirectoryNotFoundException("The repository root could not be located.");
        }
    }
}