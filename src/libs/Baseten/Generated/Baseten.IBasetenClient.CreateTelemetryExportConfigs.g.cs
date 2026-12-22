#nullable enable

namespace Baseten
{
    public partial interface IBasetenClient
    {
        /// <summary>
        /// Creates a telemetry export configuration
        /// </summary>
        /// <param name="request"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::Baseten.ApiException"></exception>
        /// <remarks>
        /// curl --request POST \<br/>
        /// --url https://api.baseten.co/v1/telemetry_export_configs \<br/>
        /// --header "Authorization: Bearer $BASETEN_API_KEY" \<br/>
        /// --data '{<br/>
        ///   "export_type": "LOGS",<br/>
        ///   "endpoint": "https://otel.example.com:4318",<br/>
        ///   "protocol": "OTLP_HTTP",<br/>
        ///   "metrics_temporality": null,<br/>
        ///   "auth_header_name": "DD-API-KEY",<br/>
        ///   "auth_header_value": "my-api-key-123",<br/>
        ///   "additional_headers": {},<br/>
        ///   "enabled": true,<br/>
        ///   "sample_percentage": null<br/>
        /// }'
        /// </remarks>
        global::System.Threading.Tasks.Task<global::Baseten.TelemetryExportConfigV1> CreateTelemetryExportConfigsAsync(

            global::Baseten.CreateTelemetryExportConfigRequestV1 request,
            global::Baseten.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Creates a telemetry export configuration
        /// </summary>
        /// <param name="request"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::Baseten.ApiException"></exception>
        /// <remarks>
        /// curl --request POST \<br/>
        /// --url https://api.baseten.co/v1/telemetry_export_configs \<br/>
        /// --header "Authorization: Bearer $BASETEN_API_KEY" \<br/>
        /// --data '{<br/>
        ///   "export_type": "LOGS",<br/>
        ///   "endpoint": "https://otel.example.com:4318",<br/>
        ///   "protocol": "OTLP_HTTP",<br/>
        ///   "metrics_temporality": null,<br/>
        ///   "auth_header_name": "DD-API-KEY",<br/>
        ///   "auth_header_value": "my-api-key-123",<br/>
        ///   "additional_headers": {},<br/>
        ///   "enabled": true,<br/>
        ///   "sample_percentage": null<br/>
        /// }'
        /// </remarks>
        global::System.Threading.Tasks.Task<global::Baseten.AutoSDKHttpResponse<global::Baseten.TelemetryExportConfigV1>> CreateTelemetryExportConfigsAsResponseAsync(

            global::Baseten.CreateTelemetryExportConfigRequestV1 request,
            global::Baseten.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Creates a telemetry export configuration
        /// </summary>
        /// <param name="exportType">
        /// Kind of telemetry to export. An organization has at most one configuration per kind.
        /// </param>
        /// <param name="endpoint">
        /// OTLP endpoint
        /// </param>
        /// <param name="protocol">
        /// OTLP protocol<br/>
        /// Default Value: OTLP_HTTP
        /// </param>
        /// <param name="metricsTemporality">
        /// Applies only to METRICS exports. Defaults to CUMULATIVE if omitted or null. Datadog requires DELTA.<br/>
        /// Default Value: openapi-json-null-sentinel-value-2BF93600-0FE4-4250-987A-E5DDB203E464
        /// </param>
        /// <param name="authHeaderName">
        /// Authentication header name
        /// </param>
        /// <param name="authHeaderValue">
        /// Authentication header value<br/>
        /// Included only in requests
        /// </param>
        /// <param name="additionalHeaders">
        /// Up to 3 additional HTTP headers sent with each export request. Do not include secrets. Baseten stores these values in plaintext and returns them to callers who can edit the export configuration.
        /// </param>
        /// <param name="enabled">
        /// Whether exporting is enabled
        /// </param>
        /// <param name="enrollExistingDeployments">
        /// For a metrics export: also enroll the organization's existing deployments. A one-time action that is not stored. New deployments are enrolled automatically.<br/>
        /// Default Value: false
        /// </param>
        /// <param name="samplePercentage">
        /// Percentage of requests traced, from 1 to 100. Applies only to TRACES exports. Defaults to 100.<br/>
        /// Default Value: openapi-json-null-sentinel-value-2BF93600-0FE4-4250-987A-E5DDB203E464
        /// </param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::System.InvalidOperationException"></exception>
        global::System.Threading.Tasks.Task<global::Baseten.TelemetryExportConfigV1> CreateTelemetryExportConfigsAsync(
            global::Baseten.TelemetryExportTypeV1 exportType,
            string endpoint,
            string authHeaderName,
            bool enabled,
            global::Baseten.TelemetryExportProtocolV1? protocol = default,
            global::Baseten.TelemetryExportMetricsTemporalityV1? metricsTemporality = default,
            string? authHeaderValue = default,
            global::System.Collections.Generic.Dictionary<string, string>? additionalHeaders = default,
            bool? enrollExistingDeployments = default,
            int? samplePercentage = default,
            global::Baseten.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
    }
}