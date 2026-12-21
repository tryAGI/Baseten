#nullable enable

namespace Baseten
{
    public partial interface IBasetenClient
    {
        /// <summary>
        /// Adds a user to a team<br/>
        /// Gives the user a team role. Returns 409 when the user already has a team role on the team; to change it, update their team role instead. Organization admins have access to every team and can't be given a team role. In an organization without teams enabled, giving a user `TEAM_ADMIN` on the default team returns 409. Requires an admin of this team or an organization admin. Returns 403 if you can see the team but can't manage it, or 404 if you can't see it. Temporary; may be removed once fine-grained access control is available.
        /// </summary>
        /// <param name="teamId"></param>
        /// <param name="request"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::Baseten.ApiException"></exception>
        /// <remarks>
        /// curl --request POST \<br/>
        /// --url https://api.baseten.co/v1/teams/{team_id}/users \<br/>
        /// --header "Authorization: Bearer $BASETEN_API_KEY" \<br/>
        /// --data '{<br/>
        ///   "user_id": "4kq2v9p",<br/>
        ///   "team_role": "TEAM_VIEWER"<br/>
        /// }'
        /// </remarks>
        global::System.Threading.Tasks.Task<global::Baseten.TeamUserV1> CreateTeamsByTeamIdUsersAsync(
            string teamId,

            global::Baseten.CreateTeamUserRequestV1 request,
            global::Baseten.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Adds a user to a team<br/>
        /// Gives the user a team role. Returns 409 when the user already has a team role on the team; to change it, update their team role instead. Organization admins have access to every team and can't be given a team role. In an organization without teams enabled, giving a user `TEAM_ADMIN` on the default team returns 409. Requires an admin of this team or an organization admin. Returns 403 if you can see the team but can't manage it, or 404 if you can't see it. Temporary; may be removed once fine-grained access control is available.
        /// </summary>
        /// <param name="teamId"></param>
        /// <param name="request"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::Baseten.ApiException"></exception>
        /// <remarks>
        /// curl --request POST \<br/>
        /// --url https://api.baseten.co/v1/teams/{team_id}/users \<br/>
        /// --header "Authorization: Bearer $BASETEN_API_KEY" \<br/>
        /// --data '{<br/>
        ///   "user_id": "4kq2v9p",<br/>
        ///   "team_role": "TEAM_VIEWER"<br/>
        /// }'
        /// </remarks>
        global::System.Threading.Tasks.Task<global::Baseten.AutoSDKHttpResponse<global::Baseten.TeamUserV1>> CreateTeamsByTeamIdUsersAsResponseAsync(
            string teamId,

            global::Baseten.CreateTeamUserRequestV1 request,
            global::Baseten.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Adds a user to a team<br/>
        /// Gives the user a team role. Returns 409 when the user already has a team role on the team; to change it, update their team role instead. Organization admins have access to every team and can't be given a team role. In an organization without teams enabled, giving a user `TEAM_ADMIN` on the default team returns 409. Requires an admin of this team or an organization admin. Returns 403 if you can see the team but can't manage it, or 404 if you can't see it. Temporary; may be removed once fine-grained access control is available.
        /// </summary>
        /// <param name="teamId"></param>
        /// <param name="userId">
        /// ID of the user to add, from `GET /v1/users`
        /// </param>
        /// <param name="teamRole">
        /// Team role to give the user
        /// </param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::System.InvalidOperationException"></exception>
        global::System.Threading.Tasks.Task<global::Baseten.TeamUserV1> CreateTeamsByTeamIdUsersAsync(
            string teamId,
            string userId,
            global::Baseten.TeamRoleV1 teamRole,
            global::Baseten.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
    }
}