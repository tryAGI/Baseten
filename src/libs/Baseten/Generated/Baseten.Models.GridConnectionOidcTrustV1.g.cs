
#nullable enable

namespace Baseten
{
    /// <summary>
    /// The claims in the tokens Baseten sends, which the provider has to be set up to trust.
    /// </summary>
    public sealed partial class GridConnectionOidcTrustV1
    {
        /// <summary>
        /// Issuer URL of Baseten's OpenID Connect tokens.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("issuer")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required string Issuer { get; set; }

        /// <summary>
        /// Audience of the tokens.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("audience")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required string Audience { get; set; }

        /// <summary>
        /// Subject of the tokens. Match it exactly in the provider's trust settings.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("subject")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required string Subject { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="GridConnectionOidcTrustV1" /> class.
        /// </summary>
        /// <param name="issuer">
        /// Issuer URL of Baseten's OpenID Connect tokens.
        /// </param>
        /// <param name="audience">
        /// Audience of the tokens.
        /// </param>
        /// <param name="subject">
        /// Subject of the tokens. Match it exactly in the provider's trust settings.
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public GridConnectionOidcTrustV1(
            string issuer,
            string audience,
            string subject)
        {
            this.Issuer = issuer ?? throw new global::System.ArgumentNullException(nameof(issuer));
            this.Audience = audience ?? throw new global::System.ArgumentNullException(nameof(audience));
            this.Subject = subject ?? throw new global::System.ArgumentNullException(nameof(subject));
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="GridConnectionOidcTrustV1" /> class.
        /// </summary>
        public GridConnectionOidcTrustV1()
        {
        }

    }
}