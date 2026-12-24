
#nullable enable

namespace Baseten
{
    /// <summary>
    ///
    /// </summary>
    public sealed partial class GridConnectionConfigOpenAIV1AuthDiscriminator
    {
        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("method")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::Baseten.JsonConverters.GridConnectionConfigOpenAIV1AuthDiscriminatorMethodJsonConverter))]
        public global::Baseten.GridConnectionConfigOpenAIV1AuthDiscriminatorMethod? Method { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="GridConnectionConfigOpenAIV1AuthDiscriminator" /> class.
        /// </summary>
        /// <param name="method"></param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public GridConnectionConfigOpenAIV1AuthDiscriminator(
            global::Baseten.GridConnectionConfigOpenAIV1AuthDiscriminatorMethod? method)
        {
            this.Method = method;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="GridConnectionConfigOpenAIV1AuthDiscriminator" /> class.
        /// </summary>
        public GridConnectionConfigOpenAIV1AuthDiscriminator()
        {
        }

    }
}