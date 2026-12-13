using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Xml.Linq;

using NUnit.Framework;

namespace HoneyGain.Collector.Android.ArchitectureTests
{
    [TestFixture]
    public sealed class ProjectConventionTests
    {
        private static readonly string[] ProjectNames =
        [
            "HoneyGain.Collector.Android",
            "HoneyGain.Collector.Android.ArchitectureTests",
            "HoneyGain.Collector.Android.IntegrationTests"
        ];

        [Test]
        public void GivenProjects_WhenChecked_ThenRequiredBuildPropertiesAreDeclared()
        {
            foreach (string projectName in ProjectNames)
            {
                XElement project = LoadProject(projectName);

                Assert.That(GetValue(project, "ImplicitUsings"), Is.EqualTo("disable"), $"{projectName}: implicit usings must be disabled.");
                Assert.That(GetValue(project, "LangVersion"), Is.EqualTo("latest"), $"{projectName}: latest language version is required.");
                Assert.That(GetValue(project, "IsPackable"), Is.EqualTo("false"), $"{projectName}: project must not be packable.");
                Assert.That(GetValue(project, "Nullable"), Is.EqualTo("enable"), $"{projectName}: nullable must be enabled.");
                Assert.That(
                    project.Descendants().Where(element => element.Name.LocalName is "TargetFramework" or "TargetFrameworks")
                        .SelectMany(element => element.Value.Split(';'))
                        .All(IsSupportedFramework),
                    Is.True,
                    $"{projectName}: all target frameworks must be .NET 10 or newer.");
            }
        }

        [Test]
        public void GivenArchitectureProject_WhenChecked_ThenItDeclaresTestMetadataAndOrderedPackages()
        {
            XElement project = LoadProject("HoneyGain.Collector.Android.ArchitectureTests");

            Assert.That(GetValue(project, "IsTestProject"), Is.EqualTo("true"));
            Assert.That(GetValue(project, "ExcludeFromCodeCoverage"), Is.EqualTo("true"));

            string[] packages = project.Descendants("PackageReference")
                .Select(element => (string)element.Attribute("Include")!)
                .ToArray();

            Assert.That(packages, Is.EqualTo(packages.OrderBy(package => package, StringComparer.OrdinalIgnoreCase).ToArray()));
        }

        [Test]
        public void GivenSolution_WhenChecked_ThenProjectsUseTheRequiredOrderAndShape()
        {
            XDocument solution = XDocument.Load(Path.Combine(FindRootDirectory(), "HoneyGain.Collector.Android.slnx"));
            XElement root = solution.Root!;
            string[] expected = ProjectNames.Select(project => $"{project}/{project}.csproj").ToArray();

            Assert.Multiple(() =>
            {
                Assert.That(solution.Declaration, Is.Null, "The solution must not have an XML declaration.");
                Assert.That(root.Name.LocalName, Is.EqualTo("Solution"));
                Assert.That(root.Attributes(), Is.Empty);
                Assert.That(root.Elements().Select(element => (string?)element.Attribute("Path")), Is.EqualTo(expected));
                Assert.That(root.Elements().All(element => element.Attributes().Count() is 1 && !element.HasElements));
            });
        }

        private static XElement LoadProject(string projectName)
            => XDocument.Load(Path.Combine(FindRootDirectory(), projectName, $"{projectName}.csproj")).Root!;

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

        private static string? GetValue(XElement project, string propertyName)
            => project.Descendants(propertyName).Select(element => (string?)element.Value).FirstOrDefault();

        private static bool IsSupportedFramework(string framework)
        {
            if (!framework.StartsWith("net", StringComparison.Ordinal))
            {
                return false;
            }

            string version = framework.Substring(3).Split('-')[0];

            return Version.TryParse(version, out Version? parsed) && parsed.Major >= 10;
        }
    }
}
