
#nullable enable

namespace Baseten
{
    /// <summary>
    ///
    /// </summary>
    public sealed partial class UpsertGridConnectionConfigAnthropicV1
    {
        /// <summary>
        /// Provider kind for Anthropic.
        /// </summary>
        /// <default>"ANTHROPIC"</default>
        [global::System.Text.Json.Serialization.JsonPropertyName("provider")]
        public string Provider { get; set; } = "ANTHROPIC";

        /// <summary>
        /// How the connection authenticates with Anthropic.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("auth")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::Baseten.JsonConverters.Auth6JsonConverter))]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::Baseten.Auth6 Auth { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="UpsertGridConnectionConfigAnthropicV1" /> class.
        /// </summary>
        /// <param name="auth">
        /// How the connection authenticates with Anthropic.
        /// </param>
        /// <param name="provider">
        /// Provider kind for Anthropic.
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public UpsertGridConnectionConfigAnthropicV1(
            global::Baseten.Auth6 auth,
            string provider = "ANTHROPIC")
        {
            this.Provider = provider;
            this.Auth = auth;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="UpsertGridConnectionConfigAnthropicV1" /> class.
        /// </summary>
        public UpsertGridConnectionConfigAnthropicV1()
        {
        }

    }
}