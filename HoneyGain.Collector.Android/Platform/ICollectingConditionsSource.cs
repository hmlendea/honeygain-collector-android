namespace HoneyGain.Collector.Android.Platform
{
    /// <summary>
    /// Supplies the current device conditions for evaluating the collecting settings.
    /// </summary>
    public interface ICollectingConditionsSource
    {
        /// <summary>
        /// Gets the current collecting conditions.
        /// </summary>
        CollectingConditions Conditions { get; }
    }
}
