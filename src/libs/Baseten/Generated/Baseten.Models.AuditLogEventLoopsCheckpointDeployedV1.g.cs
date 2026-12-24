
#nullable enable

namespace Baseten
{
    /// <summary>
    /// A Loops checkpoint was deployed to a model.
    /// </summary>
    public sealed partial class AuditLogEventLoopsCheckpointDeployedV1
    {
        /// <summary>
        /// ID of the model the checkpoint was deployed to.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("model_id")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required string ModelId { get; set; }

        /// <summary>
        /// Name of that model.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("model_name")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required string ModelName { get; set; }

        /// <summary>
        /// ID of the model deployment serving the checkpoint.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("deployment_id")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required string DeploymentId { get; set; }

        /// <summary>
        /// Name of that deployment.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("deployment_name")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required string DeploymentName { get; set; }

        /// <summary>
        ///
        /// </summary>
        /// <default>"LOOPS_CHECKPOINT_DEPLOYED"</default>
        [global::System.Text.Json.Serialization.JsonPropertyName("event_type")]
        public string EventType { get; set; } = "LOOPS_CHECKPOINT_DEPLOYED";

        /// <summary>
        /// ID of the checkpoint.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("loops_checkpoint_id")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required string LoopsCheckpointId { get; set; }

        /// <summary>
        /// Name of the checkpoint.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("checkpoint_name")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required string CheckpointName { get; set; }

        /// <summary>
        /// ID of the Loops run that saved the checkpoint.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("loops_run_id")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required string LoopsRunId { get; set; }

        /// <summary>
        /// Name of the Loops run, if it has one.<br/>
        /// Default Value: openapi-json-null-sentinel-value-2BF93600-0FE4-4250-987A-E5DDB203E464
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("loops_run_name")]
        public string? LoopsRunName { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="AuditLogEventLoopsCheckpointDeployedV1" /> class.
        /// </summary>
        /// <param name="modelId">
        /// ID of the model the checkpoint was deployed to.
        /// </param>
        /// <param name="modelName">
        /// Name of that model.
        /// </param>
        /// <param name="deploymentId">
        /// ID of the model deployment serving the checkpoint.
        /// </param>
        /// <param name="deploymentName">
        /// Name of that deployment.
        /// </param>
        /// <param name="loopsCheckpointId">
        /// ID of the checkpoint.
        /// </param>
        /// <param name="checkpointName">
        /// Name of the checkpoint.
        /// </param>
        /// <param name="loopsRunId">
        /// ID of the Loops run that saved the checkpoint.
        /// </param>
        /// <param name="loopsRunName">
        /// Name of the Loops run, if it has one.<br/>
        /// Default Value: openapi-json-null-sentinel-value-2BF93600-0FE4-4250-987A-E5DDB203E464
        /// </param>
        /// <param name="eventType"></param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public AuditLogEventLoopsCheckpointDeployedV1(
            string modelId,
            string modelName,
            string deploymentId,
            string deploymentName,
            string loopsCheckpointId,
            string checkpointName,
            string loopsRunId,
            string? loopsRunName,
            string eventType = "LOOPS_CHECKPOINT_DEPLOYED")
        {
            this.ModelId = modelId ?? throw new global::System.ArgumentNullException(nameof(modelId));
            this.ModelName = modelName ?? throw new global::System.ArgumentNullException(nameof(modelName));
            this.DeploymentId = deploymentId ?? throw new global::System.ArgumentNullException(nameof(deploymentId));
            this.DeploymentName = deploymentName ?? throw new global::System.ArgumentNullException(nameof(deploymentName));
            this.EventType = eventType;
            this.LoopsCheckpointId = loopsCheckpointId ?? throw new global::System.ArgumentNullException(nameof(loopsCheckpointId));
            this.CheckpointName = checkpointName ?? throw new global::System.ArgumentNullException(nameof(checkpointName));
            this.LoopsRunId = loopsRunId ?? throw new global::System.ArgumentNullException(nameof(loopsRunId));
            this.LoopsRunName = loopsRunName;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="AuditLogEventLoopsCheckpointDeployedV1" /> class.
        /// </summary>
        public AuditLogEventLoopsCheckpointDeployedV1()
        {
        }

    }
}