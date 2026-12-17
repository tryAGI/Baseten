
#nullable enable

namespace Baseten
{
    /// <summary>
    ///
    /// </summary>
    public sealed partial class UpsertGridRouteFallbackRuleV1TargetDiscriminator
    {
        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("type")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::Baseten.JsonConverters.UpsertGridRouteFallbackRuleV1TargetDiscriminatorTypeJsonConverter))]
        public global::Baseten.UpsertGridRouteFallbackRuleV1TargetDiscriminatorType? Type { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="UpsertGridRouteFallbackRuleV1TargetDiscriminator" /> class.
        /// </summary>
        /// <param name="type"></param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public UpsertGridRouteFallbackRuleV1TargetDiscriminator(
            global::Baseten.UpsertGridRouteFallbackRuleV1TargetDiscriminatorType? type)
        {
            this.Type = type;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="UpsertGridRouteFallbackRuleV1TargetDiscriminator" /> class.
        /// </summary>
        public UpsertGridRouteFallbackRuleV1TargetDiscriminator()
        {
        }

    }
}