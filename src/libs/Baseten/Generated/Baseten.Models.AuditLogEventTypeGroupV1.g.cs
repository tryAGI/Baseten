
#nullable enable

namespace Baseten
{
    /// <summary>
    /// Coarse grouping of event types, used to filter the audit log.
    /// </summary>
    public enum AuditLogEventTypeGroupV1
    {
        /// <summary>
        ///
        /// </summary>
        AccessControl,
        /// <summary>
        ///
        /// </summary>
        ActivatedDeactivated,
        /// <summary>
        ///
        /// </summary>
        ApiKeys,
        /// <summary>
        ///
        /// </summary>
        AutoscalingSettings,
        /// <summary>
        ///
        /// </summary>
        Deleted,
        /// <summary>
        ///
        /// </summary>
        Deployed,
        /// <summary>
        ///
        /// </summary>
        DirectoryGroupManagement,
        /// <summary>
        ///
        /// </summary>
        EnvironmentSettings,
        /// <summary>
        ///
        /// </summary>
        Gateway,
        /// <summary>
        ///
        /// </summary>
        Grid,
        /// <summary>
        ///
        /// </summary>
        InstanceTypeChanged,
        /// <summary>
        ///
        /// </summary>
        Loops,
        /// <summary>
        ///
        /// </summary>
        Metadata,
        /// <summary>
        ///
        /// </summary>
        Promoted,
        /// <summary>
        ///
        /// </summary>
        ReplicaTerminated,
        /// <summary>
        ///
        /// </summary>
        RequestBackpressureSettings,
        /// <summary>
        ///
        /// </summary>
        Secrets,
        /// <summary>
        ///
        /// </summary>
        Ssh,
        /// <summary>
        ///
        /// </summary>
        TeamManagement,
        /// <summary>
        ///
        /// </summary>
        TelemetryExport,
        /// <summary>
        ///
        /// </summary>
        TrainingJobs,
        /// <summary>
        ///
        /// </summary>
        UserManagement,
        /// <summary>
        ///
        /// </summary>
        WebhookSigningSecrets,
        /// <summary>
        ///
        /// </summary>
        WorkloadIdentity,
    }

    /// <summary>
    /// Enum extensions to do fast conversions without the reflection.
    /// </summary>
    public static class AuditLogEventTypeGroupV1Extensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this AuditLogEventTypeGroupV1 value)
        {
            return value switch
            {
                AuditLogEventTypeGroupV1.AccessControl => "ACCESS_CONTROL",
                AuditLogEventTypeGroupV1.ActivatedDeactivated => "ACTIVATED_DEACTIVATED",
                AuditLogEventTypeGroupV1.ApiKeys => "API_KEYS",
                AuditLogEventTypeGroupV1.AutoscalingSettings => "AUTOSCALING_SETTINGS",
                AuditLogEventTypeGroupV1.Deleted => "DELETED",
                AuditLogEventTypeGroupV1.Deployed => "DEPLOYED",
                AuditLogEventTypeGroupV1.DirectoryGroupManagement => "DIRECTORY_GROUP_MANAGEMENT",
                AuditLogEventTypeGroupV1.EnvironmentSettings => "ENVIRONMENT_SETTINGS",
                AuditLogEventTypeGroupV1.Gateway => "GATEWAY",
                AuditLogEventTypeGroupV1.Grid => "GRID",
                AuditLogEventTypeGroupV1.InstanceTypeChanged => "INSTANCE_TYPE_CHANGED",
                AuditLogEventTypeGroupV1.Loops => "LOOPS",
                AuditLogEventTypeGroupV1.Metadata => "METADATA",
                AuditLogEventTypeGroupV1.Promoted => "PROMOTED",
                AuditLogEventTypeGroupV1.ReplicaTerminated => "REPLICA_TERMINATED",
                AuditLogEventTypeGroupV1.RequestBackpressureSettings => "REQUEST_BACKPRESSURE_SETTINGS",
                AuditLogEventTypeGroupV1.Secrets => "SECRETS",
                AuditLogEventTypeGroupV1.Ssh => "SSH",
                AuditLogEventTypeGroupV1.TeamManagement => "TEAM_MANAGEMENT",
                AuditLogEventTypeGroupV1.TelemetryExport => "TELEMETRY_EXPORT",
                AuditLogEventTypeGroupV1.TrainingJobs => "TRAINING_JOBS",
                AuditLogEventTypeGroupV1.UserManagement => "USER_MANAGEMENT",
                AuditLogEventTypeGroupV1.WebhookSigningSecrets => "WEBHOOK_SIGNING_SECRETS",
                AuditLogEventTypeGroupV1.WorkloadIdentity => "WORKLOAD_IDENTITY",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static AuditLogEventTypeGroupV1? ToEnum(string value)
        {
            return value switch
            {
                "ACCESS_CONTROL" => AuditLogEventTypeGroupV1.AccessControl,
                "ACTIVATED_DEACTIVATED" => AuditLogEventTypeGroupV1.ActivatedDeactivated,
                "API_KEYS" => AuditLogEventTypeGroupV1.ApiKeys,
                "AUTOSCALING_SETTINGS" => AuditLogEventTypeGroupV1.AutoscalingSettings,
                "DELETED" => AuditLogEventTypeGroupV1.Deleted,
                "DEPLOYED" => AuditLogEventTypeGroupV1.Deployed,
                "DIRECTORY_GROUP_MANAGEMENT" => AuditLogEventTypeGroupV1.DirectoryGroupManagement,
                "ENVIRONMENT_SETTINGS" => AuditLogEventTypeGroupV1.EnvironmentSettings,
                "GATEWAY" => AuditLogEventTypeGroupV1.Gateway,
                "GRID" => AuditLogEventTypeGroupV1.Grid,
                "INSTANCE_TYPE_CHANGED" => AuditLogEventTypeGroupV1.InstanceTypeChanged,
                "LOOPS" => AuditLogEventTypeGroupV1.Loops,
                "METADATA" => AuditLogEventTypeGroupV1.Metadata,
                "PROMOTED" => AuditLogEventTypeGroupV1.Promoted,
                "REPLICA_TERMINATED" => AuditLogEventTypeGroupV1.ReplicaTerminated,
                "REQUEST_BACKPRESSURE_SETTINGS" => AuditLogEventTypeGroupV1.RequestBackpressureSettings,
                "SECRETS" => AuditLogEventTypeGroupV1.Secrets,
                "SSH" => AuditLogEventTypeGroupV1.Ssh,
                "TEAM_MANAGEMENT" => AuditLogEventTypeGroupV1.TeamManagement,
                "TELEMETRY_EXPORT" => AuditLogEventTypeGroupV1.TelemetryExport,
                "TRAINING_JOBS" => AuditLogEventTypeGroupV1.TrainingJobs,
                "USER_MANAGEMENT" => AuditLogEventTypeGroupV1.UserManagement,
                "WEBHOOK_SIGNING_SECRETS" => AuditLogEventTypeGroupV1.WebhookSigningSecrets,
                "WORKLOAD_IDENTITY" => AuditLogEventTypeGroupV1.WorkloadIdentity,
                _ => null,
            };
        }
    }
}