
#nullable enable

namespace Baseten
{
    /// <summary>
    /// Changes to an existing telemetry export. Omit fields to leave them unchanged. Do not send null.
    /// </summary>
    public sealed partial class UpdateTelemetryExportConfigRequestV1
    {
        /// <summary>
        /// OTLP endpoint<br/>
        /// Default Value: openapi-json-null-sentinel-value-2BF93600-0FE4-4250-987A-E5DDB203E464
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("endpoint")]
        public string? Endpoint { get; set; }

        /// <summary>
        /// OTLP protocol<br/>
        /// Default Value: openapi-json-null-sentinel-value-2BF93600-0FE4-4250-987A-E5DDB203E464
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("protocol")]
        public global::Baseten.TelemetryExportProtocolV1? Protocol { get; set; }

        /// <summary>
        /// Temporality of counters and histograms for a metrics export: cumulative totals, or deltas since the previous point (required by Datadog)<br/>
        /// Default Value: openapi-json-null-sentinel-value-2BF93600-0FE4-4250-987A-E5DDB203E464
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("metrics_temporality")]
        public global::Baseten.TelemetryExportMetricsTemporalityV1? MetricsTemporality { get; set; }

        /// <summary>
        /// Authentication header name<br/>
        /// Default Value: openapi-json-null-sentinel-value-2BF93600-0FE4-4250-987A-E5DDB203E464
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("auth_header_name")]
        public string? AuthHeaderName { get; set; }

        /// <summary>
        /// Authentication header value<br/>
        /// Default Value: openapi-json-null-sentinel-value-2BF93600-0FE4-4250-987A-E5DDB203E464
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("auth_header_value")]
        public string? AuthHeaderValue { get; set; }

        /// <summary>
        /// Up to 3 additional HTTP headers sent with each export request. Do not include secrets. Baseten stores these values in plaintext and returns them to callers who can edit the export configuration. This replaces all additional headers. Send an empty object to clear them.<br/>
        /// Default Value: openapi-json-null-sentinel-value-2BF93600-0FE4-4250-987A-E5DDB203E464
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("additional_headers")]
        public global::System.Collections.Generic.Dictionary<string, string>? AdditionalHeaders { get; set; }

        /// <summary>
        /// Whether exporting is enabled<br/>
        /// Default Value: openapi-json-null-sentinel-value-2BF93600-0FE4-4250-987A-E5DDB203E464
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("enabled")]
        public bool? Enabled { get; set; }

        /// <summary>
        /// Percentage of requests traced, from 1 to 100. Applies only to TRACES exports.<br/>
        /// Default Value: openapi-json-null-sentinel-value-2BF93600-0FE4-4250-987A-E5DDB203E464
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("sample_percentage")]
        public int? SamplePercentage { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="UpdateTelemetryExportConfigRequestV1" /> class.
        /// </summary>
        /// <param name="endpoint">
        /// OTLP endpoint<br/>
        /// Default Value: openapi-json-null-sentinel-value-2BF93600-0FE4-4250-987A-E5DDB203E464
        /// </param>
        /// <param name="protocol">
        /// OTLP protocol<br/>
        /// Default Value: openapi-json-null-sentinel-value-2BF93600-0FE4-4250-987A-E5DDB203E464
        /// </param>
        /// <param name="metricsTemporality">
        /// Temporality of counters and histograms for a metrics export: cumulative totals, or deltas since the previous point (required by Datadog)<br/>
        /// Default Value: openapi-json-null-sentinel-value-2BF93600-0FE4-4250-987A-E5DDB203E464
        /// </param>
        /// <param name="authHeaderName">
        /// Authentication header name<br/>
        /// Default Value: openapi-json-null-sentinel-value-2BF93600-0FE4-4250-987A-E5DDB203E464
        /// </param>
        /// <param name="authHeaderValue">
        /// Authentication header value<br/>
        /// Default Value: openapi-json-null-sentinel-value-2BF93600-0FE4-4250-987A-E5DDB203E464
        /// </param>
        /// <param name="additionalHeaders">
        /// Up to 3 additional HTTP headers sent with each export request. Do not include secrets. Baseten stores these values in plaintext and returns them to callers who can edit the export configuration. This replaces all additional headers. Send an empty object to clear them.<br/>
        /// Default Value: openapi-json-null-sentinel-value-2BF93600-0FE4-4250-987A-E5DDB203E464
        /// </param>
        /// <param name="enabled">
        /// Whether exporting is enabled<br/>
        /// Default Value: openapi-json-null-sentinel-value-2BF93600-0FE4-4250-987A-E5DDB203E464
        /// </param>
        /// <param name="samplePercentage">
        /// Percentage of requests traced, from 1 to 100. Applies only to TRACES exports.<br/>
        /// Default Value: openapi-json-null-sentinel-value-2BF93600-0FE4-4250-987A-E5DDB203E464
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public UpdateTelemetryExportConfigRequestV1(
            string? endpoint,
            global::Baseten.TelemetryExportProtocolV1? protocol,
            global::Baseten.TelemetryExportMetricsTemporalityV1? metricsTemporality,
            string? authHeaderName,
            string? authHeaderValue,
            global::System.Collections.Generic.Dictionary<string, string>? additionalHeaders,
            bool? enabled,
            int? samplePercentage)
        {
            this.Endpoint = endpoint;
            this.Protocol = protocol;
            this.MetricsTemporality = metricsTemporality;
            this.AuthHeaderName = authHeaderName;
            this.AuthHeaderValue = authHeaderValue;
            this.AdditionalHeaders = additionalHeaders;
            this.Enabled = enabled;
            this.SamplePercentage = samplePercentage;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="UpdateTelemetryExportConfigRequestV1" /> class.
        /// </summary>
        public UpdateTelemetryExportConfigRequestV1()
        {
        }

    }
}