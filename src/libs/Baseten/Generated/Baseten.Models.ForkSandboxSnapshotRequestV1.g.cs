
#nullable enable

namespace Baseten
{
    /// <summary>
    /// The new sandbox a snapshot fork creates. Everything not listed here comes from the snapshot.<br/>
    /// Example: {"name":"api-review-forked","labels":{"env":"staging"}}
    /// </summary>
    public sealed partial class ForkSandboxSnapshotRequestV1
    {
        /// <summary>
        /// Unique name of the new sandbox. Names belonging to failed or terminated sandboxes can be reused; an active sandbox reserves its name.<br/>
        /// Example: api-review-forked
        /// </summary>
        /// <example>api-review-forked</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("name")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required string Name { get; set; }

        /// <summary>
        /// Environment variables added on top of the snapshot sandbox's. A variable it already has takes this value; every other one is kept.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("envs")]
        public global::System.Collections.Generic.IList<global::Baseten.SandboxEnvV1>? Envs { get; set; }

        /// <summary>
        /// Labels of the new sandbox. The snapshot sandbox's labels are not copied.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("labels")]
        public global::System.Collections.Generic.Dictionary<string, string>? Labels { get; set; }

        /// <summary>
        /// Lifecycle of the new sandbox. When omitted, the new sandbox keeps the lifecycle of the snapshot's sandbox while that sandbox exists, and the default lifecycle otherwise.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("lifecycle")]
        public global::Baseten.SandboxLifecycleV1? Lifecycle { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="ForkSandboxSnapshotRequestV1" /> class.
        /// </summary>
        /// <param name="name">
        /// Unique name of the new sandbox. Names belonging to failed or terminated sandboxes can be reused; an active sandbox reserves its name.<br/>
        /// Example: api-review-forked
        /// </param>
        /// <param name="envs">
        /// Environment variables added on top of the snapshot sandbox's. A variable it already has takes this value; every other one is kept.
        /// </param>
        /// <param name="labels">
        /// Labels of the new sandbox. The snapshot sandbox's labels are not copied.
        /// </param>
        /// <param name="lifecycle">
        /// Lifecycle of the new sandbox. When omitted, the new sandbox keeps the lifecycle of the snapshot's sandbox while that sandbox exists, and the default lifecycle otherwise.
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public ForkSandboxSnapshotRequestV1(
            string name,
            global::System.Collections.Generic.IList<global::Baseten.SandboxEnvV1>? envs,
            global::System.Collections.Generic.Dictionary<string, string>? labels,
            global::Baseten.SandboxLifecycleV1? lifecycle)
        {
            this.Name = name ?? throw new global::System.ArgumentNullException(nameof(name));
            this.Envs = envs;
            this.Labels = labels;
            this.Lifecycle = lifecycle;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="ForkSandboxSnapshotRequestV1" /> class.
        /// </summary>
        public ForkSandboxSnapshotRequestV1()
        {
        }

    }
}