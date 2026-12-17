
#nullable enable

namespace Baseten
{
    /// <summary>
    ///
    /// </summary>
    public sealed partial class GridRouteFallbacksV1
    {
        /// <summary>
        /// Fallback rules for the route. At most one rule is supported today. Empty when the route has no fallback rules.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("rules")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::System.Collections.Generic.IList<global::Baseten.GridRouteFallbackRuleV1> Rules { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="GridRouteFallbacksV1" /> class.
        /// </summary>
        /// <param name="rules">
        /// Fallback rules for the route. At most one rule is supported today. Empty when the route has no fallback rules.
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public GridRouteFallbacksV1(
            global::System.Collections.Generic.IList<global::Baseten.GridRouteFallbackRuleV1> rules)
        {
            this.Rules = rules ?? throw new global::System.ArgumentNullException(nameof(rules));
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="GridRouteFallbacksV1" /> class.
        /// </summary>
        public GridRouteFallbacksV1()
        {
        }

    }
}