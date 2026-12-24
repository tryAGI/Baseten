#nullable enable

namespace Baseten
{
    public partial interface IBasetenClient
    {
        /// <summary>
        /// Gets a user on a team<br/>
        /// Returns a user's standard team role and, when visible, catalog roles assigned directly in the team, including roles limited to specific resources or environments. A user with only custom roles is available through `GET /v1/users/{user_id}/access`. Returns 404 when the user has no standard role on the team. Needs `team.read` on the team; without it, returns 404. May be deprecated later in favor of another way to look up a team's users.
        /// </summary>
        /// <param name="teamId"></param>
        /// <param name="userId"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::Baseten.ApiException"></exception>
        /// <remarks>
        /// curl --request GET \<br/>
        /// --url https://api.baseten.co/v1/teams/{team_id}/users/{user_id} \<br/>
        /// --header "Authorization: Bearer $BASETEN_API_KEY"
        /// </remarks>
        global::System.Threading.Tasks.Task<global::Baseten.TeamUserV1> GetTeamsByTeamIdUsersByUserIdAsync(
            string teamId,
            string userId,
            global::Baseten.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Gets a user on a team<br/>
        /// Returns a user's standard team role and, when visible, catalog roles assigned directly in the team, including roles limited to specific resources or environments. A user with only custom roles is available through `GET /v1/users/{user_id}/access`. Returns 404 when the user has no standard role on the team. Needs `team.read` on the team; without it, returns 404. May be deprecated later in favor of another way to look up a team's users.
        /// </summary>
        /// <param name="teamId"></param>
        /// <param name="userId"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::Baseten.ApiException"></exception>
        /// <remarks>
        /// curl --request GET \<br/>
        /// --url https://api.baseten.co/v1/teams/{team_id}/users/{user_id} \<br/>
        /// --header "Authorization: Bearer $BASETEN_API_KEY"
        /// </remarks>
        global::System.Threading.Tasks.Task<global::Baseten.AutoSDKHttpResponse<global::Baseten.TeamUserV1>> GetTeamsByTeamIdUsersByUserIdAsResponseAsync(
            string teamId,
            string userId,
            global::Baseten.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
    }
}