#nullable enable

namespace Baseten
{
    public partial interface IBasetenClient
    {
        /// <summary>
        /// Creates a route<br/>
        /// Creates and derives a name for the provided route configuration. CONNECTION targets reference a connection owned by the route's team; create the connection first. INTELLIGENT targets reference a route classifier from GET /v1/grid/route_classifiers. `fallbacks.rules` holds at most one rule: when any of its `conditions` is met on `target`, the gateway tries its `targets` in order, moving to the next on any failure until one succeeds, and returns the primary error if all fail. UPSTREAM_ERROR is met by an upstream status of 400 or above.
        /// </summary>
        /// <param name="request"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::Baseten.ApiException"></exception>
        /// <remarks>
        /// curl --request POST \<br/>
        /// --url https://api.baseten.co/v1/grid/routes \<br/>
        /// --header "Authorization: Bearer $BASETEN_API_KEY" \<br/>
        /// --data '{<br/>
        ///   "team_id": "abc1234",<br/>
        ///   "display_name": "Assistant",<br/>
        ///   "target": {<br/>
        ///     "model": "zai-org/GLM-5.3",<br/>
        ///     "type": "BASETEN_MODEL_API"<br/>
        ///   },<br/>
        ///   "description": "Assistant for code review and debugging.",<br/>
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
        global::System.Threading.Tasks.Task<global::Baseten.GridRouteV1> CreateGridRoutesAsync(

            global::Baseten.CreateGridRouteRequestV1 request,
            global::Baseten.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Creates a route<br/>
        /// Creates and derives a name for the provided route configuration. CONNECTION targets reference a connection owned by the route's team; create the connection first. INTELLIGENT targets reference a route classifier from GET /v1/grid/route_classifiers. `fallbacks.rules` holds at most one rule: when any of its `conditions` is met on `target`, the gateway tries its `targets` in order, moving to the next on any failure until one succeeds, and returns the primary error if all fail. UPSTREAM_ERROR is met by an upstream status of 400 or above.
        /// </summary>
        /// <param name="request"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::Baseten.ApiException"></exception>
        /// <remarks>
        /// curl --request POST \<br/>
        /// --url https://api.baseten.co/v1/grid/routes \<br/>
        /// --header "Authorization: Bearer $BASETEN_API_KEY" \<br/>
        /// --data '{<br/>
        ///   "team_id": "abc1234",<br/>
        ///   "display_name": "Assistant",<br/>
        ///   "target": {<br/>
        ///     "model": "zai-org/GLM-5.3",<br/>
        ///     "type": "BASETEN_MODEL_API"<br/>
        ///   },<br/>
        ///   "description": "Assistant for code review and debugging.",<br/>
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
        global::System.Threading.Tasks.Task<global::Baseten.AutoSDKHttpResponse<global::Baseten.GridRouteV1>> CreateGridRoutesAsResponseAsync(

            global::Baseten.CreateGridRouteRequestV1 request,
            global::Baseten.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Creates a route<br/>
        /// Creates and derives a name for the provided route configuration. CONNECTION targets reference a connection owned by the route's team; create the connection first. INTELLIGENT targets reference a route classifier from GET /v1/grid/route_classifiers. `fallbacks.rules` holds at most one rule: when any of its `conditions` is met on `target`, the gateway tries its `targets` in order, moving to the next on any failure until one succeeds, and returns the primary error if all fail. UPSTREAM_ERROR is met by an upstream status of 400 or above.
        /// </summary>
        /// <param name="teamId">
        /// Identifier of the team that owns the route.<br/>
        /// Default Value: openapi-json-null-sentinel-value-2BF93600-0FE4-4250-987A-E5DDB203E464
        /// </param>
        /// <param name="displayName">
        /// Display label. Omit to use the route's name; required for INTELLIGENT targets. Null is not accepted.<br/>
        /// Default Value: openapi-json-null-sentinel-value-2BF93600-0FE4-4250-987A-E5DDB203E464
        /// </param>
        /// <param name="target">
        /// Upstream target for the route. CONNECTION targets use the provider and credentials of a connection owned by the route's team. INTELLIGENT targets need at least one of the route classifier's models, and one of its fallback models, servable by the team.
        /// </param>
        /// <param name="description">
        /// Short description of the route. Omit for no description; null is not accepted.<br/>
        /// Default Value: openapi-json-null-sentinel-value-2BF93600-0FE4-4250-987A-E5DDB203E464
        /// </param>
        /// <param name="fallbacks">
        /// Fallback settings for the route. When any condition in a rule's `conditions` is met on `target`, the gateway enters that rule's `targets` waterfall: it tries `targets` in order, moving to the next one on any failure, until one succeeds. If all of them fail, the primary error is returned. UPSTREAM_ERROR is met by an upstream status of 400 or above. Omit for no fallbacks; null is not accepted.<br/>
        /// Default Value: openapi-json-null-sentinel-value-2BF93600-0FE4-4250-987A-E5DDB203E464
        /// </param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::System.InvalidOperationException"></exception>
        global::System.Threading.Tasks.Task<global::Baseten.GridRouteV1> CreateGridRoutesAsync(
            global::Baseten.Target2 target,
            string? teamId = default,
            string? displayName = default,
            string? description = default,
            global::Baseten.UpsertGridRouteFallbacksV1? fallbacks = default,
            global::Baseten.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
    }
}