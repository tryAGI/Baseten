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
        /// --url https://api.baseten.co/v1/telemetry_export_configs/{id} \<br/>
        /// --header "Authorization: Bearer $BASETEN_API_KEY" \<br/>
        /// --data '{<br/>
        ///   "enabled": false<br/>
        /// }'
        /// </remarks>
        global::System.Threading.Tasks.Task<global::Baseten.TelemetryExportConfigV1> EditTelemetryExportConfigsByIdAsync(
            string id,

            global::Baseten.UpdateTelemetryExportConfigRequestV1 request,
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
        /// --url https://api.baseten.co/v1/telemetry_export_configs/{id} \<br/>
        /// --header "Authorization: Bearer $BASETEN_API_KEY" \<br/>
        /// --data '{<br/>
        ///   "enabled": false<br/>
        /// }'
        /// </remarks>
        global::System.Threading.Tasks.Task<global::Baseten.AutoSDKHttpResponse<global::Baseten.TelemetryExportConfigV1>> EditTelemetryExportConfigsByIdAsResponseAsync(
            string id,

            global::Baseten.UpdateTelemetryExportConfigRequestV1 request,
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
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::System.InvalidOperationException"></exception>
        global::System.Threading.Tasks.Task<global::Baseten.TelemetryExportConfigV1> EditTelemetryExportConfigsByIdAsync(
            string id,
            string? endpoint = default,
            global::Baseten.TelemetryExportProtocolV1? protocol = default,
            global::Baseten.TelemetryExportMetricsTemporalityV1? metricsTemporality = default,
            string? authHeaderName = default,
            string? authHeaderValue = default,
            global::System.Collections.Generic.Dictionary<string, string>? additionalHeaders = default,
            bool? enabled = default,
            int? samplePercentage = default,
            global::Baseten.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
    }
}