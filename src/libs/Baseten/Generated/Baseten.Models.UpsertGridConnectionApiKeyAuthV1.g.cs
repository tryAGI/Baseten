
#nullable enable

namespace Baseten
{
    /// <summary>
    ///
    /// </summary>
    public sealed partial class UpsertGridConnectionApiKeyAuthV1
    {
        /// <summary>
        /// Name of an existing secret, owned by the same team, that holds the credential.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("secret_name")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required string SecretName { get; set; }

        /// <summary>
        /// The secret holds a provider API key.
        /// </summary>
        /// <default>"API_KEY"</default>
        [global::System.Text.Json.Serialization.JsonPropertyName("method")]
        public string Method { get; set; } = "API_KEY";

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="UpsertGridConnectionApiKeyAuthV1" /> class.
        /// </summary>
        /// <param name="secretName">
        /// Name of an existing secret, owned by the same team, that holds the credential.
        /// </param>
        /// <param name="method">
        /// The secret holds a provider API key.
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public UpsertGridConnectionApiKeyAuthV1(
            string secretName,
            string method = "API_KEY")
        {
            this.SecretName = secretName ?? throw new global::System.ArgumentNullException(nameof(secretName));
            this.Method = method;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="UpsertGridConnectionApiKeyAuthV1" /> class.
        /// </summary>
        public UpsertGridConnectionApiKeyAuthV1()
        {
        }

        /// <summary>
        /// Creates a new <see cref="UpsertGridConnectionApiKeyAuthV1"/> from its single non-const required field,
        /// hardcoding any const discriminator fields.
        /// </summary>
        public static UpsertGridConnectionApiKeyAuthV1 FromSecretName(string secretName)
        {
            return new UpsertGridConnectionApiKeyAuthV1
            {
                SecretName = secretName,
            };
        }

    }
}