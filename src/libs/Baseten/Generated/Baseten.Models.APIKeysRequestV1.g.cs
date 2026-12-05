
#nullable enable

namespace Baseten
{
    /// <summary>
    ///
    /// </summary>
    public sealed partial class APIKeysRequestV1
    {
        /// <summary>
        /// Filter by API key type<br/>
        /// Default Value: openapi-json-null-sentinel-value-2BF93600-0FE4-4250-987A-E5DDB203E464
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("type")]
        public global::Baseten.APIKeyCategory? Type { get; set; }

        /// <summary>
        /// Return only keys created by the authenticated user<br/>
        /// Default Value: false
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("created_by_me")]
        public bool? CreatedByMe { get; set; }

        /// <summary>
        /// Return only this service account's keys, which are SERVICE_ACCOUNT keys.<br/>
        /// Default Value: openapi-json-null-sentinel-value-2BF93600-0FE4-4250-987A-E5DDB203E464
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("service_account_id")]
        public string? ServiceAccountId { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="APIKeysRequestV1" /> class.
        /// </summary>
        /// <param name="type">
        /// Filter by API key type<br/>
        /// Default Value: openapi-json-null-sentinel-value-2BF93600-0FE4-4250-987A-E5DDB203E464
        /// </param>
        /// <param name="createdByMe">
        /// Return only keys created by the authenticated user<br/>
        /// Default Value: false
        /// </param>
        /// <param name="serviceAccountId">
        /// Return only this service account's keys, which are SERVICE_ACCOUNT keys.<br/>
        /// Default Value: openapi-json-null-sentinel-value-2BF93600-0FE4-4250-987A-E5DDB203E464
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public APIKeysRequestV1(
            global::Baseten.APIKeyCategory? type,
            bool? createdByMe,
            string? serviceAccountId)
        {
            this.Type = type;
            this.CreatedByMe = createdByMe;
            this.ServiceAccountId = serviceAccountId;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="APIKeysRequestV1" /> class.
        /// </summary>
        public APIKeysRequestV1()
        {
        }

    }
}