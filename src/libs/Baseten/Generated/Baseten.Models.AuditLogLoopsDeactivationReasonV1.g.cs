
#nullable enable

namespace Baseten
{
    /// <summary>
    /// What caused a Loops run or sampler to be deactivated.
    /// </summary>
    public enum AuditLogLoopsDeactivationReasonV1
    {
        /// <summary>
        ///
        /// </summary>
        Failed,
        /// <summary>
        ///
        /// </summary>
        Idle,
        /// <summary>
        ///
        /// </summary>
        ModelRetired,
        /// <summary>
        ///
        /// </summary>
        Preempted,
        /// <summary>
        ///
        /// </summary>
        ReplacedByNewRun,
    }

    /// <summary>
    /// Enum extensions to do fast conversions without the reflection.
    /// </summary>
    public static class AuditLogLoopsDeactivationReasonV1Extensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this AuditLogLoopsDeactivationReasonV1 value)
        {
            return value switch
            {
                AuditLogLoopsDeactivationReasonV1.Failed => "FAILED",
                AuditLogLoopsDeactivationReasonV1.Idle => "IDLE",
                AuditLogLoopsDeactivationReasonV1.ModelRetired => "MODEL_RETIRED",
                AuditLogLoopsDeactivationReasonV1.Preempted => "PREEMPTED",
                AuditLogLoopsDeactivationReasonV1.ReplacedByNewRun => "REPLACED_BY_NEW_RUN",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static AuditLogLoopsDeactivationReasonV1? ToEnum(string value)
        {
            return value switch
            {
                "FAILED" => AuditLogLoopsDeactivationReasonV1.Failed,
                "IDLE" => AuditLogLoopsDeactivationReasonV1.Idle,
                "MODEL_RETIRED" => AuditLogLoopsDeactivationReasonV1.ModelRetired,
                "PREEMPTED" => AuditLogLoopsDeactivationReasonV1.Preempted,
                "REPLACED_BY_NEW_RUN" => AuditLogLoopsDeactivationReasonV1.ReplacedByNewRun,
                _ => null,
            };
        }
    }
}