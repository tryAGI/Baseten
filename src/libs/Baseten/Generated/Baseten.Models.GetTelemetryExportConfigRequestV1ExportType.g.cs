
#nullable enable

namespace Baseten
{
    /// <summary>
    /// Kind of telemetry export configuration to get<br/>
    /// Default Value: logs
    /// </summary>
    public enum GetTelemetryExportConfigRequestV1ExportType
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
    public static class GetTelemetryExportConfigRequestV1ExportTypeExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this GetTelemetryExportConfigRequestV1ExportType value)
        {
            return value switch
            {
                GetTelemetryExportConfigRequestV1ExportType.GenaiTraces => "genai_traces",
                GetTelemetryExportConfigRequestV1ExportType.Logs => "logs",
                GetTelemetryExportConfigRequestV1ExportType.Metrics => "metrics",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static GetTelemetryExportConfigRequestV1ExportType? ToEnum(string value)
        {
            return value switch
            {
                "genai_traces" => GetTelemetryExportConfigRequestV1ExportType.GenaiTraces,
                "logs" => GetTelemetryExportConfigRequestV1ExportType.Logs,
                "metrics" => GetTelemetryExportConfigRequestV1ExportType.Metrics,
                _ => null,
            };
        }
    }
}