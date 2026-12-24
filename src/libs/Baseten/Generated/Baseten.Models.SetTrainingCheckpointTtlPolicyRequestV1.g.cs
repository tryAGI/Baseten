
#nullable enable

namespace Baseten
{
    /// <summary>
    /// A request to set what new checkpoints saved without a TTL get, and the longest TTL.
    /// </summary>
    public sealed partial class SetTrainingCheckpointTtlPolicyRequestV1
    {
        /// <summary>
        /// What training job and Loops checkpoints saved without a TTL get: `PLATFORM_DEFAULT`, `CUSTOM` (`default_ttl_seconds`), or `NEVER`. Omitted means `CUSTOM` when `default_ttl_seconds` is set, otherwise `PLATFORM_DEFAULT`.<br/>
        /// Default Value: openapi-json-null-sentinel-value-2BF93600-0FE4-4250-987A-E5DDB203E464
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("default_ttl_mode")]
        public global::Baseten.TrainingCheckpointTtlDefaultModeV1? DefaultTtlMode { get; set; }

        /// <summary>
        /// Seconds from when a training job or Loops checkpoint is saved without a TTL until it expires and is deleted, from 3600 (1 hour) to 315360000 (10 years). Set only when `default_ttl_mode` is `CUSTOM`.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("default_ttl_seconds")]
        public int? DefaultTtlSeconds { get; set; }

        /// <summary>
        /// Longest TTL in seconds a training job or Loops checkpoint can be given, from 3600 (1 hour) to 315360000 (10 years), and no shorter than `default_ttl_seconds`. While set, a longer TTL or no TTL is refused, and `default_ttl_mode` can't be `NEVER`. Null means no limit.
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
        /// <param name="defaultTtlMode">
        /// What training job and Loops checkpoints saved without a TTL get: `PLATFORM_DEFAULT`, `CUSTOM` (`default_ttl_seconds`), or `NEVER`. Omitted means `CUSTOM` when `default_ttl_seconds` is set, otherwise `PLATFORM_DEFAULT`.<br/>
        /// Default Value: openapi-json-null-sentinel-value-2BF93600-0FE4-4250-987A-E5DDB203E464
        /// </param>
        /// <param name="defaultTtlSeconds">
        /// Seconds from when a training job or Loops checkpoint is saved without a TTL until it expires and is deleted, from 3600 (1 hour) to 315360000 (10 years). Set only when `default_ttl_mode` is `CUSTOM`.
        /// </param>
        /// <param name="maxTtlSeconds">
        /// Longest TTL in seconds a training job or Loops checkpoint can be given, from 3600 (1 hour) to 315360000 (10 years), and no shorter than `default_ttl_seconds`. While set, a longer TTL or no TTL is refused, and `default_ttl_mode` can't be `NEVER`. Null means no limit.
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public SetTrainingCheckpointTtlPolicyRequestV1(
            global::Baseten.TrainingCheckpointTtlDefaultModeV1? defaultTtlMode,
            int? defaultTtlSeconds,
            int? maxTtlSeconds)
        {
            this.DefaultTtlMode = defaultTtlMode;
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