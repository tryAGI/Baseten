#nullable enable

namespace Baseten
{
    public partial interface IBasetenClient
    {
        /// <summary>
        /// Updates a connection<br/>
        /// Replaces the connection's configuration. The provider and owning team are immutable. Pass a different `auth` to change the credential or switch auth methods; routes that use the connection keep working. A secret that Baseten created for the connection is deleted once the connection stops using it, and any other secret is left in place.
        /// </summary>
        /// <param name="connectionId"></param>
        /// <param name="request"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::Baseten.ApiException"></exception>
        /// <remarks>
        /// curl --request PATCH \<br/>
        /// --url https://api.baseten.co/v1/grid/connections/{connection_id} \<br/>
        /// --header "Authorization: Bearer $BASETEN_API_KEY" \<br/>
        /// --data '{<br/>
        ///   "config": {<br/>
        ///     "auth": {<br/>
        ///       "method": "API_KEY",<br/>
        ///       "secret_name": "anthropic-key"<br/>
        ///     },<br/>
        ///     "provider": "ANTHROPIC"<br/>
        ///   }<br/>
        /// }'
        /// </remarks>
        global::System.Threading.Tasks.Task<global::Baseten.GridConnectionV1> EditGridConnectionsByConnectionIdAsync(
            string connectionId,

            global::Baseten.UpdateGridConnectionRequestV1 request,
            global::Baseten.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Updates a connection<br/>
        /// Replaces the connection's configuration. The provider and owning team are immutable. Pass a different `auth` to change the credential or switch auth methods; routes that use the connection keep working. A secret that Baseten created for the connection is deleted once the connection stops using it, and any other secret is left in place.
        /// </summary>
        /// <param name="connectionId"></param>
        /// <param name="request"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::Baseten.ApiException"></exception>
        /// <remarks>
        /// curl --request PATCH \<br/>
        /// --url https://api.baseten.co/v1/grid/connections/{connection_id} \<br/>
        /// --header "Authorization: Bearer $BASETEN_API_KEY" \<br/>
        /// --data '{<br/>
        ///   "config": {<br/>
        ///     "auth": {<br/>
        ///       "method": "API_KEY",<br/>
        ///       "secret_name": "anthropic-key"<br/>
        ///     },<br/>
        ///     "provider": "ANTHROPIC"<br/>
        ///   }<br/>
        /// }'
        /// </remarks>
        global::System.Threading.Tasks.Task<global::Baseten.AutoSDKHttpResponse<global::Baseten.GridConnectionV1>> EditGridConnectionsByConnectionIdAsResponseAsync(
            string connectionId,

            global::Baseten.UpdateGridConnectionRequestV1 request,
            global::Baseten.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Updates a connection<br/>
        /// Replaces the connection's configuration. The provider and owning team are immutable. Pass a different `auth` to change the credential or switch auth methods; routes that use the connection keep working. A secret that Baseten created for the connection is deleted once the connection stops using it, and any other secret is left in place.
        /// </summary>
        /// <param name="connectionId"></param>
        /// <param name="config">
        /// Complete new connection configuration, replacing the current one. The provider must match the connection and is immutable.
        /// </param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::System.InvalidOperationException"></exception>
        global::System.Threading.Tasks.Task<global::Baseten.GridConnectionV1> EditGridConnectionsByConnectionIdAsync(
            string connectionId,
            global::Baseten.Config3 config,
            global::Baseten.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
    }
}