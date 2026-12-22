
#nullable enable

namespace Baseten
{
    /// <summary>
    /// An organization’s telemetry export destination.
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
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::Baseten.JsonConverters.TelemetryExportTypeV1JsonConverter))]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::Baseten.TelemetryExportTypeV1 ExportType { get; set; }

        /// <summary>
        /// OTLP endpoint
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("endpoint")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required string Endpoint { get; set; }

        /// <summary>
        /// OTLP protocol
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("protocol")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::Baseten.JsonConverters.TelemetryExportProtocolV1JsonConverter))]
        public global::Baseten.TelemetryExportProtocolV1 Protocol { get; set; }

        /// <summary>
        /// Temporality of counters and histograms for a metrics export: cumulative totals, or deltas since the previous point (required by Datadog). Null for other export types.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("metrics_temporality")]
        public global::Baseten.TelemetryExportMetricsTemporalityV1? MetricsTemporality { get; set; }

        /// <summary>
        /// Authentication header name
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("auth_header_name")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required string AuthHeaderName { get; set; }

        /// <summary>
        /// Up to 3 additional HTTP headers sent with each export request. Do not include secrets. Baseten stores these values in plaintext and returns them to callers who can edit the export configuration. Without edit permission, you receive null. With edit permission, you receive an empty object if no headers are configured.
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
        /// Percentage of requests traced for TRACES exports, from 1 to 100. Null for other export types.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("sample_percentage")]
        public int? SamplePercentage { get; set; }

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
        /// <param name="authHeaderName">
        /// Authentication header name
        /// </param>
        /// <param name="enabled">
        /// Whether exporting is enabled
        /// </param>
        /// <param name="createdAt">
        /// Time the configuration was created in ISO 8601 format
        /// </param>
        /// <param name="protocol">
        /// OTLP protocol
        /// </param>
        /// <param name="metricsTemporality">
        /// Temporality of counters and histograms for a metrics export: cumulative totals, or deltas since the previous point (required by Datadog). Null for other export types.
        /// </param>
        /// <param name="additionalHeaders">
        /// Up to 3 additional HTTP headers sent with each export request. Do not include secrets. Baseten stores these values in plaintext and returns them to callers who can edit the export configuration. Without edit permission, you receive null. With edit permission, you receive an empty object if no headers are configured.
        /// </param>
        /// <param name="samplePercentage">
        /// Percentage of requests traced for TRACES exports, from 1 to 100. Null for other export types.
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public TelemetryExportConfigV1(
            string id,
            global::Baseten.TelemetryExportTypeV1 exportType,
            string endpoint,
            string authHeaderName,
            bool enabled,
            global::System.DateTime createdAt,
            global::Baseten.TelemetryExportProtocolV1 protocol,
            global::Baseten.TelemetryExportMetricsTemporalityV1? metricsTemporality,
            global::System.Collections.Generic.Dictionary<string, string>? additionalHeaders,
            int? samplePercentage)
        {
            this.Id = id ?? throw new global::System.ArgumentNullException(nameof(id));
            this.ExportType = exportType;
            this.Endpoint = endpoint ?? throw new global::System.ArgumentNullException(nameof(endpoint));
            this.Protocol = protocol;
            this.MetricsTemporality = metricsTemporality;
            this.AuthHeaderName = authHeaderName ?? throw new global::System.ArgumentNullException(nameof(authHeaderName));
            this.AdditionalHeaders = additionalHeaders;
            this.Enabled = enabled;
            this.SamplePercentage = samplePercentage;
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