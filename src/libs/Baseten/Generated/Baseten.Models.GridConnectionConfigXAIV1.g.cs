
#nullable enable

namespace Baseten
{
    /// <summary>
    ///
    /// </summary>
    public sealed partial class GridConnectionConfigXAIV1
    {
        /// <summary>
        /// Provider kind for xAI.
        /// </summary>
        /// <default>"XAI"</default>
        [global::System.Text.Json.Serialization.JsonPropertyName("provider")]
        public string Provider { get; set; } = "XAI";

        /// <summary>
        /// How the connection authenticates with xAI.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("auth")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::Baseten.GridConnectionApiKeyAuthV1 Auth { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="GridConnectionConfigXAIV1" /> class.
        /// </summary>
        /// <param name="auth">
        /// How the connection authenticates with xAI.
        /// </param>
        /// <param name="provider">
        /// Provider kind for xAI.
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public GridConnectionConfigXAIV1(
            global::Baseten.GridConnectionApiKeyAuthV1 auth,
            string provider = "XAI")
        {
            this.Provider = provider;
            this.Auth = auth ?? throw new global::System.ArgumentNullException(nameof(auth));
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="GridConnectionConfigXAIV1" /> class.
        /// </summary>
        public GridConnectionConfigXAIV1()
        {
        }

        /// <summary>
        /// Creates a new <see cref="GridConnectionConfigXAIV1"/> from its single non-const required field,
        /// hardcoding any const discriminator fields.
        /// </summary>
        public static GridConnectionConfigXAIV1 FromAuth(global::Baseten.GridConnectionApiKeyAuthV1 auth)
        {
            return new GridConnectionConfigXAIV1
            {
                Auth = auth,
            };
        }

    }
}