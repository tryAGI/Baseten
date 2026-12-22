
#nullable enable

namespace Baseten
{
    /// <summary>
    /// Protocol used to send telemetry to the export endpoint.<br/>
    /// Only OTLP_HTTP is currently supported.
    /// </summary>
    public enum TelemetryExportProtocolV1
    {
        /// <summary>
        ///
        /// </summary>
        OtlpHttp,
    }

    /// <summary>
    /// Enum extensions to do fast conversions without the reflection.
    /// </summary>
    public static class TelemetryExportProtocolV1Extensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this TelemetryExportProtocolV1 value)
        {
            return value switch
            {
                TelemetryExportProtocolV1.OtlpHttp => "OTLP_HTTP",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static TelemetryExportProtocolV1? ToEnum(string value)
        {
            return value switch
            {
                "OTLP_HTTP" => TelemetryExportProtocolV1.OtlpHttp,
                _ => null,
            };
        }
    }
}