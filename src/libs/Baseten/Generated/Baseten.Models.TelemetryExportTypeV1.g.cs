
#nullable enable

namespace Baseten
{
    /// <summary>
    /// Kind of telemetry to export (Logs, Metrics, Traces, or GenAI Traces).
    /// </summary>
    public enum TelemetryExportTypeV1
    {
        /// <summary>
        ///
        /// </summary>
        GenaiTraces,
        /// <summary>
        ///
        /// </summary>
        Logs,
        /// <summary>
        ///
        /// </summary>
        Metrics,
        /// <summary>
        ///
        /// </summary>
        Traces,
    }

    /// <summary>
    /// Enum extensions to do fast conversions without the reflection.
    /// </summary>
    public static class TelemetryExportTypeV1Extensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this TelemetryExportTypeV1 value)
        {
            return value switch
            {
                TelemetryExportTypeV1.GenaiTraces => "GENAI_TRACES",
                TelemetryExportTypeV1.Logs => "LOGS",
                TelemetryExportTypeV1.Metrics => "METRICS",
                TelemetryExportTypeV1.Traces => "TRACES",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static TelemetryExportTypeV1? ToEnum(string value)
        {
            return value switch
            {
                "GENAI_TRACES" => TelemetryExportTypeV1.GenaiTraces,
                "LOGS" => TelemetryExportTypeV1.Logs,
                "METRICS" => TelemetryExportTypeV1.Metrics,
                "TRACES" => TelemetryExportTypeV1.Traces,
                _ => null,
            };
        }
    }
}