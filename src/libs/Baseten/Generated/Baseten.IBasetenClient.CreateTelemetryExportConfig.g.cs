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
        /// --url https://api.baseten.co/v1/telemetry_export_config \<br/>
        /// --header "Authorization: Bearer $BASETEN_API_KEY" \<br/>
        /// --data '{<br/>
        ///   "endpoint": "https://otel.example.com:4318",<br/>
        ///   "auth_header_name": "DD-API-KEY",<br/>
        ///   "auth_header_value": "my-api-key-123",<br/>
        ///   "additional_headers": null,<br/>
        ///   "enabled": null<br/>
        /// }'
        /// </remarks>
        global::System.Threading.Tasks.Task<global::Baseten.TelemetryExportConfigV1> CreateTelemetryExportConfigAsync(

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
        /// --url https://api.baseten.co/v1/telemetry_export_config \<br/>
        /// --header "Authorization: Bearer $BASETEN_API_KEY" \<br/>
        /// --data '{<br/>
        ///   "endpoint": "https://otel.example.com:4318",<br/>
        ///   "auth_header_name": "DD-API-KEY",<br/>
        ///   "auth_header_value": "my-api-key-123",<br/>
        ///   "additional_headers": null,<br/>
        ///   "enabled": null<br/>
        /// }'
        /// </remarks>
        global::System.Threading.Tasks.Task<global::Baseten.AutoSDKHttpResponse<global::Baseten.TelemetryExportConfigV1>> CreateTelemetryExportConfigAsResponseAsync(

            global::Baseten.CreateTelemetryExportConfigRequestV1 request,
            global::Baseten.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Creates a telemetry export configuration
        /// </summary>
        /// <param name="exportType">
        /// Kind of telemetry to export. An organization has at most one configuration per kind.<br/>
        /// Default Value: logs
        /// </param>
        /// <param name="endpoint">
        /// OTLP endpoint
        /// </param>
        /// <param name="protocol">
        /// OTLP protocol (otlp_http supported)<br/>
        /// Default Value: otlp_http
        /// </param>
        /// <param name="metricsTemporality">
        /// Temporality of counters and histograms for a metrics export: cumulative totals, or deltas since the previous point (required by Datadog)<br/>
        /// Default Value: cumulative
        /// </param>
        /// <param name="authHeaderName">
        /// Authentication header name
        /// </param>
        /// <param name="authHeaderValue">
        /// Authentication header value
        /// </param>
        /// <param name="additionalHeaders">
        /// Up to 3 additional HTTP headers sent with each export request<br/>
        /// Default Value: openapi-json-null-sentinel-value-2BF93600-0FE4-4250-987A-E5DDB203E464
        /// </param>
        /// <param name="enabled">
        /// Whether exporting is enabled
        /// </param>
        /// <param name="enrollExistingDeployments">
        /// For a metrics export: also enroll the organization's existing deployments. A one-time action that is not stored. New deployments are enrolled automatically.<br/>
        /// Default Value: false
        /// </param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::System.InvalidOperationException"></exception>
        global::System.Threading.Tasks.Task<global::Baseten.TelemetryExportConfigV1> CreateTelemetryExportConfigAsync(
            string endpoint,
            string authHeaderName,
            string authHeaderValue,
            bool enabled,
            global::Baseten.CreateTelemetryExportConfigRequestV1ExportType? exportType = default,
            string? protocol = default,
            global::Baseten.CreateTelemetryExportConfigRequestV1MetricsTemporality? metricsTemporality = default,
            global::System.Collections.Generic.Dictionary<string, string>? additionalHeaders = default,
            bool? enrollExistingDeployments = default,
            global::Baseten.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
    }
}