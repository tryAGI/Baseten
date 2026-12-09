
#nullable enable

namespace Baseten
{
    /// <summary>
    /// Kind of telemetry to export. An organization has at most one configuration per kind.<br/>
    /// Default Value: logs
    /// </summary>
    public enum CreateTelemetryExportConfigRequestV1ExportType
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
    public static class CreateTelemetryExportConfigRequestV1ExportTypeExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this CreateTelemetryExportConfigRequestV1ExportType value)
        {
            return value switch
            {
                CreateTelemetryExportConfigRequestV1ExportType.GenaiTraces => "genai_traces",
                CreateTelemetryExportConfigRequestV1ExportType.Logs => "logs",
                CreateTelemetryExportConfigRequestV1ExportType.Metrics => "metrics",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static CreateTelemetryExportConfigRequestV1ExportType? ToEnum(string value)
        {
            return value switch
            {
                "genai_traces" => CreateTelemetryExportConfigRequestV1ExportType.GenaiTraces,
                "logs" => CreateTelemetryExportConfigRequestV1ExportType.Logs,
                "metrics" => CreateTelemetryExportConfigRequestV1ExportType.Metrics,
                _ => null,
            };
        }
    }
}