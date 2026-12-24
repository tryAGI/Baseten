
#nullable enable

namespace Baseten
{
    /// <summary>
    /// What caused a checkpoint to be deleted.
    /// </summary>
    public enum AuditLogCheckpointDeletionReasonV1
    {
        /// <summary>
        ///
        /// </summary>
        TtlExpired,
    }

    /// <summary>
    /// Enum extensions to do fast conversions without the reflection.
    /// </summary>
    public static class AuditLogCheckpointDeletionReasonV1Extensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this AuditLogCheckpointDeletionReasonV1 value)
        {
            return value switch
            {
                AuditLogCheckpointDeletionReasonV1.TtlExpired => "TTL_EXPIRED",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static AuditLogCheckpointDeletionReasonV1? ToEnum(string value)
        {
            return value switch
            {
                "TTL_EXPIRED" => AuditLogCheckpointDeletionReasonV1.TtlExpired,
                _ => null,
            };
        }
    }
}