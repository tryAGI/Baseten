
#nullable enable

namespace Baseten
{
    /// <summary>
    /// What caused a training project or job to be stopped or deleted.
    /// </summary>
    public enum AuditLogTrainingLifecycleReasonV1
    {
        /// <summary>
        ///
        /// </summary>
        JobDeleted,
        /// <summary>
        ///
        /// </summary>
        OrganizationDeactivated,
        /// <summary>
        ///
        /// </summary>
        ProjectDeleted,
        /// <summary>
        ///
        /// </summary>
        TeamDeleted,
    }

    /// <summary>
    /// Enum extensions to do fast conversions without the reflection.
    /// </summary>
    public static class AuditLogTrainingLifecycleReasonV1Extensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this AuditLogTrainingLifecycleReasonV1 value)
        {
            return value switch
            {
                AuditLogTrainingLifecycleReasonV1.JobDeleted => "JOB_DELETED",
                AuditLogTrainingLifecycleReasonV1.OrganizationDeactivated => "ORGANIZATION_DEACTIVATED",
                AuditLogTrainingLifecycleReasonV1.ProjectDeleted => "PROJECT_DELETED",
                AuditLogTrainingLifecycleReasonV1.TeamDeleted => "TEAM_DELETED",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static AuditLogTrainingLifecycleReasonV1? ToEnum(string value)
        {
            return value switch
            {
                "JOB_DELETED" => AuditLogTrainingLifecycleReasonV1.JobDeleted,
                "ORGANIZATION_DEACTIVATED" => AuditLogTrainingLifecycleReasonV1.OrganizationDeactivated,
                "PROJECT_DELETED" => AuditLogTrainingLifecycleReasonV1.ProjectDeleted,
                "TEAM_DELETED" => AuditLogTrainingLifecycleReasonV1.TeamDeleted,
                _ => null,
            };
        }
    }
}