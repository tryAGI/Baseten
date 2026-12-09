
#nullable enable

namespace Baseten
{
    /// <summary>
    /// Kind of telemetry the configuration exports
    /// </summary>
    public enum TelemetryExportConfigV1ExportType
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
    }

    /// <summary>
    /// Enum extensions to do fast conversions without the reflection.
    /// </summary>
    public static class TelemetryExportConfigV1ExportTypeExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this TelemetryExportConfigV1ExportType value)
        {
            return value switch
            {
                TelemetryExportConfigV1ExportType.GenaiTraces => "genai_traces",
                TelemetryExportConfigV1ExportType.Logs => "logs",
                TelemetryExportConfigV1ExportType.Metrics => "metrics",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static TelemetryExportConfigV1ExportType? ToEnum(string value)
        {
            return value switch
            {
                "genai_traces" => TelemetryExportConfigV1ExportType.GenaiTraces,
                "logs" => TelemetryExportConfigV1ExportType.Logs,
                "metrics" => TelemetryExportConfigV1ExportType.Metrics,
                _ => null,
            };
        }
    }
}