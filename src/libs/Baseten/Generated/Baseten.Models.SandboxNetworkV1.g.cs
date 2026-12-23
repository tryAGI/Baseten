
#nullable enable

namespace Baseten
{
    /// <summary>
    /// Network configuration for a sandbox including firewall rulesets, domain filtering, and proxy settings. Creating a sandbox with a non-empty network requires the sandbox network feature for the team; without it, creation returns 403 with details.error_code FEATURE_NOT_ENABLED.<br/>
    /// Example: {"firewall":{"rulesets":["proxy"]},"proxy":{"allowed_domains":["api.openai.com","pypi.org","files.pythonhosted.org","registry.npmjs.org"],"routing":[{"destinations":["api.openai.com"],"headers":{"Authorization":"Bearer {{SECRET:openai-key}}"},"body":{"user":"baseten-api-review-0916"},"secrets":{"openai-key":"sk-proj-demo-not-a-valid-api-key"}}]}}
    /// </summary>
    public sealed partial class SandboxNetworkV1
    {
        /// <summary>
        /// Restricts the sandbox's outbound traffic to the platform proxy. Enforced on the host, so processes that ignore the proxy settings cannot bypass it. Omitted from responses when the sandbox has only rulesets this API does not support.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("firewall")]
        public global::Baseten.SandboxFirewallConfigV1? Firewall { get; set; }

        /// <summary>
        /// Proxy configuration for routing sandbox HTTP traffic through the platform proxy with MITM inspection and per-destination header/body injection<br/>
        /// Example: {"allowed_domains":["api.openai.com","pypi.org","files.pythonhosted.org","registry.npmjs.org"],"routing":[{"destinations":["api.openai.com"],"headers":{"Authorization":"Bearer {{SECRET:openai-key}}"},"body":{"user":"baseten-api-review-0916"},"secrets":{"openai-key":"sk-proj-demo-not-a-valid-api-key"}}]}
        /// </summary>
        /// <example>{"allowed_domains":["api.openai.com","pypi.org","files.pythonhosted.org","registry.npmjs.org"],"routing":[{"destinations":["api.openai.com"],"headers":{"Authorization":"Bearer {{SECRET:openai-key}}"},"body":{"user":"baseten-api-review-0916"},"secrets":{"openai-key":"sk-proj-demo-not-a-valid-api-key"}}]}</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("proxy")]
        public global::Baseten.SandboxProxyConfigV1? Proxy { get; set; }

        /// <summary>
        /// Subnet name for the sandbox. Always default; creation refuses any value.<br/>
        /// Example: default
        /// </summary>
        /// <example>default</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("subnet")]
        public string? Subnet { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="SandboxNetworkV1" /> class.
        /// </summary>
        /// <param name="firewall">
        /// Restricts the sandbox's outbound traffic to the platform proxy. Enforced on the host, so processes that ignore the proxy settings cannot bypass it. Omitted from responses when the sandbox has only rulesets this API does not support.
        /// </param>
        /// <param name="proxy">
        /// Proxy configuration for routing sandbox HTTP traffic through the platform proxy with MITM inspection and per-destination header/body injection<br/>
        /// Example: {"allowed_domains":["api.openai.com","pypi.org","files.pythonhosted.org","registry.npmjs.org"],"routing":[{"destinations":["api.openai.com"],"headers":{"Authorization":"Bearer {{SECRET:openai-key}}"},"body":{"user":"baseten-api-review-0916"},"secrets":{"openai-key":"sk-proj-demo-not-a-valid-api-key"}}]}
        /// </param>
        /// <param name="subnet">
        /// Subnet name for the sandbox. Always default; creation refuses any value.<br/>
        /// Example: default
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public SandboxNetworkV1(
            global::Baseten.SandboxFirewallConfigV1? firewall,
            global::Baseten.SandboxProxyConfigV1? proxy,
            string? subnet)
        {
            this.Firewall = firewall;
            this.Proxy = proxy;
            this.Subnet = subnet;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="SandboxNetworkV1" /> class.
        /// </summary>
        public SandboxNetworkV1()
        {
        }

    }
}