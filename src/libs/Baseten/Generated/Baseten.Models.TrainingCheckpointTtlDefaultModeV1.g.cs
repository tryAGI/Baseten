
#nullable enable

namespace Baseten
{
    /// <summary>
    /// What checkpoints saved without a TTL get.
    /// </summary>
    public enum TrainingCheckpointTtlDefaultModeV1
    {
        /// <summary>
        ///
        /// </summary>
        Custom,
        /// <summary>
        ///
        /// </summary>
        Never,
        /// <summary>
        ///
        /// </summary>
        PlatformDefault,
    }

    /// <summary>
    /// Enum extensions to do fast conversions without the reflection.
    /// </summary>
    public static class TrainingCheckpointTtlDefaultModeV1Extensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this TrainingCheckpointTtlDefaultModeV1 value)
        {
            return value switch
            {
                TrainingCheckpointTtlDefaultModeV1.Custom => "CUSTOM",
                TrainingCheckpointTtlDefaultModeV1.Never => "NEVER",
                TrainingCheckpointTtlDefaultModeV1.PlatformDefault => "PLATFORM_DEFAULT",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static TrainingCheckpointTtlDefaultModeV1? ToEnum(string value)
        {
            return value switch
            {
                "CUSTOM" => TrainingCheckpointTtlDefaultModeV1.Custom,
                "NEVER" => TrainingCheckpointTtlDefaultModeV1.Never,
                "PLATFORM_DEFAULT" => TrainingCheckpointTtlDefaultModeV1.PlatformDefault,
                _ => null,
            };
        }
    }
}