#nullable enable

namespace Baseten
{
    public partial interface IBasetenClient
    {
        /// <summary>
        /// Updates the authenticated organization<br/>
        /// Updates settings of the organization of the user making the request. Only organization admins can call it. Omitted fields are unchanged.
        /// </summary>
        /// <param name="request"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::Baseten.ApiException"></exception>
        /// <remarks>
        /// curl --request PATCH \<br/>
        /// --url https://api.baseten.co/v1/organizations/me \<br/>
        /// --header "Authorization: Bearer $BASETEN_API_KEY" \<br/>
        /// --data '{<br/>
        ///   "allow_personal_api_keys": null,<br/>
        ///   "allow_service_account_api_keys": null,<br/>
        ///   "everyone_can_see_pricing": null,<br/>
        ///   "allow_team_admins_to_manage_roles": null<br/>
        /// }'
        /// </remarks>
        global::System.Threading.Tasks.Task<global::Baseten.OrganizationInfoV1> EditOrganizationsMeAsync(

            global::Baseten.UpdateOrganizationRequestV1 request,
            global::Baseten.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Updates the authenticated organization<br/>
        /// Updates settings of the organization of the user making the request. Only organization admins can call it. Omitted fields are unchanged.
        /// </summary>
        /// <param name="request"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::Baseten.ApiException"></exception>
        /// <remarks>
        /// curl --request PATCH \<br/>
        /// --url https://api.baseten.co/v1/organizations/me \<br/>
        /// --header "Authorization: Bearer $BASETEN_API_KEY" \<br/>
        /// --data '{<br/>
        ///   "allow_personal_api_keys": null,<br/>
        ///   "allow_service_account_api_keys": null,<br/>
        ///   "everyone_can_see_pricing": null,<br/>
        ///   "allow_team_admins_to_manage_roles": null<br/>
        /// }'
        /// </remarks>
        global::System.Threading.Tasks.Task<global::Baseten.AutoSDKHttpResponse<global::Baseten.OrganizationInfoV1>> EditOrganizationsMeAsResponseAsync(

            global::Baseten.UpdateOrganizationRequestV1 request,
            global::Baseten.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Updates the authenticated organization<br/>
        /// Updates settings of the organization of the user making the request. Only organization admins can call it. Omitted fields are unchanged.
        /// </summary>
        /// <param name="allowPersonalApiKeys">
        /// Whether members can create new personal API keys. Null is not accepted.<br/>
        /// Default Value: openapi-json-null-sentinel-value-2BF93600-0FE4-4250-987A-E5DDB203E464
        /// </param>
        /// <param name="allowServiceAccountApiKeys">
        /// Whether new team and organization API keys can be created. Null is not accepted.<br/>
        /// Default Value: openapi-json-null-sentinel-value-2BF93600-0FE4-4250-987A-E5DDB203E464
        /// </param>
        /// <param name="everyoneCanSeePricing">
        /// Allow everyone, including API keys, to see pricing. When false, only organization roles with pricing.read grant access. Null is not accepted.<br/>
        /// Default Value: openapi-json-null-sentinel-value-2BF93600-0FE4-4250-987A-E5DDB203E464
        /// </param>
        /// <param name="allowTeamAdminsToManageRoles">
        /// Whether team admins create, change, and delete their team's custom roles. Needs `access.role.write` for the organization. Null is not accepted.<br/>
        /// Default Value: openapi-json-null-sentinel-value-2BF93600-0FE4-4250-987A-E5DDB203E464
        /// </param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::System.InvalidOperationException"></exception>
        global::System.Threading.Tasks.Task<global::Baseten.OrganizationInfoV1> EditOrganizationsMeAsync(
            bool? allowPersonalApiKeys = default,
            bool? allowServiceAccountApiKeys = default,
            bool? everyoneCanSeePricing = default,
            bool? allowTeamAdminsToManageRoles = default,
            global::Baseten.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
    }
}