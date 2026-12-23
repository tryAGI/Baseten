
#nullable enable

namespace Baseten
{
    /// <summary>
    /// Example: proxy
    /// </summary>
    public enum SandboxFirewallConfigV1Ruleset
    {
        /// <summary>
        ///
        /// </summary>
        Default,
        /// <summary>
        ///
        /// </summary>
        Proxy,
    }

    /// <summary>
    /// Enum extensions to do fast conversions without the reflection.
    /// </summary>
    public static class SandboxFirewallConfigV1RulesetExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this SandboxFirewallConfigV1Ruleset value)
        {
            return value switch
            {
                SandboxFirewallConfigV1Ruleset.Default => "default",
                SandboxFirewallConfigV1Ruleset.Proxy => "proxy",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static SandboxFirewallConfigV1Ruleset? ToEnum(string value)
        {
            return value switch
            {
                "default" => SandboxFirewallConfigV1Ruleset.Default,
                "proxy" => SandboxFirewallConfigV1Ruleset.Proxy,
                _ => null,
            };
        }
    }
}