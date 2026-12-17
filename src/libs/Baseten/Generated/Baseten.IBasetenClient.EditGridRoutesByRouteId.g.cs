#nullable enable

namespace Baseten
{
    public partial interface IBasetenClient
    {
        /// <summary>
        /// Updates a route<br/>
        /// The route name, target, and owning team are immutable. `fallbacks` replaces the route's fallbacks, and `fallbacks.rules` holds at most one rule: when any of its `conditions` is met on `target`, the gateway tries its `targets` in order, moving to the next on any failure until one succeeds, and returns the primary error if all fail. UPSTREAM_ERROR is met by an upstream status of 400 or above. Send {"rules": []} to clear the fallbacks.
        /// </summary>
        /// <param name="routeId"></param>
        /// <param name="request"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::Baseten.ApiException"></exception>
        /// <remarks>
        /// curl --request PATCH \<br/>
        /// --url https://api.baseten.co/v1/grid/routes/{route_id} \<br/>
        /// --header "Authorization: Bearer $BASETEN_API_KEY" \<br/>
        /// --data '{<br/>
        ///   "description": "Assistant for code review and debugging.",<br/>
        ///   "display_name": "Assistant",<br/>
        ///   "fallbacks": {<br/>
        ///     "rules": [<br/>
        ///       {<br/>
        ///         "conditions": [<br/>
        ///           {<br/>
        ///             "type": "UPSTREAM_ERROR"<br/>
        ///           }<br/>
        ///         ],<br/>
        ///         "targets": [<br/>
        ///           {<br/>
        ///             "connection_id": "abc1234",<br/>
        ///             "model": "claude-opus-5-5",<br/>
        ///             "type": "CONNECTION"<br/>
        ///           }<br/>
        ///         ]<br/>
        ///       }<br/>
        ///     ]<br/>
        ///   }<br/>
        /// }'
        /// </remarks>
        global::System.Threading.Tasks.Task<global::Baseten.GridRouteV1> EditGridRoutesByRouteIdAsync(
            string routeId,

            global::Baseten.UpdateGridRouteRequestV1 request,
            global::Baseten.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Updates a route<br/>
        /// The route name, target, and owning team are immutable. `fallbacks` replaces the route's fallbacks, and `fallbacks.rules` holds at most one rule: when any of its `conditions` is met on `target`, the gateway tries its `targets` in order, moving to the next on any failure until one succeeds, and returns the primary error if all fail. UPSTREAM_ERROR is met by an upstream status of 400 or above. Send {"rules": []} to clear the fallbacks.
        /// </summary>
        /// <param name="routeId"></param>
        /// <param name="request"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::Baseten.ApiException"></exception>
        /// <remarks>
        /// curl --request PATCH \<br/>
        /// --url https://api.baseten.co/v1/grid/routes/{route_id} \<br/>
        /// --header "Authorization: Bearer $BASETEN_API_KEY" \<br/>
        /// --data '{<br/>
        ///   "description": "Assistant for code review and debugging.",<br/>
        ///   "display_name": "Assistant",<br/>
        ///   "fallbacks": {<br/>
        ///     "rules": [<br/>
        ///       {<br/>
        ///         "conditions": [<br/>
        ///           {<br/>
        ///             "type": "UPSTREAM_ERROR"<br/>
        ///           }<br/>
        ///         ],<br/>
        ///         "targets": [<br/>
        ///           {<br/>
        ///             "connection_id": "abc1234",<br/>
        ///             "model": "claude-opus-5-5",<br/>
        ///             "type": "CONNECTION"<br/>
        ///           }<br/>
        ///         ]<br/>
        ///       }<br/>
        ///     ]<br/>
        ///   }<br/>
        /// }'
        /// </remarks>
        global::System.Threading.Tasks.Task<global::Baseten.AutoSDKHttpResponse<global::Baseten.GridRouteV1>> EditGridRoutesByRouteIdAsResponseAsync(
            string routeId,

            global::Baseten.UpdateGridRouteRequestV1 request,
            global::Baseten.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Updates a route<br/>
        /// The route name, target, and owning team are immutable. `fallbacks` replaces the route's fallbacks, and `fallbacks.rules` holds at most one rule: when any of its `conditions` is met on `target`, the gateway tries its `targets` in order, moving to the next on any failure until one succeeds, and returns the primary error if all fail. UPSTREAM_ERROR is met by an upstream status of 400 or above. Send {"rules": []} to clear the fallbacks.
        /// </summary>
        /// <param name="routeId"></param>
        /// <param name="description">
        /// New description. Omit to keep the current description; use an empty string to clear it. Null is not accepted.<br/>
        /// Default Value: openapi-json-null-sentinel-value-2BF93600-0FE4-4250-987A-E5DDB203E464
        /// </param>
        /// <param name="displayName">
        /// New display label. Omit to keep the current label; null is not accepted.<br/>
        /// Default Value: openapi-json-null-sentinel-value-2BF93600-0FE4-4250-987A-E5DDB203E464
        /// </param>
        /// <param name="fallbacks">
        /// Fallback settings for the route. When any condition in a rule's `conditions` is met on `target`, the gateway enters that rule's `targets` waterfall: it tries `targets` in order, moving to the next one on any failure, until one succeeds. If all of them fail, the primary error is returned. UPSTREAM_ERROR is met by an upstream status of 400 or above. Replaces the route's fallbacks. Omit to keep the current fallbacks; send {"rules": []} to remove them. Null is not accepted.<br/>
        /// Default Value: openapi-json-null-sentinel-value-2BF93600-0FE4-4250-987A-E5DDB203E464
        /// </param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::System.InvalidOperationException"></exception>
        global::System.Threading.Tasks.Task<global::Baseten.GridRouteV1> EditGridRoutesByRouteIdAsync(
            string routeId,
            string? description = default,
            string? displayName = default,
            global::Baseten.UpsertGridRouteFallbacksV1? fallbacks = default,
            global::Baseten.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
    }
}