
#nullable enable

namespace Baseten
{
    /// <summary>
    ///
    /// </summary>
    public enum AuditLogEventTelemetryExportCreatedV1ExportType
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
    public static class AuditLogEventTelemetryExportCreatedV1ExportTypeExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this AuditLogEventTelemetryExportCreatedV1ExportType value)
        {
            return value switch
            {
                AuditLogEventTelemetryExportCreatedV1ExportType.GenaiTraces => "genai_traces",
                AuditLogEventTelemetryExportCreatedV1ExportType.Logs => "logs",
                AuditLogEventTelemetryExportCreatedV1ExportType.Metrics => "metrics",
                AuditLogEventTelemetryExportCreatedV1ExportType.Traces => "traces",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static AuditLogEventTelemetryExportCreatedV1ExportType? ToEnum(string value)
        {
            return value switch
            {
                "genai_traces" => AuditLogEventTelemetryExportCreatedV1ExportType.GenaiTraces,
                "logs" => AuditLogEventTelemetryExportCreatedV1ExportType.Logs,
                "metrics" => AuditLogEventTelemetryExportCreatedV1ExportType.Metrics,
                "traces" => AuditLogEventTelemetryExportCreatedV1ExportType.Traces,
                _ => null,
            };
        }
    }
}