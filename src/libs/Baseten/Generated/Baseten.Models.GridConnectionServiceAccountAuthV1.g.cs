
#nullable enable

namespace Baseten
{
    /// <summary>
    ///
    /// </summary>
    public sealed partial class GridConnectionServiceAccountAuthV1
    {
        /// <summary>
        /// Identifier of the team secret holding the credential.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("secret_id")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required string SecretId { get; set; }

        /// <summary>
        /// Name of the team secret holding the credential.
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
        /// Initializes a new instance of the <see cref="GridConnectionServiceAccountAuthV1" /> class.
        /// </summary>
        /// <param name="secretId">
        /// Identifier of the team secret holding the credential.
        /// </param>
        /// <param name="secretName">
        /// Name of the team secret holding the credential.
        /// </param>
        /// <param name="method">
        /// The secret holds a base64-encoded Google Cloud service account JSON key.
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public GridConnectionServiceAccountAuthV1(
            string secretId,
            string secretName,
            string method = "SERVICE_ACCOUNT")
        {
            this.SecretId = secretId ?? throw new global::System.ArgumentNullException(nameof(secretId));
            this.SecretName = secretName ?? throw new global::System.ArgumentNullException(nameof(secretName));
            this.Method = method;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="GridConnectionServiceAccountAuthV1" /> class.
        /// </summary>
        public GridConnectionServiceAccountAuthV1()
        {
        }

    }
}