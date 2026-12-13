using System;
using System.Linq;

using ArchUnitNET.Domain;
using ArchUnitNET.Fluent;
using ArchUnitNET.NUnit;

using Mono.Cecil;

using NUnit.Framework;

using static ArchUnitNET.Fluent.ArchRuleDefinition;

namespace HoneyGain.Collector.Android.ArchitectureTests
{
    [TestFixture]
    public sealed class ArchitectureFitnessTests
    {
        private const string ArchitectureTestNamespace = "HoneyGain.Collector.Android.ArchitectureTests";
        private const string PlatformNamespace = "HoneyGain.Collector.Android.Platform";

        [Test]
        public void GivenProductionAssembly_WhenInspected_ThenItDeclaresProductionTypes()
        {
            Assert.That(GetProductionTypes(), Is.Not.Empty, "The production assembly must declare types.");
        }

        [Test]
        public void GivenProductionAssembly_WhenInspected_ThenItDoesNotExposeInternalsToTests()
        {
            AssemblyDefinition assembly = AssemblyDefinition.ReadAssembly(ProductionArchitecture.AssemblyPath);
            string[] friends = assembly.CustomAttributes
                .Where(attribute => Equals(attribute.AttributeType.FullName, "System.Runtime.CompilerServices.InternalsVisibleToAttribute"))
                .SelectMany(attribute => attribute.ConstructorArguments)
                .Select(argument => argument.Value?.ToString() ?? string.Empty)
                .ToArray();

            Assert.That(friends, Is.Empty, "Production must not declare InternalsVisibleTo.");
        }

        [Test]
        public void GivenProductionTypes_WhenInspected_ThenTheyResideInTheProductionAssembly()
            => Types()
                .That()
                .ResideInAssembly(ProductionArchitecture.Assembly)
                .Should()
                .Exist()
                .Check(ProductionArchitecture.Model);

        [Test]
        public void GivenAndroidHostTypes_WhenInspected_ThenTheyDoNotDependOnArchitectureTests()
            => Types()
                .That()
                .ResideInAssembly(ProductionArchitecture.Assembly)
                .Should()
                .NotDependOnAny(Types().That().ResideInNamespace(ArchitectureTestNamespace))
                .Because("production code must not depend on its architecture tests")
                .Check(ProductionArchitecture.Model);

        [Test]
        public void GivenPlatformTypes_WhenInspected_ThenTheyDoNotDependOnAndroidHostTypesOutsidePlatform()
            => Types()
                .That()
                .ResideInNamespace(PlatformNamespace)
                .Should()
                .NotDependOnAny(
                    Types()
                        .That()
                        .ResideInNamespace("HoneyGain.Collector.Android")
                        .And()
                        .DoNotResideInNamespace(PlatformNamespace)
                        .And()
                        .DoNotResideInNamespace(PlatformNamespace + "."))
                .Because("platform adapters must not depend on activity or receiver implementations")
                .Check(ProductionArchitecture.Model);

        [Test]
        public void GivenPlatformTypes_WhenInspected_ThenTheyDoNotDependOnArchitectureTestTypes()
            => Types()
                .That()
                .ResideInNamespace(PlatformNamespace)
                .Should()
                .NotDependOnAny(Types().That().ResideInNamespace(ArchitectureTestNamespace))
                .Because("production platform code must remain independent of tests")
                .Check(ProductionArchitecture.Model);

        [Test]
        public void GivenConcreteProductionClasses_WhenInspected_ThenTheyAreSealedOrStatic()
        {
            // Scope exception: the Android toolchain generates the Resource designer
            // type, which is not handwritten and is therefore not subject to the
            // handwritten-code sealing convention.
            TypeDefinition[] classes = GetProductionTypes()
                .Where(type => type.IsClass)
                .Where(type => !type.IsAbstract)
                .Where(type => !Equals(type.Name, "Resource"))
                .ToArray();

            Assert.That(classes, Is.Not.Empty);
            Assert.That(
                classes.Where(type => !type.IsSealed).Select(type => type.FullName),
                Is.Empty,
                "Concrete production classes must be sealed unless designed for inheritance.");
        }

        [Test]
        public void GivenProductionTypes_WhenInspected_ThenNoTypeDependsOnTestAssemblies()
            => Types()
                .That()
                .ResideInAssembly(ProductionArchitecture.Assembly)
                .Should()
                .NotDependOnAny(Types().That().ResideInNamespaceMatching(".*Tests.*"))
                .Because("production types must not depend on test assemblies")
                .Check(ProductionArchitecture.Model);

        private static TypeDefinition[] GetProductionTypes()
        {
            AssemblyDefinition assembly = AssemblyDefinition.ReadAssembly(ProductionArchitecture.AssemblyPath);

            return assembly.MainModule.Types
                .Where(type => !Equals(type.FullName, "<Module>"))
                .ToArray();
        }
    }
}
