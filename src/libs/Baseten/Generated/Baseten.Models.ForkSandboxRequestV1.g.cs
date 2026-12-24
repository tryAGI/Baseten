
#nullable enable

namespace Baseten
{
    /// <summary>
    /// The new sandbox a fork creates. Everything not listed here is copied from the source sandbox.<br/>
    /// Example: {"name":"baseten-api-review-0916-fork","envs":[{"name":"NODE_ENV","secret":false,"value":"staging"}],"labels":{"env":"staging","project":"api-review"},"lifecycle":{"expiration_policies":[{"action":"DELETE","type":"TTL_IDLE","value":"1h"}]}}
    /// </summary>
    public sealed partial class ForkSandboxRequestV1
    {
        /// <summary>
        /// Unique name of the new sandbox. Must differ from the source sandbox's name. Names belonging to failed or terminated sandboxes can be reused; an active sandbox reserves its name.<br/>
        /// Example: baseten-api-review-0916-fork
        /// </summary>
        /// <example>baseten-api-review-0916-fork</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("name")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required string Name { get; set; }

        /// <summary>
        /// Environment variables added on top of the source's. A variable the source already has takes this value in the fork; every other variable of the source is kept.<br/>
        /// Example: [{"name":"NODE_ENV","secret":false,"value":"staging"}]
        /// </summary>
        /// <example>[{"name":"NODE_ENV","secret":false,"value":"staging"}]</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("envs")]
        public global::System.Collections.Generic.IList<global::Baseten.SandboxEnvV1>? Envs { get; set; }

        /// <summary>
        /// Labels of the new sandbox. The source's labels are not copied.<br/>
        /// Example: {"env":"staging","project":"api-review"}
        /// </summary>
        /// <example>{"env":"staging","project":"api-review"}</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("labels")]
        public global::System.Collections.Generic.Dictionary<string, string>? Labels { get; set; }

        /// <summary>
        /// Lifecycle of the new sandbox, replacing the source's. When omitted, the fork keeps the source's lifecycle.<br/>
        /// Example: {"expiration_policies":[{"action":"DELETE","type":"TTL_IDLE","value":"1h"}]}
        /// </summary>
        /// <example>{"expiration_policies":[{"action":"DELETE","type":"TTL_IDLE","value":"1h"}]}</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("lifecycle")]
        public global::Baseten.SandboxLifecycleV1? Lifecycle { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="ForkSandboxRequestV1" /> class.
        /// </summary>
        /// <param name="name">
        /// Unique name of the new sandbox. Must differ from the source sandbox's name. Names belonging to failed or terminated sandboxes can be reused; an active sandbox reserves its name.<br/>
        /// Example: baseten-api-review-0916-fork
        /// </param>
        /// <param name="envs">
        /// Environment variables added on top of the source's. A variable the source already has takes this value in the fork; every other variable of the source is kept.<br/>
        /// Example: [{"name":"NODE_ENV","secret":false,"value":"staging"}]
        /// </param>
        /// <param name="labels">
        /// Labels of the new sandbox. The source's labels are not copied.<br/>
        /// Example: {"env":"staging","project":"api-review"}
        /// </param>
        /// <param name="lifecycle">
        /// Lifecycle of the new sandbox, replacing the source's. When omitted, the fork keeps the source's lifecycle.<br/>
        /// Example: {"expiration_policies":[{"action":"DELETE","type":"TTL_IDLE","value":"1h"}]}
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public ForkSandboxRequestV1(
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
        /// Initializes a new instance of the <see cref="ForkSandboxRequestV1" /> class.
        /// </summary>
        public ForkSandboxRequestV1()
        {
        }

    }
}