
#nullable enable

namespace Baseten
{
    /// <summary>
    ///
    /// </summary>
    public enum PatchTelemetryExportConfigRequestV1MetricsTemporality
    {
        /// <summary>
        ///
        /// </summary>
        Cumulative,
        /// <summary>
        ///
        /// </summary>
        Delta,
    }

    /// <summary>
    /// Enum extensions to do fast conversions without the reflection.
    /// </summary>
    public static class PatchTelemetryExportConfigRequestV1MetricsTemporalityExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this PatchTelemetryExportConfigRequestV1MetricsTemporality value)
        {
            return value switch
            {
                PatchTelemetryExportConfigRequestV1MetricsTemporality.Cumulative => "cumulative",
                PatchTelemetryExportConfigRequestV1MetricsTemporality.Delta => "delta",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static PatchTelemetryExportConfigRequestV1MetricsTemporality? ToEnum(string value)
        {
            return value switch
            {
                "cumulative" => PatchTelemetryExportConfigRequestV1MetricsTemporality.Cumulative,
                "delta" => PatchTelemetryExportConfigRequestV1MetricsTemporality.Delta,
                _ => null,
            };
        }
    }
}