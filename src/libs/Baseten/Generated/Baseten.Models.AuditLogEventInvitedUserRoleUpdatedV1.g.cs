
#nullable enable

namespace Baseten
{
    /// <summary>
    /// A pending invitation's organization role was changed.
    /// </summary>
    public sealed partial class AuditLogEventInvitedUserRoleUpdatedV1
    {
        /// <summary>
        ///
        /// </summary>
        /// <default>"INVITED_USER_ROLE_UPDATED"</default>
        [global::System.Text.Json.Serialization.JsonPropertyName("event_type")]
        public string EventType { get; set; } = "INVITED_USER_ROLE_UPDATED";

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("invited_user_email")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required string InvitedUserEmail { get; set; }

        /// <summary>
        /// Previous membership role name. For a custom role this is an internal placeholder, and previous_org_roles carries the granted roles.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("previous_role_name")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required string PreviousRoleName { get; set; }

        /// <summary>
        /// New membership role name. For a custom role this is an internal placeholder, and new_org_roles carries the granted roles.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("new_role_name")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required string NewRoleName { get; set; }

        /// <summary>
        /// Roles the invitation granted in the organization before the change.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("previous_org_roles")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::System.Collections.Generic.IList<global::Baseten.AuditLogEventDefaultRoleV1> PreviousOrgRoles { get; set; }

        /// <summary>
        /// Roles the invitation grants in the organization after the change.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("new_org_roles")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::System.Collections.Generic.IList<global::Baseten.AuditLogEventDefaultRoleV1> NewOrgRoles { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="AuditLogEventInvitedUserRoleUpdatedV1" /> class.
        /// </summary>
        /// <param name="invitedUserEmail"></param>
        /// <param name="previousRoleName">
        /// Previous membership role name. For a custom role this is an internal placeholder, and previous_org_roles carries the granted roles.
        /// </param>
        /// <param name="newRoleName">
        /// New membership role name. For a custom role this is an internal placeholder, and new_org_roles carries the granted roles.
        /// </param>
        /// <param name="previousOrgRoles">
        /// Roles the invitation granted in the organization before the change.
        /// </param>
        /// <param name="newOrgRoles">
        /// Roles the invitation grants in the organization after the change.
        /// </param>
        /// <param name="eventType"></param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public AuditLogEventInvitedUserRoleUpdatedV1(
            string invitedUserEmail,
            string previousRoleName,
            string newRoleName,
            global::System.Collections.Generic.IList<global::Baseten.AuditLogEventDefaultRoleV1> previousOrgRoles,
            global::System.Collections.Generic.IList<global::Baseten.AuditLogEventDefaultRoleV1> newOrgRoles,
            string eventType = "INVITED_USER_ROLE_UPDATED")
        {
            this.EventType = eventType;
            this.InvitedUserEmail = invitedUserEmail ?? throw new global::System.ArgumentNullException(nameof(invitedUserEmail));
            this.PreviousRoleName = previousRoleName ?? throw new global::System.ArgumentNullException(nameof(previousRoleName));
            this.NewRoleName = newRoleName ?? throw new global::System.ArgumentNullException(nameof(newRoleName));
            this.PreviousOrgRoles = previousOrgRoles ?? throw new global::System.ArgumentNullException(nameof(previousOrgRoles));
            this.NewOrgRoles = newOrgRoles ?? throw new global::System.ArgumentNullException(nameof(newOrgRoles));
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="AuditLogEventInvitedUserRoleUpdatedV1" /> class.
        /// </summary>
        public AuditLogEventInvitedUserRoleUpdatedV1()
        {
        }

    }
}