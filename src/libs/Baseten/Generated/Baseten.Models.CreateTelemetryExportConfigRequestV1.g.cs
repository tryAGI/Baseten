
#nullable enable

namespace Baseten
{
    /// <summary>
    ///
    /// </summary>
    public sealed partial class CreateTelemetryExportConfigRequestV1
    {
        /// <summary>
        /// Kind of telemetry to export. An organization has at most one configuration per kind.<br/>
        /// Default Value: logs
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("export_type")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::Baseten.JsonConverters.CreateTelemetryExportConfigRequestV1ExportTypeJsonConverter))]
        public global::Baseten.CreateTelemetryExportConfigRequestV1ExportType? ExportType { get; set; }

        /// <summary>
        /// OTLP endpoint
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("endpoint")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required string Endpoint { get; set; }

        /// <summary>
        /// OTLP protocol (otlp_http supported)<br/>
        /// Default Value: otlp_http
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("protocol")]
        public string? Protocol { get; set; }

        /// <summary>
        /// Temporality of counters and histograms for a metrics export: cumulative totals, or deltas since the previous point (required by Datadog)<br/>
        /// Default Value: cumulative
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("metrics_temporality")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::Baseten.JsonConverters.CreateTelemetryExportConfigRequestV1MetricsTemporalityJsonConverter))]
        public global::Baseten.CreateTelemetryExportConfigRequestV1MetricsTemporality? MetricsTemporality { get; set; }

        /// <summary>
        /// Authentication header name
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("auth_header_name")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required string AuthHeaderName { get; set; }

        /// <summary>
        /// Authentication header value
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("auth_header_value")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required string AuthHeaderValue { get; set; }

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
        /// For a metrics export: also enroll the organization's existing deployments. A one-time action that is not stored. New deployments are enrolled automatically.<br/>
        /// Default Value: false
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("enroll_existing_deployments")]
        public bool? EnrollExistingDeployments { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="CreateTelemetryExportConfigRequestV1" /> class.
        /// </summary>
        /// <param name="endpoint">
        /// OTLP endpoint
        /// </param>
        /// <param name="authHeaderName">
        /// Authentication header name
        /// </param>
        /// <param name="authHeaderValue">
        /// Authentication header value
        /// </param>
        /// <param name="enabled">
        /// Whether exporting is enabled
        /// </param>
        /// <param name="exportType">
        /// Kind of telemetry to export. An organization has at most one configuration per kind.<br/>
        /// Default Value: logs
        /// </param>
        /// <param name="protocol">
        /// OTLP protocol (otlp_http supported)<br/>
        /// Default Value: otlp_http
        /// </param>
        /// <param name="metricsTemporality">
        /// Temporality of counters and histograms for a metrics export: cumulative totals, or deltas since the previous point (required by Datadog)<br/>
        /// Default Value: cumulative
        /// </param>
        /// <param name="additionalHeaders">
        /// Up to 3 additional HTTP headers sent with each export request<br/>
        /// Default Value: openapi-json-null-sentinel-value-2BF93600-0FE4-4250-987A-E5DDB203E464
        /// </param>
        /// <param name="enrollExistingDeployments">
        /// For a metrics export: also enroll the organization's existing deployments. A one-time action that is not stored. New deployments are enrolled automatically.<br/>
        /// Default Value: false
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public CreateTelemetryExportConfigRequestV1(
            string endpoint,
            string authHeaderName,
            string authHeaderValue,
            bool enabled,
            global::Baseten.CreateTelemetryExportConfigRequestV1ExportType? exportType,
            string? protocol,
            global::Baseten.CreateTelemetryExportConfigRequestV1MetricsTemporality? metricsTemporality,
            global::System.Collections.Generic.Dictionary<string, string>? additionalHeaders,
            bool? enrollExistingDeployments)
        {
            this.ExportType = exportType;
            this.Endpoint = endpoint ?? throw new global::System.ArgumentNullException(nameof(endpoint));
            this.Protocol = protocol;
            this.MetricsTemporality = metricsTemporality;
            this.AuthHeaderName = authHeaderName ?? throw new global::System.ArgumentNullException(nameof(authHeaderName));
            this.AuthHeaderValue = authHeaderValue ?? throw new global::System.ArgumentNullException(nameof(authHeaderValue));
            this.AdditionalHeaders = additionalHeaders;
            this.Enabled = enabled;
            this.EnrollExistingDeployments = enrollExistingDeployments;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="CreateTelemetryExportConfigRequestV1" /> class.
        /// </summary>
        public CreateTelemetryExportConfigRequestV1()
        {
        }

    }
}