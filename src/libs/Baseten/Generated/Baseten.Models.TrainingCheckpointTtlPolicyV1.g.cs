
#nullable enable

namespace Baseten
{
    /// <summary>
    /// What new checkpoints saved without a TTL get, and the longest TTL they can be given.
    /// </summary>
    public sealed partial class TrainingCheckpointTtlPolicyV1
    {
        /// <summary>
        /// What training job and Loops checkpoints saved without a TTL get: `PLATFORM_DEFAULT` (`max_ttl_seconds` if set, otherwise `platform_default_ttl_seconds`), `CUSTOM` (`default_ttl_seconds`), or `NEVER` (kept until deleted).
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("default_ttl_mode")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::Baseten.JsonConverters.TrainingCheckpointTtlDefaultModeV1JsonConverter))]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::Baseten.TrainingCheckpointTtlDefaultModeV1 DefaultTtlMode { get; set; }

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
        /// TTL in seconds that Baseten gives checkpoints saved without one when the organization's mode is `PLATFORM_DEFAULT` and it has no maximum. Null means none: such checkpoints are kept.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("platform_default_ttl_seconds")]
        public int? PlatformDefaultTtlSeconds { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="TrainingCheckpointTtlPolicyV1" /> class.
        /// </summary>
        /// <param name="defaultTtlMode">
        /// What training job and Loops checkpoints saved without a TTL get: `PLATFORM_DEFAULT` (`max_ttl_seconds` if set, otherwise `platform_default_ttl_seconds`), `CUSTOM` (`default_ttl_seconds`), or `NEVER` (kept until deleted).
        /// </param>
        /// <param name="defaultTtlSeconds">
        /// Seconds from when a training job or Loops checkpoint is saved without a TTL until it expires and is deleted, from 3600 (1 hour) to 315360000 (10 years). Set only when `default_ttl_mode` is `CUSTOM`.
        /// </param>
        /// <param name="maxTtlSeconds">
        /// Longest TTL in seconds a training job or Loops checkpoint can be given, from 3600 (1 hour) to 315360000 (10 years), and no shorter than `default_ttl_seconds`. While set, a longer TTL or no TTL is refused, and `default_ttl_mode` can't be `NEVER`. Null means no limit.
        /// </param>
        /// <param name="platformDefaultTtlSeconds">
        /// TTL in seconds that Baseten gives checkpoints saved without one when the organization's mode is `PLATFORM_DEFAULT` and it has no maximum. Null means none: such checkpoints are kept.
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public TrainingCheckpointTtlPolicyV1(
            global::Baseten.TrainingCheckpointTtlDefaultModeV1 defaultTtlMode,
            int? defaultTtlSeconds,
            int? maxTtlSeconds,
            int? platformDefaultTtlSeconds)
        {
            this.DefaultTtlMode = defaultTtlMode;
            this.DefaultTtlSeconds = defaultTtlSeconds;
            this.MaxTtlSeconds = maxTtlSeconds;
            this.PlatformDefaultTtlSeconds = platformDefaultTtlSeconds;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="TrainingCheckpointTtlPolicyV1" /> class.
        /// </summary>
        public TrainingCheckpointTtlPolicyV1()
        {
        }

    }
}