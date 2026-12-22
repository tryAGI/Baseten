
#nullable enable

namespace Baseten
{
    /// <summary>
    /// An administrator changed the organization's inference IP allowlist.
    /// </summary>
    public sealed partial class AuditLogEventOrganizationIpAllowlistUpdatedV1
    {
        /// <summary>
        ///
        /// </summary>
        /// <default>"ORGANIZATION_IP_ALLOWLIST_UPDATED"</default>
        [global::System.Text.Json.Serialization.JsonPropertyName("event_type")]
        public string EventType { get; set; } = "ORGANIZATION_IP_ALLOWLIST_UPDATED";

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("organization_id")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required string OrganizationId { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("organization_name")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required string OrganizationName { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("previous_cidrs")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::System.Collections.Generic.IList<string> PreviousCidrs { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("new_cidrs")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::System.Collections.Generic.IList<string> NewCidrs { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="AuditLogEventOrganizationIpAllowlistUpdatedV1" /> class.
        /// </summary>
        /// <param name="organizationId"></param>
        /// <param name="organizationName"></param>
        /// <param name="previousCidrs"></param>
        /// <param name="newCidrs"></param>
        /// <param name="eventType"></param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public AuditLogEventOrganizationIpAllowlistUpdatedV1(
            string organizationId,
            string organizationName,
            global::System.Collections.Generic.IList<string> previousCidrs,
            global::System.Collections.Generic.IList<string> newCidrs,
            string eventType = "ORGANIZATION_IP_ALLOWLIST_UPDATED")
        {
            this.EventType = eventType;
            this.OrganizationId = organizationId ?? throw new global::System.ArgumentNullException(nameof(organizationId));
            this.OrganizationName = organizationName ?? throw new global::System.ArgumentNullException(nameof(organizationName));
            this.PreviousCidrs = previousCidrs ?? throw new global::System.ArgumentNullException(nameof(previousCidrs));
            this.NewCidrs = newCidrs ?? throw new global::System.ArgumentNullException(nameof(newCidrs));
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="AuditLogEventOrganizationIpAllowlistUpdatedV1" /> class.
        /// </summary>
        public AuditLogEventOrganizationIpAllowlistUpdatedV1()
        {
        }

    }
}