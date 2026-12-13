using System;
using System.Threading;
using System.Threading.Tasks;

using HoneyGain.ImageRuntime.Logging;

namespace HoneyGain.Collector.Android.Platform
{
    /// <summary>
    /// Composes and runs the collector on the Android platform.
    /// </summary>
    public interface IAndroidCollectorRuntime : IDisposable
    {
        /// <summary>
        /// Gets the log that records the progress and the output of the collector.
        /// </summary>
        IImageRuntimeLog Log { get; }

        /// <summary>
        /// Gets a value indicating whether a run is in progress.
        /// </summary>
        bool IsRunning { get; }

        /// <summary>
        /// Runs the image continuously until cancellation.
        /// </summary>
        /// <param name="cancellationToken">The token that cancels the loop.</param>
        Task RunContinuouslyAsync(CancellationToken cancellationToken);

        /// <summary>
        /// Records the failure of a run.
        /// </summary>
        /// <param name="exception">The exception that terminated the run.</param>
        void ReportFailure(Exception exception);
    }
}