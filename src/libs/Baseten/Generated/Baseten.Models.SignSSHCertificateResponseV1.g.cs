
#nullable enable

namespace Baseten
{
    /// <summary>
    /// Response containing a signed SSH certificate for proxy authentication.
    /// </summary>
    public sealed partial class SignSSHCertificateResponseV1
    {
        /// <summary>
        /// The signed SSH certificate in OpenSSH format.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("ssh_certificate")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required string SshCertificate { get; set; }

        /// <summary>
        /// Signed JWT (ES256) for SSH proxy authorization.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("jwt")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required string Jwt { get; set; }

        /// <summary>
        /// Address of the SSH proxy to connect to (host:port).
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("proxy_address")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required string ProxyAddress { get; set; }

        /// <summary>
        /// When the certificate expires, in ISO 8601 format.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("ssh_cert_expires_at")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::System.DateTime SshCertExpiresAt { get; set; }

        /// <summary>
        /// The ed25519 host public key most recently reported by the replica's pod, in 'ssh-ed25519 &lt;base64&gt;' form. Null when no key has been recorded for that replica yet, and always null for inference deployments. It changes when the pod is recreated. Clients should pin it for the connection and treat null or a mismatch as a failure, not as permission to connect unverified. After pod replacement, the previous key may be returned until the new pod successfully reports its key. On mismatch, request a new certificate and retry with the newly returned key. The replica offers only this ed25519 host key.<br/>
        /// Default Value: openapi-json-null-sentinel-value-2BF93600-0FE4-4250-987A-E5DDB203E464
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("ssh_host_public_key")]
        public string? SshHostPublicKey { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="SignSSHCertificateResponseV1" /> class.
        /// </summary>
        /// <param name="sshCertificate">
        /// The signed SSH certificate in OpenSSH format.
        /// </param>
        /// <param name="jwt">
        /// Signed JWT (ES256) for SSH proxy authorization.
        /// </param>
        /// <param name="proxyAddress">
        /// Address of the SSH proxy to connect to (host:port).
        /// </param>
        /// <param name="sshCertExpiresAt">
        /// When the certificate expires, in ISO 8601 format.
        /// </param>
        /// <param name="sshHostPublicKey">
        /// The ed25519 host public key most recently reported by the replica's pod, in 'ssh-ed25519 &lt;base64&gt;' form. Null when no key has been recorded for that replica yet, and always null for inference deployments. It changes when the pod is recreated. Clients should pin it for the connection and treat null or a mismatch as a failure, not as permission to connect unverified. After pod replacement, the previous key may be returned until the new pod successfully reports its key. On mismatch, request a new certificate and retry with the newly returned key. The replica offers only this ed25519 host key.<br/>
        /// Default Value: openapi-json-null-sentinel-value-2BF93600-0FE4-4250-987A-E5DDB203E464
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public SignSSHCertificateResponseV1(
            string sshCertificate,
            string jwt,
            string proxyAddress,
            global::System.DateTime sshCertExpiresAt,
            string? sshHostPublicKey)
        {
            this.SshCertificate = sshCertificate ?? throw new global::System.ArgumentNullException(nameof(sshCertificate));
            this.Jwt = jwt ?? throw new global::System.ArgumentNullException(nameof(jwt));
            this.ProxyAddress = proxyAddress ?? throw new global::System.ArgumentNullException(nameof(proxyAddress));
            this.SshCertExpiresAt = sshCertExpiresAt;
            this.SshHostPublicKey = sshHostPublicKey;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="SignSSHCertificateResponseV1" /> class.
        /// </summary>
        public SignSSHCertificateResponseV1()
        {
        }

    }
}