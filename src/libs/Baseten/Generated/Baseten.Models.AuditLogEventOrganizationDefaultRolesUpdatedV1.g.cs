
#nullable enable

namespace Baseten
{
    /// <summary>
    /// An administrator changed the roles new members start with.
    /// </summary>
    public sealed partial class AuditLogEventOrganizationDefaultRolesUpdatedV1
    {
        /// <summary>
        ///
        /// </summary>
        /// <default>"ORGANIZATION_DEFAULT_ROLES_UPDATED"</default>
        [global::System.Text.Json.Serialization.JsonPropertyName("event_type")]
        public string EventType { get; set; } = "ORGANIZATION_DEFAULT_ROLES_UPDATED";

        /// <summary>
        /// ID of the organization.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("organization_id")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required string OrganizationId { get; set; }

        /// <summary>
        /// Organization roles new members started with before the change.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("previous_organization_roles")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::System.Collections.Generic.IList<global::Baseten.AuditLogEventDefaultRoleV1> PreviousOrganizationRoles { get; set; }

        /// <summary>
        /// Organization roles new members start with.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("new_organization_roles")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::System.Collections.Generic.IList<global::Baseten.AuditLogEventDefaultRoleV1> NewOrganizationRoles { get; set; }

        /// <summary>
        /// Roles new members started with in the default team before the change.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("previous_team_roles")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::System.Collections.Generic.IList<global::Baseten.AuditLogEventDefaultRoleV1> PreviousTeamRoles { get; set; }

        /// <summary>
        /// Roles new members start with in the default team.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("new_team_roles")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::System.Collections.Generic.IList<global::Baseten.AuditLogEventDefaultRoleV1> NewTeamRoles { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="AuditLogEventOrganizationDefaultRolesUpdatedV1" /> class.
        /// </summary>
        /// <param name="organizationId">
        /// ID of the organization.
        /// </param>
        /// <param name="previousOrganizationRoles">
        /// Organization roles new members started with before the change.
        /// </param>
        /// <param name="newOrganizationRoles">
        /// Organization roles new members start with.
        /// </param>
        /// <param name="previousTeamRoles">
        /// Roles new members started with in the default team before the change.
        /// </param>
        /// <param name="newTeamRoles">
        /// Roles new members start with in the default team.
        /// </param>
        /// <param name="eventType"></param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public AuditLogEventOrganizationDefaultRolesUpdatedV1(
            string organizationId,
            global::System.Collections.Generic.IList<global::Baseten.AuditLogEventDefaultRoleV1> previousOrganizationRoles,
            global::System.Collections.Generic.IList<global::Baseten.AuditLogEventDefaultRoleV1> newOrganizationRoles,
            global::System.Collections.Generic.IList<global::Baseten.AuditLogEventDefaultRoleV1> previousTeamRoles,
            global::System.Collections.Generic.IList<global::Baseten.AuditLogEventDefaultRoleV1> newTeamRoles,
            string eventType = "ORGANIZATION_DEFAULT_ROLES_UPDATED")
        {
            this.EventType = eventType;
            this.OrganizationId = organizationId ?? throw new global::System.ArgumentNullException(nameof(organizationId));
            this.PreviousOrganizationRoles = previousOrganizationRoles ?? throw new global::System.ArgumentNullException(nameof(previousOrganizationRoles));
            this.NewOrganizationRoles = newOrganizationRoles ?? throw new global::System.ArgumentNullException(nameof(newOrganizationRoles));
            this.PreviousTeamRoles = previousTeamRoles ?? throw new global::System.ArgumentNullException(nameof(previousTeamRoles));
            this.NewTeamRoles = newTeamRoles ?? throw new global::System.ArgumentNullException(nameof(newTeamRoles));
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="AuditLogEventOrganizationDefaultRolesUpdatedV1" /> class.
        /// </summary>
        public AuditLogEventOrganizationDefaultRolesUpdatedV1()
        {
        }

    }
}