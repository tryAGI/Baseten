
#nullable enable

namespace Baseten
{
    /// <summary>
    /// A deleted team.
    /// </summary>
    public sealed partial class TeamTombstoneV1
    {
        /// <summary>
        /// Unique identifier of the deleted team
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("id")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required string Id { get; set; }

        /// <summary>
        /// Name of the deleted team
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("name")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required string Name { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="TeamTombstoneV1" /> class.
        /// </summary>
        /// <param name="id">
        /// Unique identifier of the deleted team
        /// </param>
        /// <param name="name">
        /// Name of the deleted team
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public TeamTombstoneV1(
            string id,
            string name)
        {
            this.Id = id ?? throw new global::System.ArgumentNullException(nameof(id));
            this.Name = name ?? throw new global::System.ArgumentNullException(nameof(name));
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="TeamTombstoneV1" /> class.
        /// </summary>
        public TeamTombstoneV1()
        {
        }

    }
}