#nullable enable

namespace Baseten
{
    public partial interface IBasetenClient
    {
        /// <summary>
        /// Partially updates a telemetry export configuration
        /// </summary>
        /// <param name="id"></param>
        /// <param name="request"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::Baseten.ApiException"></exception>
        /// <remarks>
        /// curl --request PATCH \<br/>
        /// --url https://api.baseten.co/v1/telemetry_export_config/{id} \<br/>
        /// --header "Authorization: Bearer $BASETEN_API_KEY" \<br/>
        /// --data '{<br/>
        ///   "endpoint": "https://otel.example.com:4318",<br/>
        ///   "protocol": null,<br/>
        ///   "metrics_temporality": null,<br/>
        ///   "auth_header_name": "DD-API-KEY",<br/>
        ///   "auth_header_value": "my-api-key-123",<br/>
        ///   "additional_headers": null,<br/>
        ///   "enabled": null<br/>
        /// }'
        /// </remarks>
        global::System.Threading.Tasks.Task<global::Baseten.TelemetryExportConfigV1> EditTelemetryExportConfigByIdAsync(
            string id,

            global::Baseten.PatchTelemetryExportConfigRequestV1 request,
            global::Baseten.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Partially updates a telemetry export configuration
        /// </summary>
        /// <param name="id"></param>
        /// <param name="request"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::Baseten.ApiException"></exception>
        /// <remarks>
        /// curl --request PATCH \<br/>
        /// --url https://api.baseten.co/v1/telemetry_export_config/{id} \<br/>
        /// --header "Authorization: Bearer $BASETEN_API_KEY" \<br/>
        /// --data '{<br/>
        ///   "endpoint": "https://otel.example.com:4318",<br/>
        ///   "protocol": null,<br/>
        ///   "metrics_temporality": null,<br/>
        ///   "auth_header_name": "DD-API-KEY",<br/>
        ///   "auth_header_value": "my-api-key-123",<br/>
        ///   "additional_headers": null,<br/>
        ///   "enabled": null<br/>
        /// }'
        /// </remarks>
        global::System.Threading.Tasks.Task<global::Baseten.AutoSDKHttpResponse<global::Baseten.TelemetryExportConfigV1>> EditTelemetryExportConfigByIdAsResponseAsync(
            string id,

            global::Baseten.PatchTelemetryExportConfigRequestV1 request,
            global::Baseten.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Partially updates a telemetry export configuration
        /// </summary>
        /// <param name="id"></param>
        /// <param name="endpoint">
        /// OTLP endpoint<br/>
        /// Default Value: openapi-json-null-sentinel-value-2BF93600-0FE4-4250-987A-E5DDB203E464
        /// </param>
        /// <param name="protocol">
        /// OTLP protocol (otlp_http supported)<br/>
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
        /// Up to 3 additional HTTP headers sent with each export request<br/>
        /// Default Value: openapi-json-null-sentinel-value-2BF93600-0FE4-4250-987A-E5DDB203E464
        /// </param>
        /// <param name="enabled">
        /// Whether exporting is enabled<br/>
        /// Default Value: openapi-json-null-sentinel-value-2BF93600-0FE4-4250-987A-E5DDB203E464
        /// </param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::System.InvalidOperationException"></exception>
        global::System.Threading.Tasks.Task<global::Baseten.TelemetryExportConfigV1> EditTelemetryExportConfigByIdAsync(
            string id,
            string? endpoint = default,
            string? protocol = default,
            global::Baseten.PatchTelemetryExportConfigRequestV1MetricsTemporality? metricsTemporality = default,
            string? authHeaderName = default,
            string? authHeaderValue = default,
            global::System.Collections.Generic.Dictionary<string, string>? additionalHeaders = default,
            bool? enabled = default,
            global::Baseten.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
    }
}