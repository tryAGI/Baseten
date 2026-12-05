#nullable enable

namespace Baseten
{
    public partial interface IBasetenClient
    {
        /// <summary>
        /// Creates a team<br/>
        /// Creates a team. Requires an organization admin, who has access to the new team without being added to it. Returns 409 when the organization doesn't have teams enabled; contact support to enable them. By default, an organization can have up to 25 teams; contact support to raise the limit. Creating a team past the limit returns 403. Creating a team isn't idempotent: if a request times out, look the team up by name before retrying.
        /// </summary>
        /// <param name="request"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::Baseten.ApiException"></exception>
        /// <remarks>
        /// curl --request POST \<br/>
        /// --url https://api.baseten.co/v1/teams \<br/>
        /// --header "Authorization: Bearer $BASETEN_API_KEY" \<br/>
        /// --data '{<br/>
        ///   "name": "ml-platform",<br/>
        ///   "icon": "\ud83d\ude80"<br/>
        /// }'
        /// </remarks>
        global::System.Threading.Tasks.Task<global::Baseten.TeamV1> CreateTeamsAsync(

            global::Baseten.CreateTeamRequestV1 request,
            global::Baseten.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Creates a team<br/>
        /// Creates a team. Requires an organization admin, who has access to the new team without being added to it. Returns 409 when the organization doesn't have teams enabled; contact support to enable them. By default, an organization can have up to 25 teams; contact support to raise the limit. Creating a team past the limit returns 403. Creating a team isn't idempotent: if a request times out, look the team up by name before retrying.
        /// </summary>
        /// <param name="request"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::Baseten.ApiException"></exception>
        /// <remarks>
        /// curl --request POST \<br/>
        /// --url https://api.baseten.co/v1/teams \<br/>
        /// --header "Authorization: Bearer $BASETEN_API_KEY" \<br/>
        /// --data '{<br/>
        ///   "name": "ml-platform",<br/>
        ///   "icon": "\ud83d\ude80"<br/>
        /// }'
        /// </remarks>
        global::System.Threading.Tasks.Task<global::Baseten.AutoSDKHttpResponse<global::Baseten.TeamV1>> CreateTeamsAsResponseAsync(

            global::Baseten.CreateTeamRequestV1 request,
            global::Baseten.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Creates a team<br/>
        /// Creates a team. Requires an organization admin, who has access to the new team without being added to it. Returns 409 when the organization doesn't have teams enabled; contact support to enable them. By default, an organization can have up to 25 teams; contact support to raise the limit. Creating a team past the limit returns 403. Creating a team isn't idempotent: if a request times out, look the team up by name before retrying.
        /// </summary>
        /// <param name="name">
        /// Name of the team, unique among the organization's teams
        /// </param>
        /// <param name="icon">
        /// Emoji icon of the team, up to 10 characters<br/>
        /// Default Value: openapi-json-null-sentinel-value-2BF93600-0FE4-4250-987A-E5DDB203E464
        /// </param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::System.InvalidOperationException"></exception>
        global::System.Threading.Tasks.Task<global::Baseten.TeamV1> CreateTeamsAsync(
            string name,
            string? icon = default,
            global::Baseten.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
    }
}