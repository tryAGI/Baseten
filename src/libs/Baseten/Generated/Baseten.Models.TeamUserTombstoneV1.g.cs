
#nullable enable

namespace Baseten
{
    /// <summary>
    /// A user removed from a team.
    /// </summary>
    public sealed partial class TeamUserTombstoneV1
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
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="TeamUserTombstoneV1" /> class.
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
        /// <param name="userName">
        /// Name of the user, or their email address when they have no name
        /// </param>
        /// <param name="userEmail">
        /// Email address of the user
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public TeamUserTombstoneV1(
            string teamId,
            string teamName,
            string userId,
            string? userName,
            string? userEmail)
        {
            this.TeamId = teamId ?? throw new global::System.ArgumentNullException(nameof(teamId));
            this.TeamName = teamName ?? throw new global::System.ArgumentNullException(nameof(teamName));
            this.UserId = userId ?? throw new global::System.ArgumentNullException(nameof(userId));
            this.UserName = userName;
            this.UserEmail = userEmail;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="TeamUserTombstoneV1" /> class.
        /// </summary>
        public TeamUserTombstoneV1()
        {
        }

    }
}