using System;
using System.Runtime.InteropServices;

using HoneyGain.ImageRuntime.Configuration;
using HoneyGain.ImageRuntime.Runtime;

namespace HoneyGain.Collector.Android.Platform
{
    /// <summary>
    /// Provides the settings store and the platform description of the running device.
    /// </summary>
    public static class CollectorPlatform
    {
        /// <summary>
        /// Creates the store that loads and persists the settings.
        /// </summary>
        /// <param name="baseDirectory">The private application directory.</param>
        /// <returns>The settings store.</returns>
        public static ISettingsStore CreateSettingsStore(string baseDirectory)
        {
            ArgumentException.ThrowIfNullOrWhiteSpace(baseDirectory);

            return new JsonSettingsStore(baseDirectory, new ImageRuntimeSettings());
        }

        /// <summary>
        /// Describes the processor architecture on which the application runs.
        /// </summary>
        /// <returns>The platform description.</returns>
        /// <exception cref="PlatformNotSupportedException">Thrown when the processor architecture cannot host the image.</exception>
        public static RuntimePlatform CreateRuntimePlatform()
        {
            string architecture = RuntimeInformation
                .OSArchitecture
                .ToString()
                .ToLowerInvariant();

            try
            {
                return RuntimePlatform.FromArchitecture(architecture);
            }
            catch (ArgumentOutOfRangeException exception)
            {
                throw new PlatformNotSupportedException(
                    string.Concat("The image cannot run on the ", architecture, " architecture."),
                    exception);
            }
        }
    }
}