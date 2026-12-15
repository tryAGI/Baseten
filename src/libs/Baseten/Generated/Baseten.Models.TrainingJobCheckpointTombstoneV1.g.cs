
#nullable enable

namespace Baseten
{
    /// <summary>
    /// A deleted training job checkpoint.
    /// </summary>
    public sealed partial class TrainingJobCheckpointTombstoneV1
    {
        /// <summary>
        /// Unique identifier of the deleted checkpoint
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("id")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required string Id { get; set; }

        /// <summary>
        /// Unique identifier of the checkpoint's training job
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("training_job_id")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required string TrainingJobId { get; set; }

        /// <summary>
        /// Name of the checkpoint
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("checkpoint_name")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required string CheckpointName { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="TrainingJobCheckpointTombstoneV1" /> class.
        /// </summary>
        /// <param name="id">
        /// Unique identifier of the deleted checkpoint
        /// </param>
        /// <param name="trainingJobId">
        /// Unique identifier of the checkpoint's training job
        /// </param>
        /// <param name="checkpointName">
        /// Name of the checkpoint
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public TrainingJobCheckpointTombstoneV1(
            string id,
            string trainingJobId,
            string checkpointName)
        {
            this.Id = id ?? throw new global::System.ArgumentNullException(nameof(id));
            this.TrainingJobId = trainingJobId ?? throw new global::System.ArgumentNullException(nameof(trainingJobId));
            this.CheckpointName = checkpointName ?? throw new global::System.ArgumentNullException(nameof(checkpointName));
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="TrainingJobCheckpointTombstoneV1" /> class.
        /// </summary>
        public TrainingJobCheckpointTombstoneV1()
        {
        }

    }
}