#nullable enable

namespace Baseten
{
    public partial interface IBasetenClient
    {
        /// <summary>
        /// Updates a team<br/>
        /// Updates the fields you send. Renaming a team keeps its ID. Requires an admin of this team or an organization admin. Returns 403 if you can see the team but can't manage it, or 404 if you can't see it.
        /// </summary>
        /// <param name="teamId"></param>
        /// <param name="request"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::Baseten.ApiException"></exception>
        /// <remarks>
        /// curl --request PATCH \<br/>
        /// --url https://api.baseten.co/v1/teams/{team_id} \<br/>
        /// --header "Authorization: Bearer $BASETEN_API_KEY" \<br/>
        /// --data '{<br/>
        ///   "name": "ml-platform",<br/>
        ///   "icon": "\ud83d\ude80"<br/>
        /// }'
        /// </remarks>
        global::System.Threading.Tasks.Task<global::Baseten.TeamV1> EditTeamsByTeamIdAsync(
            string teamId,

            global::Baseten.UpdateTeamRequestV1 request,
            global::Baseten.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Updates a team<br/>
        /// Updates the fields you send. Renaming a team keeps its ID. Requires an admin of this team or an organization admin. Returns 403 if you can see the team but can't manage it, or 404 if you can't see it.
        /// </summary>
        /// <param name="teamId"></param>
        /// <param name="request"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::Baseten.ApiException"></exception>
        /// <remarks>
        /// curl --request PATCH \<br/>
        /// --url https://api.baseten.co/v1/teams/{team_id} \<br/>
        /// --header "Authorization: Bearer $BASETEN_API_KEY" \<br/>
        /// --data '{<br/>
        ///   "name": "ml-platform",<br/>
        ///   "icon": "\ud83d\ude80"<br/>
        /// }'
        /// </remarks>
        global::System.Threading.Tasks.Task<global::Baseten.AutoSDKHttpResponse<global::Baseten.TeamV1>> EditTeamsByTeamIdAsResponseAsync(
            string teamId,

            global::Baseten.UpdateTeamRequestV1 request,
            global::Baseten.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Updates a team<br/>
        /// Updates the fields you send. Renaming a team keeps its ID. Requires an admin of this team or an organization admin. Returns 403 if you can see the team but can't manage it, or 404 if you can't see it.
        /// </summary>
        /// <param name="teamId"></param>
        /// <param name="name">
        /// Name of the team, unique among the organization's teams<br/>
        /// Default Value: openapi-json-null-sentinel-value-2BF93600-0FE4-4250-987A-E5DDB203E464
        /// </param>
        /// <param name="icon">
        /// Emoji icon of the team, up to 10 characters; null clears it<br/>
        /// Default Value: openapi-json-null-sentinel-value-2BF93600-0FE4-4250-987A-E5DDB203E464
        /// </param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::System.InvalidOperationException"></exception>
        global::System.Threading.Tasks.Task<global::Baseten.TeamV1> EditTeamsByTeamIdAsync(
            string teamId,
            string? name = default,
            string? icon = default,
            global::Baseten.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
    }
}