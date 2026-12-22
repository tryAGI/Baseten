
#nullable enable

namespace Baseten
{
    /// <summary>
    ///
    /// </summary>
    public enum AuditLogEventTelemetryExportDeletedV1ExportType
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
    public static class AuditLogEventTelemetryExportDeletedV1ExportTypeExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this AuditLogEventTelemetryExportDeletedV1ExportType value)
        {
            return value switch
            {
                AuditLogEventTelemetryExportDeletedV1ExportType.GenaiTraces => "genai_traces",
                AuditLogEventTelemetryExportDeletedV1ExportType.Logs => "logs",
                AuditLogEventTelemetryExportDeletedV1ExportType.Metrics => "metrics",
                AuditLogEventTelemetryExportDeletedV1ExportType.Traces => "traces",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static AuditLogEventTelemetryExportDeletedV1ExportType? ToEnum(string value)
        {
            return value switch
            {
                "genai_traces" => AuditLogEventTelemetryExportDeletedV1ExportType.GenaiTraces,
                "logs" => AuditLogEventTelemetryExportDeletedV1ExportType.Logs,
                "metrics" => AuditLogEventTelemetryExportDeletedV1ExportType.Metrics,
                "traces" => AuditLogEventTelemetryExportDeletedV1ExportType.Traces,
                _ => null,
            };
        }
    }
}