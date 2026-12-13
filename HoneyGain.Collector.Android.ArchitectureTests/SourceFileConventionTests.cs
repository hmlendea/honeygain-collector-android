using System;
using System.Collections.Generic;
using System.Linq;

using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.CSharp.Syntax;

using NUnit.Framework;

namespace HoneyGain.Collector.Android.ArchitectureTests
{
    [TestFixture]
    public sealed class SourceFileConventionTests
    {
        [Test]
        public void GivenProductionSources_WhenChecked_ThenEveryFileDeclaresOneMatchingType()
        {
            IReadOnlyList<string> sources = GetProductionSources();

            foreach (string source in sources)
            {
                IReadOnlyList<string> declaredTypes = GetDeclaredTypeNames(source);

                Assert.That(
                    declaredTypes,
                    Has.Count.EqualTo(1),
                    $"{source}: exactly one declared type is required.");
                Assert.That(
                    declaredTypes[0],
                    Is.EqualTo(GetFileStem(source)),
                    $"{source}: the declared type must match the file name.");
            }
        }

        [Test]
        public void GivenProductionSources_WhenChecked_ThenNamespacesUseBlockSyntaxAndMatchFolders()
        {
            foreach (string source in GetProductionSources())
            {
                SyntaxNode root = CSharpSyntaxTree.ParseText(
                    ArchitectureResources.ReadResource(ArchitectureResources.ProductionSourcePrefix, source),
                    path: source).GetRoot();
                string[] namespaces = root.DescendantNodes()
                    .OfType<NamespaceDeclarationSyntax>()
                    .Select(declaration => declaration.Name.ToString())
                    .ToArray();

                Assert.That(
                    root.DescendantNodes().OfType<FileScopedNamespaceDeclarationSyntax>(),
                    Is.Empty,
                    $"{source}: file-scoped namespaces are not allowed.");
                Assert.That(
                    namespaces,
                    Has.Length.EqualTo(1),
                    $"{source}: exactly one block namespace is required.");
                Assert.That(
                    namespaces[0],
                    Is.EqualTo(GetExpectedNamespace(source)),
                    $"{source}: namespace must follow the folder path.");
            }
        }

        [Test]
        public void GivenProductionSources_WhenChecked_ThenTopLevelStatementsNestedTypesAndRegionsAreAbsent()
        {
            foreach (string source in GetProductionSources())
            {
                SyntaxNode root = CSharpSyntaxTree.ParseText(
                    ArchitectureResources.ReadResource(ArchitectureResources.ProductionSourcePrefix, source),
                    path: source).GetRoot();

                Assert.That(root.DescendantNodes().OfType<GlobalStatementSyntax>(), Is.Empty, $"{source}: top-level statements are not allowed.");
                Assert.That(
                    root.DescendantNodes().OfType<BaseTypeDeclarationSyntax>().Any(node => node.Parent is TypeDeclarationSyntax),
                    Is.False,
                    $"{source}: nested types are not allowed.");
                Assert.That(
                    root.DescendantTrivia().Any(trivia => trivia.RawKind == (int)SyntaxKind.RegionDirectiveTrivia),
                    Is.False,
                    $"{source}: regions are not allowed.");
            }
        }

        [Test]
        public void GivenProductionSources_WhenChecked_ThenParameterAndSignatureRulesAreSatisfied()
        {
            foreach (string source in GetProductionSources())
            {
                SyntaxNode root = CSharpSyntaxTree.ParseText(
                    ArchitectureResources.ReadResource(ArchitectureResources.ProductionSourcePrefix, source),
                    path: source).GetRoot();
                IEnumerable<ParameterSyntax> parameters = root.DescendantNodes().OfType<ParameterSyntax>();

                Assert.That(parameters.Any(parameter => parameter.Default is not null), Is.False, $"{source}: optional parameters are not allowed.");
                Assert.That(parameters.Any(parameter => parameter.Modifiers.Any(modifier => modifier.RawKind == (int)SyntaxKind.RefKeyword)), Is.False, $"{source}: ref parameters are not allowed.");
                Assert.That(parameters.Any(parameter => parameter.Modifiers.Any(modifier => modifier.RawKind == (int)SyntaxKind.OutKeyword)), Is.False, $"{source}: out parameters are not allowed.");
                Assert.That(
                    root.DescendantNodes().OfType<BaseMethodDeclarationSyntax>().Any(method => method.ParameterList.Parameters.Count > 7),
                    Is.False,
                    $"{source}: methods and constructors must have at most seven parameters.");
                Assert.That(
                    root.DescendantNodes().OfType<AnonymousFunctionExpressionSyntax>().Any(lambda => GetLambdaParameterCount(lambda) > 7),
                    Is.False,
                    $"{source}: lambdas must have at most seven parameters.");
            }
        }

        [Test]
        public void GivenProductionSources_WhenChecked_ThenNullableDirectivesAndUnbracedBodiesAreAbsent()
        {
            foreach (string source in GetProductionSources())
            {
                string content = ArchitectureResources.ReadResource(ArchitectureResources.ProductionSourcePrefix, source);
                SyntaxNode root = CSharpSyntaxTree.ParseText(content, path: source).GetRoot();
                IEnumerable<StatementSyntax> unbraced = root.DescendantNodes()
                    .OfType<StatementSyntax>()
                    .Where(statement => statement.Parent is IfStatementSyntax or ForStatementSyntax or ForEachStatementSyntax or WhileStatementSyntax or DoStatementSyntax)
                    .Where(statement => statement is not BlockSyntax)
                    .ToArray();

                Assert.That(content, Does.Not.Match(@"(?m)^\s*#nullable\s+"), $"{source}: nullable directives are configured in the project.");
                Assert.That(unbraced, Is.Empty, $"{source}: control-flow bodies must use braces.");
            }
        }

        private static IReadOnlyList<string> GetProductionSources()
        {
            IReadOnlyList<string> sources = ArchitectureResources.GetResourcePaths(ArchitectureResources.ProductionSourcePrefix);
            Assert.That(sources, Is.Not.Empty, "No production source files were embedded.");

            return sources;
        }

        private static IReadOnlyList<string> GetDeclaredTypeNames(string source)
        {
            SyntaxNode root = CSharpSyntaxTree.ParseText(
                ArchitectureResources.ReadResource(ArchitectureResources.ProductionSourcePrefix, source),
                path: source).GetRoot();

            return root.DescendantNodes()
                .OfType<BaseTypeDeclarationSyntax>()
                .Select(node => node.Identifier.ValueText)
                .Concat(root.DescendantNodes().OfType<DelegateDeclarationSyntax>().Select(node => node.Identifier.ValueText))
                .ToArray();
        }

        private static string GetExpectedNamespace(string source)
        {
            int separator = source.LastIndexOf('/');

            if (separator < 0)
            {
                return "HoneyGain.Collector.Android";
            }

            return "HoneyGain.Collector.Android." + source.Substring(0, separator).Replace('/', '.');
        }

        private static string GetFileStem(string source)
        {
            int separator = source.LastIndexOf('/');
            string fileName = source.Substring(separator + 1);

            return fileName.Substring(0, fileName.LastIndexOf('.'));
        }

        private static int GetLambdaParameterCount(AnonymousFunctionExpressionSyntax lambda)
        {
            if (lambda is ParenthesizedLambdaExpressionSyntax parenthesizedLambda)
            {
                return parenthesizedLambda.ParameterList.Parameters.Count;
            }

            return 1;
        }
    }
}
