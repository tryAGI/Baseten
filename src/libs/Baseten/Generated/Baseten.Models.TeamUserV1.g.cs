
#nullable enable

namespace Baseten
{
    /// <summary>
    /// A user's access to a team.
    /// </summary>
    public sealed partial class TeamUserV1
    {
        /// <summary>
        /// Unique identifier of the team
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("team_id")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required string TeamId { get; set; }

        /// <summary>
        /// Name of the team
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("team_name")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required string TeamName { get; set; }

        /// <summary>
        /// Unique identifier of the user
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("user_id")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required string UserId { get; set; }

        /// <summary>
        /// Name of the user, or their email address when they have no name
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("user_name")]
        public string? UserName { get; set; }

        /// <summary>
        /// Email address of the user
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("user_email")]
        public string? UserEmail { get; set; }

        /// <summary>
        /// Team role set through direct membership. Null when access comes only from catalog roles, a directory group or from being an organization admin. Temporary; may be removed once fine-grained access control is available.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("direct_team_role")]
        public global::Baseten.TeamRoleV1? DirectTeamRole { get; set; }

        /// <summary>
        /// Catalog roles assigned directly to this user in the team, including roles limited to specific resources or environments. To see what a role is limited to, use `GET /v1/users/{user_id}/access`.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("access_roles")]
        public global::System.Collections.Generic.IList<global::Baseten.TeamUserAccessRoleV1>? AccessRoles { get; set; }

        /// <summary>
        /// Team role that applies: the strongest of the direct team role and the user's directory groups' and assigned built-in team roles, or `ADMIN` for an organization admin. Temporary; may be removed once fine-grained access control is available.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("effective_team_role")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::Baseten.JsonConverters.TeamEffectiveRoleV1JsonConverter))]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::Baseten.TeamEffectiveRoleV1 EffectiveTeamRole { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="TeamUserV1" /> class.
        /// </summary>
        /// <param name="teamId">
        /// Unique identifier of the team
        /// </param>
        /// <param name="teamName">
        /// Name of the team
        /// </param>
        /// <param name="userId">
        /// Unique identifier of the user
        /// </param>
        /// <param name="effectiveTeamRole">
        /// Team role that applies: the strongest of the direct team role and the user's directory groups' and assigned built-in team roles, or `ADMIN` for an organization admin. Temporary; may be removed once fine-grained access control is available.
        /// </param>
        /// <param name="userName">
        /// Name of the user, or their email address when they have no name
        /// </param>
        /// <param name="userEmail">
        /// Email address of the user
        /// </param>
        /// <param name="directTeamRole">
        /// Team role set through direct membership. Null when access comes only from catalog roles, a directory group or from being an organization admin. Temporary; may be removed once fine-grained access control is available.
        /// </param>
        /// <param name="accessRoles">
        /// Catalog roles assigned directly to this user in the team, including roles limited to specific resources or environments. To see what a role is limited to, use `GET /v1/users/{user_id}/access`.
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public TeamUserV1(
            string teamId,
            string teamName,
            string userId,
            global::Baseten.TeamEffectiveRoleV1 effectiveTeamRole,
            string? userName,
            string? userEmail,
            global::Baseten.TeamRoleV1? directTeamRole,
            global::System.Collections.Generic.IList<global::Baseten.TeamUserAccessRoleV1>? accessRoles)
        {
            this.TeamId = teamId ?? throw new global::System.ArgumentNullException(nameof(teamId));
            this.TeamName = teamName ?? throw new global::System.ArgumentNullException(nameof(teamName));
            this.UserId = userId ?? throw new global::System.ArgumentNullException(nameof(userId));
            this.UserName = userName;
            this.UserEmail = userEmail;
            this.DirectTeamRole = directTeamRole;
            this.AccessRoles = accessRoles;
            this.EffectiveTeamRole = effectiveTeamRole;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="TeamUserV1" /> class.
        /// </summary>
        public TeamUserV1()
        {
        }

    }
}