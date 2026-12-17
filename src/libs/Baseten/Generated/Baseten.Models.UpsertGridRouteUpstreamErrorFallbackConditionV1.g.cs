
#nullable enable

namespace Baseten
{
    /// <summary>
    ///
    /// </summary>
    public sealed partial class UpsertGridRouteUpstreamErrorFallbackConditionV1
    {
        /// <summary>
        /// Met by an upstream status of 400 or above.
        /// </summary>
        /// <default>"UPSTREAM_ERROR"</default>
        [global::System.Text.Json.Serialization.JsonPropertyName("type")]
        public string Type { get; set; } = "UPSTREAM_ERROR";

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="UpsertGridRouteUpstreamErrorFallbackConditionV1" /> class.
        /// </summary>
        /// <param name="type">
        /// Met by an upstream status of 400 or above.
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public UpsertGridRouteUpstreamErrorFallbackConditionV1(
            string type = "UPSTREAM_ERROR")
        {
            this.Type = type;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="UpsertGridRouteUpstreamErrorFallbackConditionV1" /> class.
        /// </summary>
        public UpsertGridRouteUpstreamErrorFallbackConditionV1()
        {
        }

    }
}