
#nullable enable

namespace Baseten
{
    /// <summary>
    ///
    /// </summary>
    public sealed partial class GridConnectionConfigBedrockV1
    {
        /// <summary>
        /// Provider kind for Amazon Bedrock.
        /// </summary>
        /// <default>"BEDROCK"</default>
        [global::System.Text.Json.Serialization.JsonPropertyName("provider")]
        public string Provider { get; set; } = "BEDROCK";

        /// <summary>
        /// AWS Region of the Amazon Bedrock endpoint.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("region")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required string Region { get; set; }

        /// <summary>
        /// How the connection authenticates with Amazon Bedrock.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("auth")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::Baseten.JsonConverters.Auth2JsonConverter))]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::Baseten.Auth2 Auth { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="GridConnectionConfigBedrockV1" /> class.
        /// </summary>
        /// <param name="region">
        /// AWS Region of the Amazon Bedrock endpoint.
        /// </param>
        /// <param name="auth">
        /// How the connection authenticates with Amazon Bedrock.
        /// </param>
        /// <param name="provider">
        /// Provider kind for Amazon Bedrock.
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public GridConnectionConfigBedrockV1(
            string region,
            global::Baseten.Auth2 auth,
            string provider = "BEDROCK")
        {
            this.Provider = provider;
            this.Region = region ?? throw new global::System.ArgumentNullException(nameof(region));
            this.Auth = auth;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="GridConnectionConfigBedrockV1" /> class.
        /// </summary>
        public GridConnectionConfigBedrockV1()
        {
        }

    }
}