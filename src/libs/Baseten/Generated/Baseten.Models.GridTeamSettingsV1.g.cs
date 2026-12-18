
#nullable enable

namespace Baseten
{
    /// <summary>
    ///
    /// </summary>
    public sealed partial class GridTeamSettingsV1
    {
        /// <summary>
        /// ID of the team.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("team_id")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required string TeamId { get; set; }

        /// <summary>
        /// Name of the team.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("team_name")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required string TeamName { get; set; }

        /// <summary>
        /// Unless set by a team admin, `primary` uses the recommended Model API route. `background` uses the compatible direct team route with the lowest uncached input price, then output price, across Model APIs and external providers. Routes without both prices are skipped.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("harness_defaults")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::Baseten.GridHarnessDefaultsV1 HarnessDefaults { get; set; }

        /// <summary>
        /// Spend limits for Baseten Grid for members' spend in this team.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("spend_limit")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::Baseten.GridTeamSpendLimitSettingV1 SpendLimit { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="GridTeamSettingsV1" /> class.
        /// </summary>
        /// <param name="teamId">
        /// ID of the team.
        /// </param>
        /// <param name="teamName">
        /// Name of the team.
        /// </param>
        /// <param name="harnessDefaults">
        /// Unless set by a team admin, `primary` uses the recommended Model API route. `background` uses the compatible direct team route with the lowest uncached input price, then output price, across Model APIs and external providers. Routes without both prices are skipped.
        /// </param>
        /// <param name="spendLimit">
        /// Spend limits for Baseten Grid for members' spend in this team.
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public GridTeamSettingsV1(
            string teamId,
            string teamName,
            global::Baseten.GridHarnessDefaultsV1 harnessDefaults,
            global::Baseten.GridTeamSpendLimitSettingV1 spendLimit)
        {
            this.TeamId = teamId ?? throw new global::System.ArgumentNullException(nameof(teamId));
            this.TeamName = teamName ?? throw new global::System.ArgumentNullException(nameof(teamName));
            this.HarnessDefaults = harnessDefaults ?? throw new global::System.ArgumentNullException(nameof(harnessDefaults));
            this.SpendLimit = spendLimit ?? throw new global::System.ArgumentNullException(nameof(spendLimit));
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="GridTeamSettingsV1" /> class.
        /// </summary>
        public GridTeamSettingsV1()
        {
        }

    }
}