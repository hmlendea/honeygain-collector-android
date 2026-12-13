using System;
using System.IO;

namespace HoneyGain.Collector.Android.IntegrationTests
{
    internal static class IntegrationTestResources
    {
        internal static string CreateTemporaryDirectory()
        {
            string path = Path.Combine(Path.GetTempPath(), string.Concat("honeygain-android-tests-", Guid.NewGuid().ToString("N")));
            Directory.CreateDirectory(path);

            return path;
        }

        internal static void DeleteTemporaryDirectory(string path)
        {
            if (Directory.Exists(path))
            {
                Directory.Delete(path, true);
            }
        }
    }
}