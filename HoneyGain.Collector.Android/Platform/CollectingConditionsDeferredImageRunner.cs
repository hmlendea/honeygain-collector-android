using System;
using System.Threading;
using System.Threading.Tasks;

using HoneyGain.ImageRuntime.Configuration;
using HoneyGain.ImageRuntime.Service;

namespace HoneyGain.Collector.Android.Platform
{
    /// <summary>
    /// Defers an image run while the collecting conditions do not permit collecting.
    /// </summary>
    internal sealed class CollectingConditionsDeferredImageRunner : IImageRunner
    {
        /// <summary>
        /// The message reported when a run is deferred by the collecting conditions.
        /// </summary>
        internal const string DeferredMessage = "Collecting is not permitted under the current conditions. Retrying later.";

        private readonly IImageRunner runner;
        private readonly Func<bool> isCollectingPermitted;

        /// <summary>
        /// Initialises a new instance of the <see cref="CollectingConditionsDeferredImageRunner"/> class.
        /// </summary>
        /// <param name="runner">The runner that performs one image run when collecting is permitted.</param>
        /// <param name="isCollectingPermitted">Evaluates whether collecting is currently permitted.</param>
        public CollectingConditionsDeferredImageRunner(
            IImageRunner runner,
            Func<bool> isCollectingPermitted)
        {
            ArgumentNullException.ThrowIfNull(runner);
            ArgumentNullException.ThrowIfNull(isCollectingPermitted);

            this.runner = runner;
            this.isCollectingPermitted = isCollectingPermitted;
        }

        /// <inheritdoc/>
        public Task<ImageRunReport> RunAsync(
            ImageRuntimeSettings settings,
            CancellationToken cancellationToken)
        {
            ArgumentNullException.ThrowIfNull(settings);

            if (!isCollectingPermitted())
            {
                return Task.FromResult(new ImageRunReport(
                    string.Empty,
                    false,
                    0,
                    DeferredMessage,
                    null));
            }

            return runner.RunAsync(settings, cancellationToken);
        }
    }
}
