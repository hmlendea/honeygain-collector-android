using System;

using HoneyGain.ImageRuntime.Logging;

namespace HoneyGain.Collector.Android.Platform
{
    /// <summary>
    /// Holds the most recent progress that the collector reported, so that the main screen can show it.
    /// </summary>
    public static class CollectorProgressState
    {
        private static readonly object SyncRoot = new();

        private static ImageRuntimeProgress current = new(string.Empty, null);

        /// <summary>
        /// Gets the most recent progress.
        /// </summary>
        public static ImageRuntimeProgress Current
        {
            get
            {
                lock (SyncRoot)
                {
                    return current;
                }
            }
        }

        /// <summary>
        /// Replaces the most recent progress.
        /// </summary>
        /// <param name="progress">The progress to record.</param>
        public static void Set(ImageRuntimeProgress progress)
        {
            ArgumentNullException.ThrowIfNull(progress);

            lock (SyncRoot)
            {
                current = progress;
            }
        }

        /// <summary>
        /// Clears the recorded progress.
        /// </summary>
        public static void Clear() => Set(new ImageRuntimeProgress(string.Empty, null));
    }
}