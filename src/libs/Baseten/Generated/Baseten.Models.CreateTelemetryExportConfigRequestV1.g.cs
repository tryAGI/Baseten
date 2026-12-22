
#nullable enable

namespace Baseten
{
    /// <summary>
    /// Settings for a new telemetry export.
    /// </summary>
    public sealed partial class CreateTelemetryExportConfigRequestV1
    {
        /// <summary>
        /// Kind of telemetry to export. An organization has at most one configuration per kind.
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
        /// OTLP protocol<br/>
        /// Default Value: OTLP_HTTP
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("protocol")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::Baseten.JsonConverters.TelemetryExportProtocolV1JsonConverter))]
        public global::Baseten.TelemetryExportProtocolV1? Protocol { get; set; }

        /// <summary>
        /// Applies only to METRICS exports. Defaults to CUMULATIVE if omitted or null. Datadog requires DELTA.<br/>
        /// Default Value: openapi-json-null-sentinel-value-2BF93600-0FE4-4250-987A-E5DDB203E464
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
        /// Authentication header value<br/>
        /// Included only in requests
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("auth_header_value")]
        public string? AuthHeaderValue { get; set; }

        /// <summary>
        /// Up to 3 additional HTTP headers sent with each export request. Do not include secrets. Baseten stores these values in plaintext and returns them to callers who can edit the export configuration.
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
        /// For a metrics export: also enroll the organization's existing deployments. A one-time action that is not stored. New deployments are enrolled automatically.<br/>
        /// Default Value: false
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("enroll_existing_deployments")]
        public bool? EnrollExistingDeployments { get; set; }

        /// <summary>
        /// Percentage of requests traced, from 1 to 100. Applies only to TRACES exports. Defaults to 100.<br/>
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
        /// Initializes a new instance of the <see cref="CreateTelemetryExportConfigRequestV1" /> class.
        /// </summary>
        /// <param name="exportType">
        /// Kind of telemetry to export. An organization has at most one configuration per kind.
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
        /// <param name="protocol">
        /// OTLP protocol<br/>
        /// Default Value: OTLP_HTTP
        /// </param>
        /// <param name="metricsTemporality">
        /// Applies only to METRICS exports. Defaults to CUMULATIVE if omitted or null. Datadog requires DELTA.<br/>
        /// Default Value: openapi-json-null-sentinel-value-2BF93600-0FE4-4250-987A-E5DDB203E464
        /// </param>
        /// <param name="authHeaderValue">
        /// Authentication header value<br/>
        /// Included only in requests
        /// </param>
        /// <param name="additionalHeaders">
        /// Up to 3 additional HTTP headers sent with each export request. Do not include secrets. Baseten stores these values in plaintext and returns them to callers who can edit the export configuration.
        /// </param>
        /// <param name="enrollExistingDeployments">
        /// For a metrics export: also enroll the organization's existing deployments. A one-time action that is not stored. New deployments are enrolled automatically.<br/>
        /// Default Value: false
        /// </param>
        /// <param name="samplePercentage">
        /// Percentage of requests traced, from 1 to 100. Applies only to TRACES exports. Defaults to 100.<br/>
        /// Default Value: openapi-json-null-sentinel-value-2BF93600-0FE4-4250-987A-E5DDB203E464
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public CreateTelemetryExportConfigRequestV1(
            global::Baseten.TelemetryExportTypeV1 exportType,
            string endpoint,
            string authHeaderName,
            bool enabled,
            global::Baseten.TelemetryExportProtocolV1? protocol,
            global::Baseten.TelemetryExportMetricsTemporalityV1? metricsTemporality,
            string? authHeaderValue,
            global::System.Collections.Generic.Dictionary<string, string>? additionalHeaders,
            bool? enrollExistingDeployments,
            int? samplePercentage)
        {
            this.ExportType = exportType;
            this.Endpoint = endpoint ?? throw new global::System.ArgumentNullException(nameof(endpoint));
            this.Protocol = protocol;
            this.MetricsTemporality = metricsTemporality;
            this.AuthHeaderName = authHeaderName ?? throw new global::System.ArgumentNullException(nameof(authHeaderName));
            this.AuthHeaderValue = authHeaderValue;
            this.AdditionalHeaders = additionalHeaders;
            this.Enabled = enabled;
            this.EnrollExistingDeployments = enrollExistingDeployments;
            this.SamplePercentage = samplePercentage;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="CreateTelemetryExportConfigRequestV1" /> class.
        /// </summary>
        public CreateTelemetryExportConfigRequestV1()
        {
        }

    }
}