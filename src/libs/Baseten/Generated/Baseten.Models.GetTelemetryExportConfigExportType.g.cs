
#nullable enable

namespace Baseten
{
    /// <summary>
    /// Default Value: logs
    /// </summary>
    public enum GetTelemetryExportConfigExportType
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
    public static class GetTelemetryExportConfigExportTypeExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this GetTelemetryExportConfigExportType value)
        {
            return value switch
            {
                GetTelemetryExportConfigExportType.GenaiTraces => "genai_traces",
                GetTelemetryExportConfigExportType.Logs => "logs",
                GetTelemetryExportConfigExportType.Metrics => "metrics",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static GetTelemetryExportConfigExportType? ToEnum(string value)
        {
            return value switch
            {
                "genai_traces" => GetTelemetryExportConfigExportType.GenaiTraces,
                "logs" => GetTelemetryExportConfigExportType.Logs,
                "metrics" => GetTelemetryExportConfigExportType.Metrics,
                _ => null,
            };
        }
    }
}