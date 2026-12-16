
#nullable enable

namespace Baseten
{
    /// <summary>
    /// Whether you hold a permission where a check asked about it.
    /// </summary>
    public sealed partial class AccessCheckResultV1
    {
        /// <summary>
        /// Name of the permission
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("permission")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required string Permission { get; set; }

        /// <summary>
        /// ID of the team it was checked in, if any
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("team_id")]
        public string? TeamId { get; set; }

        /// <summary>
        /// Where it was checked, as the check named it; empty for a team or the organization
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("resource_set")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::System.Collections.Generic.IList<global::Baseten.AccessResourceV1> ResourceSet { get; set; }

        /// <summary>
        /// Whether you hold the permission there
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("allowed")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required bool Allowed { get; set; }

        /// <summary>
        /// Why the check doesn't allow it: `PERMISSION_DENIED` when you don't hold the permission, or why the check couldn't be answered, such as `RESOURCE_NOT_FOUND` for a resource that was deleted. Null when it's allowed.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("disallowed_reason")]
        public global::Baseten.AccessCheckDisallowedReasonV1? DisallowedReason { get; set; }

        /// <summary>
        /// Why the check doesn't allow it, in words. Null when it's allowed.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("disallowed_message")]
        public string? DisallowedMessage { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="AccessCheckResultV1" /> class.
        /// </summary>
        /// <param name="permission">
        /// Name of the permission
        /// </param>
        /// <param name="resourceSet">
        /// Where it was checked, as the check named it; empty for a team or the organization
        /// </param>
        /// <param name="allowed">
        /// Whether you hold the permission there
        /// </param>
        /// <param name="teamId">
        /// ID of the team it was checked in, if any
        /// </param>
        /// <param name="disallowedReason">
        /// Why the check doesn't allow it: `PERMISSION_DENIED` when you don't hold the permission, or why the check couldn't be answered, such as `RESOURCE_NOT_FOUND` for a resource that was deleted. Null when it's allowed.
        /// </param>
        /// <param name="disallowedMessage">
        /// Why the check doesn't allow it, in words. Null when it's allowed.
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public AccessCheckResultV1(
            string permission,
            global::System.Collections.Generic.IList<global::Baseten.AccessResourceV1> resourceSet,
            bool allowed,
            string? teamId,
            global::Baseten.AccessCheckDisallowedReasonV1? disallowedReason,
            string? disallowedMessage)
        {
            this.Permission = permission ?? throw new global::System.ArgumentNullException(nameof(permission));
            this.TeamId = teamId;
            this.ResourceSet = resourceSet ?? throw new global::System.ArgumentNullException(nameof(resourceSet));
            this.Allowed = allowed;
            this.DisallowedReason = disallowedReason;
            this.DisallowedMessage = disallowedMessage;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="AccessCheckResultV1" /> class.
        /// </summary>
        public AccessCheckResultV1()
        {
        }

    }
}