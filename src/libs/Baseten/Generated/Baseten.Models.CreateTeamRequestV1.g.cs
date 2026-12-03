
#nullable enable

namespace Baseten
{
    /// <summary>
    /// Request to create a team.
    /// </summary>
    public sealed partial class CreateTeamRequestV1
    {
        /// <summary>
        /// Name of the team, unique among the organization's teams
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("name")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required string Name { get; set; }

        /// <summary>
        /// Emoji icon of the team, up to 10 characters<br/>
        /// Default Value: openapi-json-null-sentinel-value-2BF93600-0FE4-4250-987A-E5DDB203E464
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("icon")]
        public string? Icon { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="CreateTeamRequestV1" /> class.
        /// </summary>
        /// <param name="name">
        /// Name of the team, unique among the organization's teams
        /// </param>
        /// <param name="icon">
        /// Emoji icon of the team, up to 10 characters<br/>
        /// Default Value: openapi-json-null-sentinel-value-2BF93600-0FE4-4250-987A-E5DDB203E464
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public CreateTeamRequestV1(
            string name,
            string? icon)
        {
            this.Name = name ?? throw new global::System.ArgumentNullException(nameof(name));
            this.Icon = icon;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="CreateTeamRequestV1" /> class.
        /// </summary>
        public CreateTeamRequestV1()
        {
        }

    }
}