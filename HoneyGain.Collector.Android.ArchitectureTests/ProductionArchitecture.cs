using System;
using System.IO;
using System.Linq;
using System.Reflection;

using ArchUnitNET.Domain;
using ArchUnitNET.Loader;

using Assembly = System.Reflection.Assembly;

namespace HoneyGain.Collector.Android.ArchitectureTests
{
    internal static class ProductionArchitecture
    {
        internal static string AssemblyPath { get; } = FindAssemblyPath();

        internal static Assembly Assembly { get; } = Assembly.LoadFrom(AssemblyPath);

        internal static Architecture Model { get; } = new ArchLoader()
            .LoadAssemblies(Assembly)
            .Build();

        internal static IObjectProvider<IType> ProductionTypes { get; } = ArchUnitNET.Fluent.ArchRuleDefinition
            .Types()
            .That()
            .ResideInAssembly(Assembly)
            .As("HoneyGain Collector production types");

        private static string FindAssemblyPath()
        {
            string[] candidates = Directory.GetFiles(
                AppContext.BaseDirectory,
                "HoneyGain.Collector.Android.dll",
                SearchOption.AllDirectories);
            string? path = candidates
                .Where(candidate => !Equals(
                    Path.GetFileName(Path.GetDirectoryName(candidate)),
                    "HoneyGain.Collector.Android.ArchitectureTests"))
                .OrderBy(candidate => candidate, StringComparer.Ordinal)
                .FirstOrDefault();

            if (path is null)
            {
                throw new FileNotFoundException("The production Android assembly was not found.");
            }

            return path;
        }
    }
}
