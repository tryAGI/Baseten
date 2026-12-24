
#nullable enable

namespace Baseten
{
    /// <summary>
    ///
    /// </summary>
    public sealed partial class UpsertGridConnectionOpenAIOidcAuthV1
    {
        /// <summary>
        /// Baseten exchanges short-lived OpenID Connect tokens, so no secret is stored.
        /// </summary>
        /// <default>"OIDC"</default>
        [global::System.Text.Json.Serialization.JsonPropertyName("method")]
        public string Method { get; set; } = "OIDC";

        /// <summary>
        /// ID of the OpenAI workload identity provider that trusts Baseten.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("identity_provider_id")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required string IdentityProviderId { get; set; }

        /// <summary>
        /// ID of the OpenAI service account that requests run as.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("service_account_id")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required string ServiceAccountId { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="UpsertGridConnectionOpenAIOidcAuthV1" /> class.
        /// </summary>
        /// <param name="identityProviderId">
        /// ID of the OpenAI workload identity provider that trusts Baseten.
        /// </param>
        /// <param name="serviceAccountId">
        /// ID of the OpenAI service account that requests run as.
        /// </param>
        /// <param name="method">
        /// Baseten exchanges short-lived OpenID Connect tokens, so no secret is stored.
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public UpsertGridConnectionOpenAIOidcAuthV1(
            string identityProviderId,
            string serviceAccountId,
            string method = "OIDC")
        {
            this.Method = method;
            this.IdentityProviderId = identityProviderId ?? throw new global::System.ArgumentNullException(nameof(identityProviderId));
            this.ServiceAccountId = serviceAccountId ?? throw new global::System.ArgumentNullException(nameof(serviceAccountId));
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="UpsertGridConnectionOpenAIOidcAuthV1" /> class.
        /// </summary>
        public UpsertGridConnectionOpenAIOidcAuthV1()
        {
        }

    }
}