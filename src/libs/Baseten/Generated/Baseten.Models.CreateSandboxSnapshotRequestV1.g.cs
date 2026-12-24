
#nullable enable

namespace Baseten
{
    /// <summary>
    /// The snapshot to capture. Every field is optional.<br/>
    /// Example: {"name":"before-migration"}
    /// </summary>
    public sealed partial class CreateSandboxSnapshotRequestV1
    {
        /// <summary>
        /// Name of the snapshot, unique among the snapshots of the sandbox. Lowercase letters, digits and hyphens, starting and ending with a letter or digit, at most 63 characters. Defaults to the snapshot's id.<br/>
        /// Example: before-migration
        /// </summary>
        /// <example>before-migration</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("name")]
        public string? Name { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="CreateSandboxSnapshotRequestV1" /> class.
        /// </summary>
        /// <param name="name">
        /// Name of the snapshot, unique among the snapshots of the sandbox. Lowercase letters, digits and hyphens, starting and ending with a letter or digit, at most 63 characters. Defaults to the snapshot's id.<br/>
        /// Example: before-migration
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public CreateSandboxSnapshotRequestV1(
            string? name)
        {
            this.Name = name;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="CreateSandboxSnapshotRequestV1" /> class.
        /// </summary>
        public CreateSandboxSnapshotRequestV1()
        {
        }

    }
}