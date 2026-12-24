
#nullable enable

namespace Baseten
{
    /// <summary>
    /// A deployment that imports a secret.
    /// </summary>
    public sealed partial class SecretDeploymentUsageV1
    {
        /// <summary>
        /// Whether this workload is building or running now.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("active")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required bool Active { get; set; }

        /// <summary>
        /// Last time this workload built or ran with the secret, in ISO 8601 format. The current time while it is building or running. Null when no usage is recorded.<br/>
        /// Default Value: openapi-json-null-sentinel-value-2BF93600-0FE4-4250-987A-E5DDB203E464
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("last_active_at")]
        public global::System.DateTime? LastActiveAt { get; set; }

        /// <summary>
        ///
        /// </summary>
        /// <default>"DEPLOYMENT"</default>
        [global::System.Text.Json.Serialization.JsonPropertyName("workload_type")]
        public string WorkloadType { get; set; } = "DEPLOYMENT";

        /// <summary>
        /// A deployment and its parent model.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("deployment")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::Baseten.SecretDeploymentV1 Deployment { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="SecretDeploymentUsageV1" /> class.
        /// </summary>
        /// <param name="active">
        /// Whether this workload is building or running now.
        /// </param>
        /// <param name="deployment">
        /// A deployment and its parent model.
        /// </param>
        /// <param name="lastActiveAt">
        /// Last time this workload built or ran with the secret, in ISO 8601 format. The current time while it is building or running. Null when no usage is recorded.<br/>
        /// Default Value: openapi-json-null-sentinel-value-2BF93600-0FE4-4250-987A-E5DDB203E464
        /// </param>
        /// <param name="workloadType"></param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public SecretDeploymentUsageV1(
            bool active,
            global::Baseten.SecretDeploymentV1 deployment,
            global::System.DateTime? lastActiveAt,
            string workloadType = "DEPLOYMENT")
        {
            this.Active = active;
            this.LastActiveAt = lastActiveAt;
            this.WorkloadType = workloadType;
            this.Deployment = deployment ?? throw new global::System.ArgumentNullException(nameof(deployment));
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="SecretDeploymentUsageV1" /> class.
        /// </summary>
        public SecretDeploymentUsageV1()
        {
        }

    }
}