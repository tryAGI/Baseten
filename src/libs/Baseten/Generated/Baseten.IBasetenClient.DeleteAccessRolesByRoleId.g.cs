#nullable enable

namespace Baseten
{
    public partial interface IBasetenClient
    {
        /// <summary>
        /// Deletes a custom role<br/>
        /// Needs `access.role.delete` where the role applies; for a team's role, for the organization unless it lets team admins manage roles. The role's assignments are deleted with it unless you pass `replace_with_role_id`, which moves every assignment to that role in the same request, or changes nothing if one can't move: a replacement that grants nothing on an assignment's resources returns 400 with reason `ROLE_GRANTS_NOTHING_ON_RESOURCES`. Built-in roles return 400.
        /// </summary>
        /// <param name="replaceWithRoleId">
        /// Default Value: openapi-json-null-sentinel-value-2BF93600-0FE4-4250-987A-E5DDB203E464
        /// </param>
        /// <param name="roleId"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::Baseten.ApiException"></exception>
        /// <remarks>
        /// curl --request DELETE \<br/>
        /// --url https://api.baseten.co/v1/access/roles/{role_id} \<br/>
        /// --header "Authorization: Bearer $BASETEN_API_KEY"
        /// </remarks>
        global::System.Threading.Tasks.Task<global::Baseten.AccessRoleTombstoneV1> DeleteAccessRolesByRoleIdAsync(
            string roleId,
            string? replaceWithRoleId = default,
            global::Baseten.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Deletes a custom role<br/>
        /// Needs `access.role.delete` where the role applies; for a team's role, for the organization unless it lets team admins manage roles. The role's assignments are deleted with it unless you pass `replace_with_role_id`, which moves every assignment to that role in the same request, or changes nothing if one can't move: a replacement that grants nothing on an assignment's resources returns 400 with reason `ROLE_GRANTS_NOTHING_ON_RESOURCES`. Built-in roles return 400.
        /// </summary>
        /// <param name="replaceWithRoleId">
        /// Default Value: openapi-json-null-sentinel-value-2BF93600-0FE4-4250-987A-E5DDB203E464
        /// </param>
        /// <param name="roleId"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::Baseten.ApiException"></exception>
        /// <remarks>
        /// curl --request DELETE \<br/>
        /// --url https://api.baseten.co/v1/access/roles/{role_id} \<br/>
        /// --header "Authorization: Bearer $BASETEN_API_KEY"
        /// </remarks>
        global::System.Threading.Tasks.Task<global::Baseten.AutoSDKHttpResponse<global::Baseten.AccessRoleTombstoneV1>> DeleteAccessRolesByRoleIdAsResponseAsync(
            string roleId,
            string? replaceWithRoleId = default,
            global::Baseten.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
    }
}