
#nullable enable

namespace Baseten
{
    /// <summary>
    ///
    /// </summary>
    public sealed partial class UpsertGridConnectionConfigBedrockV1
    {
        /// <summary>
        /// Provider kind for Amazon Bedrock. Claude models (`anthropic.*`) use the Anthropic Messages API, and other models use the OpenAI-compatible APIs.
        /// </summary>
        /// <default>"BEDROCK"</default>
        [global::System.Text.Json.Serialization.JsonPropertyName("provider")]
        public string Provider { get; set; } = "BEDROCK";

        /// <summary>
        /// AWS Region of the Amazon Bedrock endpoint, for example `us-east-1`.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("region")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required string Region { get; set; }

        /// <summary>
        /// How the connection authenticates with Amazon Bedrock.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("auth")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::Baseten.JsonConverters.Auth5JsonConverter))]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::Baseten.Auth5 Auth { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="UpsertGridConnectionConfigBedrockV1" /> class.
        /// </summary>
        /// <param name="region">
        /// AWS Region of the Amazon Bedrock endpoint, for example `us-east-1`.
        /// </param>
        /// <param name="auth">
        /// How the connection authenticates with Amazon Bedrock.
        /// </param>
        /// <param name="provider">
        /// Provider kind for Amazon Bedrock. Claude models (`anthropic.*`) use the Anthropic Messages API, and other models use the OpenAI-compatible APIs.
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public UpsertGridConnectionConfigBedrockV1(
            string region,
            global::Baseten.Auth5 auth,
            string provider = "BEDROCK")
        {
            this.Provider = provider;
            this.Region = region ?? throw new global::System.ArgumentNullException(nameof(region));
            this.Auth = auth;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="UpsertGridConnectionConfigBedrockV1" /> class.
        /// </summary>
        public UpsertGridConnectionConfigBedrockV1()
        {
        }

    }
}