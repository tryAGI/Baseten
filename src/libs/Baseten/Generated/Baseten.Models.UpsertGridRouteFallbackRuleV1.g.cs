
#nullable enable

namespace Baseten
{
    /// <summary>
    ///
    /// </summary>
    public sealed partial class UpsertGridRouteFallbackRuleV1
    {
        /// <summary>
        /// Fallback waterfall, in the order it is tried. Entered when any of `conditions` is met on `target`; each failure moves to the next target until one succeeds, and the primary error is returned if all fail. At least one, with no target listed twice. Each needs known API formats and, unless the route is INTELLIGENT, must share an API format with `target`. INTELLIGENT targets are not supported as fallback targets.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("targets")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::System.Collections.Generic.IList<global::Baseten.TargetsItem2> Targets { get; set; }

        /// <summary>
        /// Conditions on `target` that send a request down `targets`. At least one, with no condition type listed twice.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("conditions")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::System.Collections.Generic.IList<global::Baseten.ConditionsItem2> Conditions { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="UpsertGridRouteFallbackRuleV1" /> class.
        /// </summary>
        /// <param name="targets">
        /// Fallback waterfall, in the order it is tried. Entered when any of `conditions` is met on `target`; each failure moves to the next target until one succeeds, and the primary error is returned if all fail. At least one, with no target listed twice. Each needs known API formats and, unless the route is INTELLIGENT, must share an API format with `target`. INTELLIGENT targets are not supported as fallback targets.
        /// </param>
        /// <param name="conditions">
        /// Conditions on `target` that send a request down `targets`. At least one, with no condition type listed twice.
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public UpsertGridRouteFallbackRuleV1(
            global::System.Collections.Generic.IList<global::Baseten.TargetsItem2> targets,
            global::System.Collections.Generic.IList<global::Baseten.ConditionsItem2> conditions)
        {
            this.Targets = targets ?? throw new global::System.ArgumentNullException(nameof(targets));
            this.Conditions = conditions ?? throw new global::System.ArgumentNullException(nameof(conditions));
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="UpsertGridRouteFallbackRuleV1" /> class.
        /// </summary>
        public UpsertGridRouteFallbackRuleV1()
        {
        }

    }
}