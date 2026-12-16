#nullable enable

namespace Baseten
{
    public partial interface IBasetenClient
    {
        /// <summary>
        /// Lists a team's users<br/>
        /// Lists users with a standard team role, including users whose access comes only from a directory group or from being an organization admin. For custom-role-only access, see `GET /v1/users/{user_id}/access`. Pass `direct_only=true` to list only users given a team role. Service accounts and invited users aren't listed. Needs `team.read` on the team; without it, returns 404. May be deprecated later in favor of another way to look up a team's users.
        /// </summary>
        /// <param name="cursor">
        /// Default Value: openapi-json-null-sentinel-value-2BF93600-0FE4-4250-987A-E5DDB203E464
        /// </param>
        /// <param name="limit">
        /// Default Value: 100
        /// </param>
        /// <param name="directOnly">
        /// Default Value: false
        /// </param>
        /// <param name="teamId"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::Baseten.ApiException"></exception>
        /// <remarks>
        /// curl --request GET \<br/>
        /// --url https://api.baseten.co/v1/teams/{team_id}/users \<br/>
        /// --header "Authorization: Bearer $BASETEN_API_KEY"
        /// </remarks>
        global::System.Threading.Tasks.Task<global::Baseten.TeamUsersV1> GetTeamsByTeamIdUsersAsync(
            string teamId,
            string? cursor = default,
            int? limit = default,
            bool? directOnly = default,
            global::Baseten.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Lists a team's users<br/>
        /// Lists users with a standard team role, including users whose access comes only from a directory group or from being an organization admin. For custom-role-only access, see `GET /v1/users/{user_id}/access`. Pass `direct_only=true` to list only users given a team role. Service accounts and invited users aren't listed. Needs `team.read` on the team; without it, returns 404. May be deprecated later in favor of another way to look up a team's users.
        /// </summary>
        /// <param name="cursor">
        /// Default Value: openapi-json-null-sentinel-value-2BF93600-0FE4-4250-987A-E5DDB203E464
        /// </param>
        /// <param name="limit">
        /// Default Value: 100
        /// </param>
        /// <param name="directOnly">
        /// Default Value: false
        /// </param>
        /// <param name="teamId"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::Baseten.ApiException"></exception>
        /// <remarks>
        /// curl --request GET \<br/>
        /// --url https://api.baseten.co/v1/teams/{team_id}/users \<br/>
        /// --header "Authorization: Bearer $BASETEN_API_KEY"
        /// </remarks>
        global::System.Threading.Tasks.Task<global::Baseten.AutoSDKHttpResponse<global::Baseten.TeamUsersV1>> GetTeamsByTeamIdUsersAsResponseAsync(
            string teamId,
            string? cursor = default,
            int? limit = default,
            bool? directOnly = default,
            global::Baseten.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
    }
}