
#nullable enable

namespace Baseten
{
    /// <summary>
    /// Firewall rulesets applied to the sandbox's outbound traffic<br/>
    /// Example: {"rulesets":["proxy"]}
    /// </summary>
    public sealed partial class SandboxFirewallConfigV1
    {
        /// <summary>
        /// Rulesets to apply. default applies no restriction; proxy allows outbound traffic only to the platform proxy (plus DNS and the platform's own traffic) and requires proxy settings.<br/>
        /// Example: [proxy]
        /// </summary>
        /// <example>[proxy]</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("rulesets")]
        public global::System.Collections.Generic.IList<global::Baseten.SandboxFirewallConfigV1Ruleset>? Rulesets { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="SandboxFirewallConfigV1" /> class.
        /// </summary>
        /// <param name="rulesets">
        /// Rulesets to apply. default applies no restriction; proxy allows outbound traffic only to the platform proxy (plus DNS and the platform's own traffic) and requires proxy settings.<br/>
        /// Example: [proxy]
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public SandboxFirewallConfigV1(
            global::System.Collections.Generic.IList<global::Baseten.SandboxFirewallConfigV1Ruleset>? rulesets)
        {
            this.Rulesets = rulesets;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="SandboxFirewallConfigV1" /> class.
        /// </summary>
        public SandboxFirewallConfigV1()
        {
        }

    }
}