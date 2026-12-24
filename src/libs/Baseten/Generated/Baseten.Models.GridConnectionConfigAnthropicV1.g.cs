
#nullable enable

namespace Baseten
{
    /// <summary>
    ///
    /// </summary>
    public sealed partial class GridConnectionConfigAnthropicV1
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
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::Baseten.JsonConverters.Auth3JsonConverter))]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::Baseten.Auth3 Auth { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="GridConnectionConfigAnthropicV1" /> class.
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
        public GridConnectionConfigAnthropicV1(
            global::Baseten.Auth3 auth,
            string provider = "ANTHROPIC")
        {
            this.Provider = provider;
            this.Auth = auth;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="GridConnectionConfigAnthropicV1" /> class.
        /// </summary>
        public GridConnectionConfigAnthropicV1()
        {
        }

    }
}