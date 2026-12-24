
#nullable enable

namespace Baseten
{
    /// <summary>
    ///
    /// </summary>
    public sealed partial class UpsertGridConnectionServiceAccountAuthV1
    {
        /// <summary>
        /// Name of an existing secret, owned by the same team, that holds the credential.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("secret_name")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required string SecretName { get; set; }

        /// <summary>
        /// The secret holds a base64-encoded Google Cloud service account JSON key.
        /// </summary>
        /// <default>"SERVICE_ACCOUNT"</default>
        [global::System.Text.Json.Serialization.JsonPropertyName("method")]
        public string Method { get; set; } = "SERVICE_ACCOUNT";

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="UpsertGridConnectionServiceAccountAuthV1" /> class.
        /// </summary>
        /// <param name="secretName">
        /// Name of an existing secret, owned by the same team, that holds the credential.
        /// </param>
        /// <param name="method">
        /// The secret holds a base64-encoded Google Cloud service account JSON key.
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public UpsertGridConnectionServiceAccountAuthV1(
            string secretName,
            string method = "SERVICE_ACCOUNT")
        {
            this.SecretName = secretName ?? throw new global::System.ArgumentNullException(nameof(secretName));
            this.Method = method;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="UpsertGridConnectionServiceAccountAuthV1" /> class.
        /// </summary>
        public UpsertGridConnectionServiceAccountAuthV1()
        {
        }

        /// <summary>
        /// Creates a new <see cref="UpsertGridConnectionServiceAccountAuthV1"/> from its single non-const required field,
        /// hardcoding any const discriminator fields.
        /// </summary>
        public static UpsertGridConnectionServiceAccountAuthV1 FromSecretName(string secretName)
        {
            return new UpsertGridConnectionServiceAccountAuthV1
            {
                SecretName = secretName,
            };
        }

    }
}