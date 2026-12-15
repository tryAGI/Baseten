
#nullable enable

namespace Baseten
{
    /// <summary>
    /// The organization's checkpoint TTL default or maximum was changed.
    /// </summary>
    public sealed partial class AuditLogEventOrganizationCheckpointTtlPolicyUpdatedV1
    {
        /// <summary>
        ///
        /// </summary>
        /// <default>"ORGANIZATION_CHECKPOINT_TTL_POLICY_UPDATED"</default>
        [global::System.Text.Json.Serialization.JsonPropertyName("event_type")]
        public string EventType { get; set; } = "ORGANIZATION_CHECKPOINT_TTL_POLICY_UPDATED";

        /// <summary>
        /// ID of the organization.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("organization_id")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required string OrganizationId { get; set; }

        /// <summary>
        /// TTL new checkpoints get, in seconds. Null means none.<br/>
        /// Default Value: openapi-json-null-sentinel-value-2BF93600-0FE4-4250-987A-E5DDB203E464
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("default_ttl_seconds")]
        public int? DefaultTtlSeconds { get; set; }

        /// <summary>
        /// Longest TTL a checkpoint can be given, in seconds. Null means no limit.<br/>
        /// Default Value: openapi-json-null-sentinel-value-2BF93600-0FE4-4250-987A-E5DDB203E464
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("max_ttl_seconds")]
        public int? MaxTtlSeconds { get; set; }

        /// <summary>
        /// Default TTL before the change, in seconds.<br/>
        /// Default Value: openapi-json-null-sentinel-value-2BF93600-0FE4-4250-987A-E5DDB203E464
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("previous_default_ttl_seconds")]
        public int? PreviousDefaultTtlSeconds { get; set; }

        /// <summary>
        /// Maximum TTL before the change, in seconds.<br/>
        /// Default Value: openapi-json-null-sentinel-value-2BF93600-0FE4-4250-987A-E5DDB203E464
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("previous_max_ttl_seconds")]
        public int? PreviousMaxTtlSeconds { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="AuditLogEventOrganizationCheckpointTtlPolicyUpdatedV1" /> class.
        /// </summary>
        /// <param name="organizationId">
        /// ID of the organization.
        /// </param>
        /// <param name="defaultTtlSeconds">
        /// TTL new checkpoints get, in seconds. Null means none.<br/>
        /// Default Value: openapi-json-null-sentinel-value-2BF93600-0FE4-4250-987A-E5DDB203E464
        /// </param>
        /// <param name="maxTtlSeconds">
        /// Longest TTL a checkpoint can be given, in seconds. Null means no limit.<br/>
        /// Default Value: openapi-json-null-sentinel-value-2BF93600-0FE4-4250-987A-E5DDB203E464
        /// </param>
        /// <param name="previousDefaultTtlSeconds">
        /// Default TTL before the change, in seconds.<br/>
        /// Default Value: openapi-json-null-sentinel-value-2BF93600-0FE4-4250-987A-E5DDB203E464
        /// </param>
        /// <param name="previousMaxTtlSeconds">
        /// Maximum TTL before the change, in seconds.<br/>
        /// Default Value: openapi-json-null-sentinel-value-2BF93600-0FE4-4250-987A-E5DDB203E464
        /// </param>
        /// <param name="eventType"></param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public AuditLogEventOrganizationCheckpointTtlPolicyUpdatedV1(
            string organizationId,
            int? defaultTtlSeconds,
            int? maxTtlSeconds,
            int? previousDefaultTtlSeconds,
            int? previousMaxTtlSeconds,
            string eventType = "ORGANIZATION_CHECKPOINT_TTL_POLICY_UPDATED")
        {
            this.EventType = eventType;
            this.OrganizationId = organizationId ?? throw new global::System.ArgumentNullException(nameof(organizationId));
            this.DefaultTtlSeconds = defaultTtlSeconds;
            this.MaxTtlSeconds = maxTtlSeconds;
            this.PreviousDefaultTtlSeconds = previousDefaultTtlSeconds;
            this.PreviousMaxTtlSeconds = previousMaxTtlSeconds;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="AuditLogEventOrganizationCheckpointTtlPolicyUpdatedV1" /> class.
        /// </summary>
        public AuditLogEventOrganizationCheckpointTtlPolicyUpdatedV1()
        {
        }

        /// <summary>
        /// Creates a new <see cref="AuditLogEventOrganizationCheckpointTtlPolicyUpdatedV1"/> from its single non-const required field,
        /// hardcoding any const discriminator fields.
        /// </summary>
        public static AuditLogEventOrganizationCheckpointTtlPolicyUpdatedV1 FromOrganizationId(string organizationId)
        {
            return new AuditLogEventOrganizationCheckpointTtlPolicyUpdatedV1
            {
                OrganizationId = organizationId,
            };
        }

    }
}