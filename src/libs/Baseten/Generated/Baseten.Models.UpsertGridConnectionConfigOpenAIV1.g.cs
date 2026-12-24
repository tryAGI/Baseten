
#nullable enable

namespace Baseten
{
    /// <summary>
    ///
    /// </summary>
    public sealed partial class UpsertGridConnectionConfigOpenAIV1
    {
        /// <summary>
        /// Provider kind for OpenAI.
        /// </summary>
        /// <default>"OPENAI"</default>
        [global::System.Text.Json.Serialization.JsonPropertyName("provider")]
        public string Provider { get; set; } = "OPENAI";

        /// <summary>
        /// OpenAI region code for regional inference, for example `us`. Null or `all` uses global inference.<br/>
        /// Default Value: openapi-json-null-sentinel-value-2BF93600-0FE4-4250-987A-E5DDB203E464
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("region")]
        public string? Region { get; set; }

        /// <summary>
        /// How the connection authenticates with OpenAI.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("auth")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::Baseten.JsonConverters.Auth4JsonConverter))]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::Baseten.Auth4 Auth { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="UpsertGridConnectionConfigOpenAIV1" /> class.
        /// </summary>
        /// <param name="auth">
        /// How the connection authenticates with OpenAI.
        /// </param>
        /// <param name="region">
        /// OpenAI region code for regional inference, for example `us`. Null or `all` uses global inference.<br/>
        /// Default Value: openapi-json-null-sentinel-value-2BF93600-0FE4-4250-987A-E5DDB203E464
        /// </param>
        /// <param name="provider">
        /// Provider kind for OpenAI.
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public UpsertGridConnectionConfigOpenAIV1(
            global::Baseten.Auth4 auth,
            string? region,
            string provider = "OPENAI")
        {
            this.Provider = provider;
            this.Region = region;
            this.Auth = auth;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="UpsertGridConnectionConfigOpenAIV1" /> class.
        /// </summary>
        public UpsertGridConnectionConfigOpenAIV1()
        {
        }

    }
}