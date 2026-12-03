
#nullable enable

namespace Baseten
{
    /// <summary>
    /// Request to add a user to a team.<br/>
    /// Temporary; may be removed once fine-grained access control is available.
    /// </summary>
    public sealed partial class CreateTeamUserRequestV1
    {
        /// <summary>
        /// ID of the user to add, from `GET /v1/users`
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("user_id")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required string UserId { get; set; }

        /// <summary>
        /// Team role to give the user
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("team_role")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::Baseten.JsonConverters.TeamRoleV1JsonConverter))]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::Baseten.TeamRoleV1 TeamRole { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="CreateTeamUserRequestV1" /> class.
        /// </summary>
        /// <param name="userId">
        /// ID of the user to add, from `GET /v1/users`
        /// </param>
        /// <param name="teamRole">
        /// Team role to give the user
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public CreateTeamUserRequestV1(
            string userId,
            global::Baseten.TeamRoleV1 teamRole)
        {
            this.UserId = userId ?? throw new global::System.ArgumentNullException(nameof(userId));
            this.TeamRole = teamRole;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="CreateTeamUserRequestV1" /> class.
        /// </summary>
        public CreateTeamUserRequestV1()
        {
        }

    }
}