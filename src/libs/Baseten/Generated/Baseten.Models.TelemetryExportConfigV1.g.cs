
#nullable enable

namespace Baseten
{
    /// <summary>
    ///
    /// </summary>
    public sealed partial class TelemetryExportConfigV1
    {
        /// <summary>
        /// Unique identifier of the export configuration
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("id")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required string Id { get; set; }

        /// <summary>
        /// Kind of telemetry the configuration exports
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("export_type")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::Baseten.JsonConverters.TelemetryExportConfigV1ExportTypeJsonConverter))]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::Baseten.TelemetryExportConfigV1ExportType ExportType { get; set; }

        /// <summary>
        /// OTLP endpoint
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("endpoint")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required string Endpoint { get; set; }

        /// <summary>
        /// OTLP protocol (otlp_http supported)
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("protocol")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required string Protocol { get; set; }

        /// <summary>
        /// Temporality of counters and histograms for a metrics export: cumulative totals, or deltas since the previous point (required by Datadog). Null for other export types.<br/>
        /// Default Value: openapi-json-null-sentinel-value-2BF93600-0FE4-4250-987A-E5DDB203E464
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("metrics_temporality")]
        public global::Baseten.TelemetryExportConfigV1MetricsTemporality? MetricsTemporality { get; set; }

        /// <summary>
        /// Authentication header name
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("auth_header_name")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required string AuthHeaderName { get; set; }

        /// <summary>
        /// Up to 3 additional HTTP headers sent with each export request<br/>
        /// Default Value: openapi-json-null-sentinel-value-2BF93600-0FE4-4250-987A-E5DDB203E464
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("additional_headers")]
        public global::System.Collections.Generic.Dictionary<string, string>? AdditionalHeaders { get; set; }

        /// <summary>
        /// Whether exporting is enabled
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("enabled")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required bool Enabled { get; set; }

        /// <summary>
        /// Time the configuration was created in ISO 8601 format
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("created_at")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::System.DateTime CreatedAt { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="TelemetryExportConfigV1" /> class.
        /// </summary>
        /// <param name="id">
        /// Unique identifier of the export configuration
        /// </param>
        /// <param name="exportType">
        /// Kind of telemetry the configuration exports
        /// </param>
        /// <param name="endpoint">
        /// OTLP endpoint
        /// </param>
        /// <param name="protocol">
        /// OTLP protocol (otlp_http supported)
        /// </param>
        /// <param name="authHeaderName">
        /// Authentication header name
        /// </param>
        /// <param name="enabled">
        /// Whether exporting is enabled
        /// </param>
        /// <param name="createdAt">
        /// Time the configuration was created in ISO 8601 format
        /// </param>
        /// <param name="metricsTemporality">
        /// Temporality of counters and histograms for a metrics export: cumulative totals, or deltas since the previous point (required by Datadog). Null for other export types.<br/>
        /// Default Value: openapi-json-null-sentinel-value-2BF93600-0FE4-4250-987A-E5DDB203E464
        /// </param>
        /// <param name="additionalHeaders">
        /// Up to 3 additional HTTP headers sent with each export request<br/>
        /// Default Value: openapi-json-null-sentinel-value-2BF93600-0FE4-4250-987A-E5DDB203E464
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public TelemetryExportConfigV1(
            string id,
            global::Baseten.TelemetryExportConfigV1ExportType exportType,
            string endpoint,
            string protocol,
            string authHeaderName,
            bool enabled,
            global::System.DateTime createdAt,
            global::Baseten.TelemetryExportConfigV1MetricsTemporality? metricsTemporality,
            global::System.Collections.Generic.Dictionary<string, string>? additionalHeaders)
        {
            this.Id = id ?? throw new global::System.ArgumentNullException(nameof(id));
            this.ExportType = exportType;
            this.Endpoint = endpoint ?? throw new global::System.ArgumentNullException(nameof(endpoint));
            this.Protocol = protocol ?? throw new global::System.ArgumentNullException(nameof(protocol));
            this.MetricsTemporality = metricsTemporality;
            this.AuthHeaderName = authHeaderName ?? throw new global::System.ArgumentNullException(nameof(authHeaderName));
            this.AdditionalHeaders = additionalHeaders;
            this.Enabled = enabled;
            this.CreatedAt = createdAt;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="TelemetryExportConfigV1" /> class.
        /// </summary>
        public TelemetryExportConfigV1()
        {
        }

    }
}