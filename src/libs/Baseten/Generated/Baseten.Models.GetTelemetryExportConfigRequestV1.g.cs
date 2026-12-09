
#nullable enable

namespace Baseten
{
    /// <summary>
    ///
    /// </summary>
    public sealed partial class GetTelemetryExportConfigRequestV1
    {
        /// <summary>
        /// Kind of telemetry export configuration to get<br/>
        /// Default Value: logs
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("export_type")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::Baseten.JsonConverters.GetTelemetryExportConfigRequestV1ExportTypeJsonConverter))]
        public global::Baseten.GetTelemetryExportConfigRequestV1ExportType? ExportType { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="GetTelemetryExportConfigRequestV1" /> class.
        /// </summary>
        /// <param name="exportType">
        /// Kind of telemetry export configuration to get<br/>
        /// Default Value: logs
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public GetTelemetryExportConfigRequestV1(
            global::Baseten.GetTelemetryExportConfigRequestV1ExportType? exportType)
        {
            this.ExportType = exportType;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="GetTelemetryExportConfigRequestV1" /> class.
        /// </summary>
        public GetTelemetryExportConfigRequestV1()
        {
        }

    }
}