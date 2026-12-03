
#nullable enable

namespace Baseten
{
    /// <summary>
    /// Request to change a user's team role.<br/>
    /// Temporary; may be removed once fine-grained access control is available.
    /// </summary>
    public sealed partial class UpdateTeamUserRequestV1
    {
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
        /// Initializes a new instance of the <see cref="UpdateTeamUserRequestV1" /> class.
        /// </summary>
        /// <param name="teamRole">
        /// Team role to give the user
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public UpdateTeamUserRequestV1(
            global::Baseten.TeamRoleV1 teamRole)
        {
            this.TeamRole = teamRole;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="UpdateTeamUserRequestV1" /> class.
        /// </summary>
        public UpdateTeamUserRequestV1()
        {
        }

    }
}