
#nullable enable

namespace Baseten
{
    /// <summary>
    /// What an organization's checkpoints saved without a TTL get.
    /// </summary>
    public enum AuditLogCheckpointTtlDefaultModeV1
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
    public static class AuditLogCheckpointTtlDefaultModeV1Extensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this AuditLogCheckpointTtlDefaultModeV1 value)
        {
            return value switch
            {
                AuditLogCheckpointTtlDefaultModeV1.Custom => "CUSTOM",
                AuditLogCheckpointTtlDefaultModeV1.Never => "NEVER",
                AuditLogCheckpointTtlDefaultModeV1.PlatformDefault => "PLATFORM_DEFAULT",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static AuditLogCheckpointTtlDefaultModeV1? ToEnum(string value)
        {
            return value switch
            {
                "CUSTOM" => AuditLogCheckpointTtlDefaultModeV1.Custom,
                "NEVER" => AuditLogCheckpointTtlDefaultModeV1.Never,
                "PLATFORM_DEFAULT" => AuditLogCheckpointTtlDefaultModeV1.PlatformDefault,
                _ => null,
            };
        }
    }
}