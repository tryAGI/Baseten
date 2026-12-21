#nullable enable

namespace Baseten
{
    public partial interface IBasetenClient
    {
        /// <summary>
        /// Removes a user from a team<br/>
        /// Removes the team role the user was given, which removes them from the team, and, unless they retain organization admin access, reassigns their models, chains, and training projects in the team to an organization admin. Access through a directory group or from being an organization admin remains. Returns 404 when the user wasn't given a team role. Users can't be removed from the default team. Requires an admin of this team or an organization admin. Returns 403 if you can see the team but can't manage it, or 404 if you can't see it. Temporary; may be removed once fine-grained access control is available.
        /// </summary>
        /// <param name="teamId"></param>
        /// <param name="userId"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::Baseten.ApiException"></exception>
        /// <remarks>
        /// curl --request DELETE \<br/>
        /// --url https://api.baseten.co/v1/teams/{team_id}/users/{user_id} \<br/>
        /// --header "Authorization: Bearer $BASETEN_API_KEY"
        /// </remarks>
        global::System.Threading.Tasks.Task<global::Baseten.TeamUserTombstoneV1> DeleteTeamsByTeamIdUsersByUserIdAsync(
            string teamId,
            string userId,
            global::Baseten.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Removes a user from a team<br/>
        /// Removes the team role the user was given, which removes them from the team, and, unless they retain organization admin access, reassigns their models, chains, and training projects in the team to an organization admin. Access through a directory group or from being an organization admin remains. Returns 404 when the user wasn't given a team role. Users can't be removed from the default team. Requires an admin of this team or an organization admin. Returns 403 if you can see the team but can't manage it, or 404 if you can't see it. Temporary; may be removed once fine-grained access control is available.
        /// </summary>
        /// <param name="teamId"></param>
        /// <param name="userId"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::Baseten.ApiException"></exception>
        /// <remarks>
        /// curl --request DELETE \<br/>
        /// --url https://api.baseten.co/v1/teams/{team_id}/users/{user_id} \<br/>
        /// --header "Authorization: Bearer $BASETEN_API_KEY"
        /// </remarks>
        global::System.Threading.Tasks.Task<global::Baseten.AutoSDKHttpResponse<global::Baseten.TeamUserTombstoneV1>> DeleteTeamsByTeamIdUsersByUserIdAsResponseAsync(
            string teamId,
            string userId,
            global::Baseten.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
    }
}