
#nullable enable

namespace Baseten
{
    /// <summary>
    ///
    /// </summary>
    public enum AuditLogEventTelemetryExportUpdatedV1ExportType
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
    public static class AuditLogEventTelemetryExportUpdatedV1ExportTypeExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this AuditLogEventTelemetryExportUpdatedV1ExportType value)
        {
            return value switch
            {
                AuditLogEventTelemetryExportUpdatedV1ExportType.GenaiTraces => "genai_traces",
                AuditLogEventTelemetryExportUpdatedV1ExportType.Logs => "logs",
                AuditLogEventTelemetryExportUpdatedV1ExportType.Metrics => "metrics",
                AuditLogEventTelemetryExportUpdatedV1ExportType.Traces => "traces",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static AuditLogEventTelemetryExportUpdatedV1ExportType? ToEnum(string value)
        {
            return value switch
            {
                "genai_traces" => AuditLogEventTelemetryExportUpdatedV1ExportType.GenaiTraces,
                "logs" => AuditLogEventTelemetryExportUpdatedV1ExportType.Logs,
                "metrics" => AuditLogEventTelemetryExportUpdatedV1ExportType.Metrics,
                "traces" => AuditLogEventTelemetryExportUpdatedV1ExportType.Traces,
                _ => null,
            };
        }
    }
}