
#nullable enable

namespace Baseten
{
    /// <summary>
    /// A request to set the TTL new checkpoints get when saved without one, and the longest one.
    /// </summary>
    public sealed partial class SetTrainingCheckpointTtlPolicyRequestV1
    {
        /// <summary>
        /// Seconds from when a training job or Loops checkpoint is saved without a TTL until it expires and is deleted, from 3600 (1 hour) to 315360000 (10 years). Null means such checkpoints get `max_ttl_seconds`, or never expire when that's null too.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("default_ttl_seconds")]
        public int? DefaultTtlSeconds { get; set; }

        /// <summary>
        /// Longest TTL in seconds a training job or Loops checkpoint can be given, from 3600 (1 hour) to 315360000 (10 years), and no shorter than `default_ttl_seconds`. While set, a longer TTL or no TTL is refused. Null means no limit.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("max_ttl_seconds")]
        public int? MaxTtlSeconds { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="SetTrainingCheckpointTtlPolicyRequestV1" /> class.
        /// </summary>
        /// <param name="defaultTtlSeconds">
        /// Seconds from when a training job or Loops checkpoint is saved without a TTL until it expires and is deleted, from 3600 (1 hour) to 315360000 (10 years). Null means such checkpoints get `max_ttl_seconds`, or never expire when that's null too.
        /// </param>
        /// <param name="maxTtlSeconds">
        /// Longest TTL in seconds a training job or Loops checkpoint can be given, from 3600 (1 hour) to 315360000 (10 years), and no shorter than `default_ttl_seconds`. While set, a longer TTL or no TTL is refused. Null means no limit.
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public SetTrainingCheckpointTtlPolicyRequestV1(
            int? defaultTtlSeconds,
            int? maxTtlSeconds)
        {
            this.DefaultTtlSeconds = defaultTtlSeconds;
            this.MaxTtlSeconds = maxTtlSeconds;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="SetTrainingCheckpointTtlPolicyRequestV1" /> class.
        /// </summary>
        public SetTrainingCheckpointTtlPolicyRequestV1()
        {
        }

    }
}