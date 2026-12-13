using System;
using System.IO;
using System.Linq;

using Microsoft.CodeAnalysis.CSharp;

using NUnit.Framework;

namespace HoneyGain.Collector.Android.ArchitectureTests
{
    [TestFixture]
    public sealed class TestSourceConventionTests
    {
        [Test]
        public void GivenArchitectureTestSources_WhenChecked_ThenTheyUseBlockNamespacesAndNoRegions()
        {
            string rootDirectory = FindRootDirectory();
            string projectDirectory = Path.Combine(rootDirectory, "HoneyGain.Collector.Android.ArchitectureTests");
            string[] sources = Directory.GetFiles(projectDirectory, "*.cs", SearchOption.AllDirectories)
                .Where(path => !path.Contains(Path.DirectorySeparatorChar + "bin" + Path.DirectorySeparatorChar, StringComparison.Ordinal))
                .Where(path => !path.Contains(Path.DirectorySeparatorChar + "obj" + Path.DirectorySeparatorChar, StringComparison.Ordinal))
                .OrderBy(path => path, StringComparer.Ordinal)
                .ToArray();

            Assert.That(sources, Is.Not.Empty);

            foreach (string source in sources)
            {
                string content = File.ReadAllText(source);
                var root = CSharpSyntaxTree.ParseText(content, path: source).GetRoot();

                Assert.That(root.DescendantNodes().OfType<Microsoft.CodeAnalysis.CSharp.Syntax.FileScopedNamespaceDeclarationSyntax>(), Is.Empty, source);
                Assert.That(root.DescendantTrivia().Any(trivia => trivia.RawKind == (int)Microsoft.CodeAnalysis.CSharp.SyntaxKind.RegionDirectiveTrivia), Is.False, source);
            }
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
