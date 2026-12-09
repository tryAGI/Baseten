
#nullable enable

namespace Baseten
{
    /// <summary>
    ///
    /// </summary>
    public enum TelemetryExportConfigV1MetricsTemporality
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
    public static class TelemetryExportConfigV1MetricsTemporalityExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this TelemetryExportConfigV1MetricsTemporality value)
        {
            return value switch
            {
                TelemetryExportConfigV1MetricsTemporality.Cumulative => "cumulative",
                TelemetryExportConfigV1MetricsTemporality.Delta => "delta",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static TelemetryExportConfigV1MetricsTemporality? ToEnum(string value)
        {
            return value switch
            {
                "cumulative" => TelemetryExportConfigV1MetricsTemporality.Cumulative,
                "delta" => TelemetryExportConfigV1MetricsTemporality.Delta,
                _ => null,
            };
        }
    }
}