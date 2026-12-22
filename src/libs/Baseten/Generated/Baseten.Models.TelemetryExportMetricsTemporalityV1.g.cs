
#nullable enable

namespace Baseten
{
    /// <summary>
    /// Whether counters and histograms report running totals or changes since the previous data point.<br/>
    /// Applies only to METRICS exports.
    /// </summary>
    public enum TelemetryExportMetricsTemporalityV1
    {
        /// <summary>
        ///
        /// </summary>
        Cumulative,
        /// <summary>
        ///
        /// </summary>
        Delta,
    }

    /// <summary>
    /// Enum extensions to do fast conversions without the reflection.
    /// </summary>
    public static class TelemetryExportMetricsTemporalityV1Extensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this TelemetryExportMetricsTemporalityV1 value)
        {
            return value switch
            {
                TelemetryExportMetricsTemporalityV1.Cumulative => "CUMULATIVE",
                TelemetryExportMetricsTemporalityV1.Delta => "DELTA",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static TelemetryExportMetricsTemporalityV1? ToEnum(string value)
        {
            return value switch
            {
                "CUMULATIVE" => TelemetryExportMetricsTemporalityV1.Cumulative,
                "DELTA" => TelemetryExportMetricsTemporalityV1.Delta,
                _ => null,
            };
        }
    }
}