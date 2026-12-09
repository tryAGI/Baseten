
#nullable enable

namespace Baseten
{
    /// <summary>
    /// Temporality of counters and histograms for a metrics export: cumulative totals, or deltas since the previous point (required by Datadog)<br/>
    /// Default Value: cumulative
    /// </summary>
    public enum CreateTelemetryExportConfigRequestV1MetricsTemporality
    {
        /// <summary>
        /// cumulative totals, or deltas since the previous point (required by Datadog)
        /// </summary>
        Cumulative,
        /// <summary>
        /// cumulative totals, or deltas since the previous point (required by Datadog)
        /// </summary>
        Delta,
    }

    /// <summary>
    /// Enum extensions to do fast conversions without the reflection.
    /// </summary>
    public static class CreateTelemetryExportConfigRequestV1MetricsTemporalityExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this CreateTelemetryExportConfigRequestV1MetricsTemporality value)
        {
            return value switch
            {
                CreateTelemetryExportConfigRequestV1MetricsTemporality.Cumulative => "cumulative",
                CreateTelemetryExportConfigRequestV1MetricsTemporality.Delta => "delta",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static CreateTelemetryExportConfigRequestV1MetricsTemporality? ToEnum(string value)
        {
            return value switch
            {
                "cumulative" => CreateTelemetryExportConfigRequestV1MetricsTemporality.Cumulative,
                "delta" => CreateTelemetryExportConfigRequestV1MetricsTemporality.Delta,
                _ => null,
            };
        }
    }
}