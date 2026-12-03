
#nullable enable

namespace Baseten
{
    /// <summary>
    /// Request to update a team. Only the fields sent change.
    /// </summary>
    public sealed partial class UpdateTeamRequestV1
    {
        /// <summary>
        /// Name of the team, unique among the organization's teams<br/>
        /// Default Value: openapi-json-null-sentinel-value-2BF93600-0FE4-4250-987A-E5DDB203E464
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("name")]
        public string? Name { get; set; }

        /// <summary>
        /// Emoji icon of the team, up to 10 characters; null clears it<br/>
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
        /// Initializes a new instance of the <see cref="UpdateTeamRequestV1" /> class.
        /// </summary>
        /// <param name="name">
        /// Name of the team, unique among the organization's teams<br/>
        /// Default Value: openapi-json-null-sentinel-value-2BF93600-0FE4-4250-987A-E5DDB203E464
        /// </param>
        /// <param name="icon">
        /// Emoji icon of the team, up to 10 characters; null clears it<br/>
        /// Default Value: openapi-json-null-sentinel-value-2BF93600-0FE4-4250-987A-E5DDB203E464
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public UpdateTeamRequestV1(
            string? name,
            string? icon)
        {
            this.Name = name;
            this.Icon = icon;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="UpdateTeamRequestV1" /> class.
        /// </summary>
        public UpdateTeamRequestV1()
        {
        }

    }
}