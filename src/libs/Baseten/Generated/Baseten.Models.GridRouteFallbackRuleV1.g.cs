
#nullable enable

namespace Baseten
{
    /// <summary>
    ///
    /// </summary>
    public sealed partial class GridRouteFallbackRuleV1
    {
        /// <summary>
        /// Fallback waterfall, in the order it is tried. Entered when any of `conditions` is met on `target`; each failure moves to the next target until one succeeds.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("targets")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::System.Collections.Generic.IList<global::Baseten.TargetsItem> Targets { get; set; }

        /// <summary>
        /// Conditions on `target` that send a request down `targets`.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("conditions")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::System.Collections.Generic.IList<global::Baseten.ConditionsItem> Conditions { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="GridRouteFallbackRuleV1" /> class.
        /// </summary>
        /// <param name="targets">
        /// Fallback waterfall, in the order it is tried. Entered when any of `conditions` is met on `target`; each failure moves to the next target until one succeeds.
        /// </param>
        /// <param name="conditions">
        /// Conditions on `target` that send a request down `targets`.
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public GridRouteFallbackRuleV1(
            global::System.Collections.Generic.IList<global::Baseten.TargetsItem> targets,
            global::System.Collections.Generic.IList<global::Baseten.ConditionsItem> conditions)
        {
            this.Targets = targets ?? throw new global::System.ArgumentNullException(nameof(targets));
            this.Conditions = conditions ?? throw new global::System.ArgumentNullException(nameof(conditions));
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="GridRouteFallbackRuleV1" /> class.
        /// </summary>
        public GridRouteFallbackRuleV1()
        {
        }

    }
}