
#nullable enable

namespace Baseten
{
    /// <summary>
    /// Represents the metadata of an API key.
    /// </summary>
    public sealed partial class APIKeyInfoV1
    {
        /// <summary>
        /// The prefix of the API key
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("prefix")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required string Prefix { get; set; }

        /// <summary>
        /// Optional name for the API key<br/>
        /// Default Value: openapi-json-null-sentinel-value-2BF93600-0FE4-4250-987A-E5DDB203E464
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("name")]
        public string? Name { get; set; }

        /// <summary>
        /// Type of the API key.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("type")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::Baseten.JsonConverters.APIKeyCategoryJsonConverter))]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::Baseten.APIKeyCategory Type { get; set; }

        /// <summary>
        /// List of model IDs to scope the API key to, only present if type is 'WORKSPACE_EXPORT_METRICS' or 'WORKSPACE_INVOKE'<br/>
        /// Default Value: openapi-json-null-sentinel-value-2BF93600-0FE4-4250-987A-E5DDB203E464
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("model_ids")]
        public global::System.Collections.Generic.IList<string>? ModelIds { get; set; }

        /// <summary>
        /// The name of the team associated with the API key<br/>
        /// Default Value: openapi-json-null-sentinel-value-2BF93600-0FE4-4250-987A-E5DDB203E464
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("team_name")]
        public string? TeamName { get; set; }

        /// <summary>
        /// Creation time in ISO 8601 format
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("created_at")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::System.DateTime CreatedAt { get; set; }

        /// <summary>
        /// Expiry time in ISO 8601 format, or null if the key never expires.<br/>
        /// Default Value: openapi-json-null-sentinel-value-2BF93600-0FE4-4250-987A-E5DDB203E464
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("expires_at")]
        public global::System.DateTime? ExpiresAt { get; set; }

        /// <summary>
        /// Last recorded use in ISO 8601 format, or null if unavailable. Updates may be delayed.<br/>
        /// Default Value: openapi-json-null-sentinel-value-2BF93600-0FE4-4250-987A-E5DDB203E464
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("last_used_at")]
        public global::System.DateTime? LastUsedAt { get; set; }

        /// <summary>
        /// The user who owns the API key. Only present for personal API keys.<br/>
        /// Default Value: openapi-json-null-sentinel-value-2BF93600-0FE4-4250-987A-E5DDB203E464
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("owner")]
        public global::Baseten.APIKeyOwnerV1? Owner { get; set; }

        /// <summary>
        /// ID of the service account the key acts as. Only present for SERVICE_ACCOUNT keys.<br/>
        /// Default Value: openapi-json-null-sentinel-value-2BF93600-0FE4-4250-987A-E5DDB203E464
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("service_account_id")]
        public string? ServiceAccountId { get; set; }

        /// <summary>
        /// Name of the service account the key acts as. Only present for SERVICE_ACCOUNT keys.<br/>
        /// Default Value: openapi-json-null-sentinel-value-2BF93600-0FE4-4250-987A-E5DDB203E464
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("service_account_name")]
        public string? ServiceAccountName { get; set; }

        /// <summary>
        /// ID of the user who created the key. Only present for SERVICE_ACCOUNT keys.<br/>
        /// Default Value: openapi-json-null-sentinel-value-2BF93600-0FE4-4250-987A-E5DDB203E464
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("created_by")]
        public string? CreatedBy { get; set; }

        /// <summary>
        /// Name of the user who created the key. Only present for SERVICE_ACCOUNT keys.<br/>
        /// Default Value: openapi-json-null-sentinel-value-2BF93600-0FE4-4250-987A-E5DDB203E464
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("created_by_name")]
        public string? CreatedByName { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="APIKeyInfoV1" /> class.
        /// </summary>
        /// <param name="prefix">
        /// The prefix of the API key
        /// </param>
        /// <param name="type">
        /// Type of the API key.
        /// </param>
        /// <param name="createdAt">
        /// Creation time in ISO 8601 format
        /// </param>
        /// <param name="name">
        /// Optional name for the API key<br/>
        /// Default Value: openapi-json-null-sentinel-value-2BF93600-0FE4-4250-987A-E5DDB203E464
        /// </param>
        /// <param name="modelIds">
        /// List of model IDs to scope the API key to, only present if type is 'WORKSPACE_EXPORT_METRICS' or 'WORKSPACE_INVOKE'<br/>
        /// Default Value: openapi-json-null-sentinel-value-2BF93600-0FE4-4250-987A-E5DDB203E464
        /// </param>
        /// <param name="teamName">
        /// The name of the team associated with the API key<br/>
        /// Default Value: openapi-json-null-sentinel-value-2BF93600-0FE4-4250-987A-E5DDB203E464
        /// </param>
        /// <param name="expiresAt">
        /// Expiry time in ISO 8601 format, or null if the key never expires.<br/>
        /// Default Value: openapi-json-null-sentinel-value-2BF93600-0FE4-4250-987A-E5DDB203E464
        /// </param>
        /// <param name="lastUsedAt">
        /// Last recorded use in ISO 8601 format, or null if unavailable. Updates may be delayed.<br/>
        /// Default Value: openapi-json-null-sentinel-value-2BF93600-0FE4-4250-987A-E5DDB203E464
        /// </param>
        /// <param name="owner">
        /// The user who owns the API key. Only present for personal API keys.<br/>
        /// Default Value: openapi-json-null-sentinel-value-2BF93600-0FE4-4250-987A-E5DDB203E464
        /// </param>
        /// <param name="serviceAccountId">
        /// ID of the service account the key acts as. Only present for SERVICE_ACCOUNT keys.<br/>
        /// Default Value: openapi-json-null-sentinel-value-2BF93600-0FE4-4250-987A-E5DDB203E464
        /// </param>
        /// <param name="serviceAccountName">
        /// Name of the service account the key acts as. Only present for SERVICE_ACCOUNT keys.<br/>
        /// Default Value: openapi-json-null-sentinel-value-2BF93600-0FE4-4250-987A-E5DDB203E464
        /// </param>
        /// <param name="createdBy">
        /// ID of the user who created the key. Only present for SERVICE_ACCOUNT keys.<br/>
        /// Default Value: openapi-json-null-sentinel-value-2BF93600-0FE4-4250-987A-E5DDB203E464
        /// </param>
        /// <param name="createdByName">
        /// Name of the user who created the key. Only present for SERVICE_ACCOUNT keys.<br/>
        /// Default Value: openapi-json-null-sentinel-value-2BF93600-0FE4-4250-987A-E5DDB203E464
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public APIKeyInfoV1(
            string prefix,
            global::Baseten.APIKeyCategory type,
            global::System.DateTime createdAt,
            string? name,
            global::System.Collections.Generic.IList<string>? modelIds,
            string? teamName,
            global::System.DateTime? expiresAt,
            global::System.DateTime? lastUsedAt,
            global::Baseten.APIKeyOwnerV1? owner,
            string? serviceAccountId,
            string? serviceAccountName,
            string? createdBy,
            string? createdByName)
        {
            this.Prefix = prefix ?? throw new global::System.ArgumentNullException(nameof(prefix));
            this.Name = name;
            this.Type = type;
            this.ModelIds = modelIds;
            this.TeamName = teamName;
            this.CreatedAt = createdAt;
            this.ExpiresAt = expiresAt;
            this.LastUsedAt = lastUsedAt;
            this.Owner = owner;
            this.ServiceAccountId = serviceAccountId;
            this.ServiceAccountName = serviceAccountName;
            this.CreatedBy = createdBy;
            this.CreatedByName = createdByName;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="APIKeyInfoV1" /> class.
        /// </summary>
        public APIKeyInfoV1()
        {
        }

    }
}