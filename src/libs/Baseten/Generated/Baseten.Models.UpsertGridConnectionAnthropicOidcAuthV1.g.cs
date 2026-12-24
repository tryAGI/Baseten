
#nullable enable

namespace Baseten
{
    /// <summary>
    ///
    /// </summary>
    public sealed partial class UpsertGridConnectionAnthropicOidcAuthV1
    {
        /// <summary>
        /// Baseten exchanges short-lived OpenID Connect tokens, so no secret is stored.
        /// </summary>
        /// <default>"OIDC"</default>
        [global::System.Text.Json.Serialization.JsonPropertyName("method")]
        public string Method { get; set; } = "OIDC";

        /// <summary>
        /// ID of the Anthropic organization.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("organization_id")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::System.Guid OrganizationId { get; set; }

        /// <summary>
        /// ID of the Anthropic federation rule that trusts Baseten. The rule's scope must be `workspace:inference`.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("federation_rule_id")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required string FederationRuleId { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="UpsertGridConnectionAnthropicOidcAuthV1" /> class.
        /// </summary>
        /// <param name="organizationId">
        /// ID of the Anthropic organization.
        /// </param>
        /// <param name="federationRuleId">
        /// ID of the Anthropic federation rule that trusts Baseten. The rule's scope must be `workspace:inference`.
        /// </param>
        /// <param name="method">
        /// Baseten exchanges short-lived OpenID Connect tokens, so no secret is stored.
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public UpsertGridConnectionAnthropicOidcAuthV1(
            global::System.Guid organizationId,
            string federationRuleId,
            string method = "OIDC")
        {
            this.Method = method;
            this.OrganizationId = organizationId;
            this.FederationRuleId = federationRuleId ?? throw new global::System.ArgumentNullException(nameof(federationRuleId));
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="UpsertGridConnectionAnthropicOidcAuthV1" /> class.
        /// </summary>
        public UpsertGridConnectionAnthropicOidcAuthV1()
        {
        }

    }
}