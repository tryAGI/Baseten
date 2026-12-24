
#nullable enable

namespace Baseten
{
    /// <summary>
    /// Someone signed in to a VS Code or Cursor interactive session on a training job node.<br/>
    /// Baseten records it when the node reports the sign-in, so the actor is Baseten; the person<br/>
    /// signed in through auth_provider. SSH sign-ins don't produce this event.
    /// </summary>
    public sealed partial class AuditLogEventTrainingJobInteractiveSessionStartedV1
    {
        /// <summary>
        /// ID of the training project.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("training_project_id")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required string TrainingProjectId { get; set; }

        /// <summary>
        /// Name of the training project.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("training_project_name")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required string TrainingProjectName { get; set; }

        /// <summary>
        /// ID of the training job.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("training_job_id")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required string TrainingJobId { get; set; }

        /// <summary>
        /// Name of the training job, if it has one.<br/>
        /// Default Value: openapi-json-null-sentinel-value-2BF93600-0FE4-4250-987A-E5DDB203E464
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("training_job_name")]
        public string? TrainingJobName { get; set; }

        /// <summary>
        ///
        /// </summary>
        /// <default>"TRAINING_JOB_INTERACTIVE_SESSION_STARTED"</default>
        [global::System.Text.Json.Serialization.JsonPropertyName("event_type")]
        public string EventType { get; set; } = "TRAINING_JOB_INTERACTIVE_SESSION_STARTED";

        /// <summary>
        /// ID of the interactive session.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("interactive_session_id")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required string InteractiveSessionId { get; set; }

        /// <summary>
        /// Which node of the job the session runs on, from 0.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("node_rank")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required string NodeRank { get; set; }

        /// <summary>
        /// How the session is reached.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("session_provider")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::Baseten.JsonConverters.V1InteractiveSessionProviderJsonConverter))]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::Baseten.V1InteractiveSessionProvider SessionProvider { get; set; }

        /// <summary>
        /// Where the person signed in.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("auth_provider")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::Baseten.JsonConverters.V1InteractiveSessionAuthProviderJsonConverter))]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::Baseten.V1InteractiveSessionAuthProvider AuthProvider { get; set; }

        /// <summary>
        /// When the session ends, in ISO 8601. Empty if it has no timeout.<br/>
        /// Default Value: openapi-json-null-sentinel-value-2BF93600-0FE4-4250-987A-E5DDB203E464
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("expires_at")]
        public string? ExpiresAt { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="AuditLogEventTrainingJobInteractiveSessionStartedV1" /> class.
        /// </summary>
        /// <param name="trainingProjectId">
        /// ID of the training project.
        /// </param>
        /// <param name="trainingProjectName">
        /// Name of the training project.
        /// </param>
        /// <param name="trainingJobId">
        /// ID of the training job.
        /// </param>
        /// <param name="interactiveSessionId">
        /// ID of the interactive session.
        /// </param>
        /// <param name="nodeRank">
        /// Which node of the job the session runs on, from 0.
        /// </param>
        /// <param name="sessionProvider">
        /// How the session is reached.
        /// </param>
        /// <param name="authProvider">
        /// Where the person signed in.
        /// </param>
        /// <param name="trainingJobName">
        /// Name of the training job, if it has one.<br/>
        /// Default Value: openapi-json-null-sentinel-value-2BF93600-0FE4-4250-987A-E5DDB203E464
        /// </param>
        /// <param name="expiresAt">
        /// When the session ends, in ISO 8601. Empty if it has no timeout.<br/>
        /// Default Value: openapi-json-null-sentinel-value-2BF93600-0FE4-4250-987A-E5DDB203E464
        /// </param>
        /// <param name="eventType"></param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public AuditLogEventTrainingJobInteractiveSessionStartedV1(
            string trainingProjectId,
            string trainingProjectName,
            string trainingJobId,
            string interactiveSessionId,
            string nodeRank,
            global::Baseten.V1InteractiveSessionProvider sessionProvider,
            global::Baseten.V1InteractiveSessionAuthProvider authProvider,
            string? trainingJobName,
            string? expiresAt,
            string eventType = "TRAINING_JOB_INTERACTIVE_SESSION_STARTED")
        {
            this.TrainingProjectId = trainingProjectId ?? throw new global::System.ArgumentNullException(nameof(trainingProjectId));
            this.TrainingProjectName = trainingProjectName ?? throw new global::System.ArgumentNullException(nameof(trainingProjectName));
            this.TrainingJobId = trainingJobId ?? throw new global::System.ArgumentNullException(nameof(trainingJobId));
            this.TrainingJobName = trainingJobName;
            this.EventType = eventType;
            this.InteractiveSessionId = interactiveSessionId ?? throw new global::System.ArgumentNullException(nameof(interactiveSessionId));
            this.NodeRank = nodeRank ?? throw new global::System.ArgumentNullException(nameof(nodeRank));
            this.SessionProvider = sessionProvider;
            this.AuthProvider = authProvider;
            this.ExpiresAt = expiresAt;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="AuditLogEventTrainingJobInteractiveSessionStartedV1" /> class.
        /// </summary>
        public AuditLogEventTrainingJobInteractiveSessionStartedV1()
        {
        }

    }
}