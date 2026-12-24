
#nullable enable

namespace Baseten
{
    /// <summary>
    /// Type of action recorded by an audit-log entry.
    /// </summary>
    public enum AuditLogEventTypeV1
    {
        /// <summary>
        ///
        /// </summary>
        ApiKeyCreated,
        /// <summary>
        ///
        /// </summary>
        ApiKeyDeleted,
        /// <summary>
        ///
        /// </summary>
        ApiKeyLifetimeLimitsUpdated,
        /// <summary>
        ///
        /// </summary>
        ChainletAutoscalingSettingsChanged,
        /// <summary>
        ///
        /// </summary>
        ChainletInstanceTypeChanged,
        /// <summary>
        ///
        /// </summary>
        ChainDeleted,
        /// <summary>
        ///
        /// </summary>
        ChainDeployed,
        /// <summary>
        ///
        /// </summary>
        ChainDeploymentActivated,
        /// <summary>
        ///
        /// </summary>
        ChainDeploymentDeactivated,
        /// <summary>
        ///
        /// </summary>
        ChainDeploymentDeleted,
        /// <summary>
        ///
        /// </summary>
        ChainDeploymentPromoted,
        /// <summary>
        ///
        /// </summary>
        ChainEnvironmentCreated,
        /// <summary>
        ///
        /// </summary>
        ChainEnvironmentUpdated,
        /// <summary>
        ///
        /// </summary>
        CustomRoleCreated,
        /// <summary>
        ///
        /// </summary>
        CustomRoleDeleted,
        /// <summary>
        ///
        /// </summary>
        CustomRoleUpdated,
        /// <summary>
        ///
        /// </summary>
        DirectoryGroupRoleUpdated,
        /// <summary>
        ///
        /// </summary>
        EnvironmentCreated,
        /// <summary>
        ///
        /// </summary>
        EnvironmentDeleted,
        /// <summary>
        ///
        /// </summary>
        EnvironmentUpdated,
        /// <summary>
        ///
        /// </summary>
        GatewayEndpointCreated,
        /// <summary>
        ///
        /// </summary>
        GatewayEndpointDeleted,
        /// <summary>
        ///
        /// </summary>
        GatewayEndpointUpdated,
        /// <summary>
        ///
        /// </summary>
        GridGuardrailCreated,
        /// <summary>
        ///
        /// </summary>
        GridGuardrailDeleted,
        /// <summary>
        ///
        /// </summary>
        GridGuardrailUpdated,
        /// <summary>
        ///
        /// </summary>
        GridMachineUserCreated,
        /// <summary>
        ///
        /// </summary>
        GridMachineUserDeleted,
        /// <summary>
        ///
        /// </summary>
        GridMachineUserUpdated,
        /// <summary>
        ///
        /// </summary>
        IdentityProviderCreated,
        /// <summary>
        ///
        /// </summary>
        IdentityProviderDeleted,
        /// <summary>
        ///
        /// </summary>
        IdentityProviderUpdated,
        /// <summary>
        ///
        /// </summary>
        InvitedUserRemoved,
        /// <summary>
        ///
        /// </summary>
        InvitedUserRemovedFromTeam,
        /// <summary>
        ///
        /// </summary>
        InvitedUserRoleUpdated,
        /// <summary>
        ///
        /// </summary>
        InvitedUserTeamRoleUpdated,
        /// <summary>
        ///
        /// </summary>
        LoopsCheckpointDeleted,
        /// <summary>
        ///
        /// </summary>
        LoopsCheckpointDeployed,
        /// <summary>
        ///
        /// </summary>
        LoopsCheckpointTtlUpdated,
        /// <summary>
        ///
        /// </summary>
        LoopsRunCreated,
        /// <summary>
        ///
        /// </summary>
        LoopsRunDeactivated,
        /// <summary>
        ///
        /// </summary>
        LoopsRunDeleted,
        /// <summary>
        ///
        /// </summary>
        LoopsRunRenamed,
        /// <summary>
        ///
        /// </summary>
        LoopsSamplerCreated,
        /// <summary>
        ///
        /// </summary>
        LoopsSamplerDeactivated,
        /// <summary>
        ///
        /// </summary>
        ModelDeleted,
        /// <summary>
        ///
        /// </summary>
        ModelDeployed,
        /// <summary>
        ///
        /// </summary>
        ModelDeploymentActivated,
        /// <summary>
        ///
        /// </summary>
        ModelDeploymentAutoscalingSettingsChanged,
        /// <summary>
        ///
        /// </summary>
        ModelDeploymentDeactivated,
        /// <summary>
        ///
        /// </summary>
        ModelDeploymentDeleted,
        /// <summary>
        ///
        /// </summary>
        ModelDeploymentInstanceTypeChanged,
        /// <summary>
        ///
        /// </summary>
        ModelDeploymentPromoted,
        /// <summary>
        ///
        /// </summary>
        ModelDeploymentRequestBackpressureSettingsChanged,
        /// <summary>
        ///
        /// </summary>
        ModelDeploymentRetried,
        /// <summary>
        ///
        /// </summary>
        ModelPromotionControlAction,
        /// <summary>
        ///
        /// </summary>
        ModelRenamed,
        /// <summary>
        ///
        /// </summary>
        OrganizationAccessSettingsUpdated,
        /// <summary>
        ///
        /// </summary>
        OrganizationApiKeySettingsUpdated,
        /// <summary>
        ///
        /// </summary>
        OrganizationCheckpointTtlPolicyUpdated,
        /// <summary>
        ///
        /// </summary>
        OrganizationDefaultRolesUpdated,
        /// <summary>
        ///
        /// </summary>
        OrganizationIpAllowlistUpdated,
        /// <summary>
        ///
        /// </summary>
        ProviderConnectionCreated,
        /// <summary>
        ///
        /// </summary>
        ProviderConnectionDeleted,
        /// <summary>
        ///
        /// </summary>
        ProviderConnectionUpdated,
        /// <summary>
        ///
        /// </summary>
        ReplicaTerminated,
        /// <summary>
        ///
        /// </summary>
        RequireGroupBasedAdminsEnabled,
        /// <summary>
        ///
        /// </summary>
        RoleAssignmentCreated,
        /// <summary>
        ///
        /// </summary>
        RoleAssignmentDeleted,
        /// <summary>
        ///
        /// </summary>
        SecretDeleted,
        /// <summary>
        ///
        /// </summary>
        SecretUpdated,
        /// <summary>
        ///
        /// </summary>
        ServiceAccountCreated,
        /// <summary>
        ///
        /// </summary>
        ServiceAccountDeleted,
        /// <summary>
        ///
        /// </summary>
        ServiceAccountUpdated,
        /// <summary>
        ///
        /// </summary>
        SshCertificateSigned,
        /// <summary>
        ///
        /// </summary>
        TeamCreated,
        /// <summary>
        ///
        /// </summary>
        TeamDeleted,
        /// <summary>
        ///
        /// </summary>
        TeamIpAllowlistUpdated,
        /// <summary>
        ///
        /// </summary>
        TeamTrainingGpuCapacityUpdated,
        /// <summary>
        ///
        /// </summary>
        TeamUpdated,
        /// <summary>
        ///
        /// </summary>
        TelemetryExportCreated,
        /// <summary>
        ///
        /// </summary>
        TelemetryExportDeleted,
        /// <summary>
        ///
        /// </summary>
        TelemetryExportUpdated,
        /// <summary>
        ///
        /// </summary>
        TrainingJobArtifactsDownloaded,
        /// <summary>
        ///
        /// </summary>
        TrainingJobCheckpointDeleted,
        /// <summary>
        ///
        /// </summary>
        TrainingJobCheckpointDeployed,
        /// <summary>
        ///
        /// </summary>
        TrainingJobCheckpointTtlUpdated,
        /// <summary>
        ///
        /// </summary>
        TrainingJobCreated,
        /// <summary>
        ///
        /// </summary>
        TrainingJobDeleted,
        /// <summary>
        ///
        /// </summary>
        TrainingJobInteractiveSessionStarted,
        /// <summary>
        ///
        /// </summary>
        TrainingJobStopped,
        /// <summary>
        ///
        /// </summary>
        TrainingJobUpdated,
        /// <summary>
        ///
        /// </summary>
        TrainingProjectCreated,
        /// <summary>
        ///
        /// </summary>
        TrainingProjectDeleted,
        /// <summary>
        ///
        /// </summary>
        TrustRuleCreated,
        /// <summary>
        ///
        /// </summary>
        TrustRuleDeleted,
        /// <summary>
        ///
        /// </summary>
        TrustRuleUpdated,
        /// <summary>
        ///
        /// </summary>
        UserInvited,
        /// <summary>
        ///
        /// </summary>
        UserJoinedOrganization,
        /// <summary>
        ///
        /// </summary>
        UserRemoved,
        /// <summary>
        ///
        /// </summary>
        UserRemovedFromTeam,
        /// <summary>
        ///
        /// </summary>
        UserRoleUpdated,
        /// <summary>
        ///
        /// </summary>
        UserTeamRoleUpdated,
        /// <summary>
        ///
        /// </summary>
        VolumeDeleted,
        /// <summary>
        ///
        /// </summary>
        VolumeSyncCanceled,
        /// <summary>
        ///
        /// </summary>
        VolumeSyncCreated,
        /// <summary>
        ///
        /// </summary>
        VolumeTagDeleted,
        /// <summary>
        ///
        /// </summary>
        VolumeTagSet,
        /// <summary>
        ///
        /// </summary>
        VolumeUpdated,
        /// <summary>
        ///
        /// </summary>
        VolumeVersionDeleted,
        /// <summary>
        ///
        /// </summary>
        VolumeVersionRestored,
        /// <summary>
        ///
        /// </summary>
        WebhookSigningSecretCreated,
        /// <summary>
        ///
        /// </summary>
        WebhookSigningSecretDeleted,
        /// <summary>
        ///
        /// </summary>
        WebhookSigningSecretRotated,
    }

    /// <summary>
    /// Enum extensions to do fast conversions without the reflection.
    /// </summary>
    public static class AuditLogEventTypeV1Extensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this AuditLogEventTypeV1 value)
        {
            return value switch
            {
                AuditLogEventTypeV1.ApiKeyCreated => "API_KEY_CREATED",
                AuditLogEventTypeV1.ApiKeyDeleted => "API_KEY_DELETED",
                AuditLogEventTypeV1.ApiKeyLifetimeLimitsUpdated => "API_KEY_LIFETIME_LIMITS_UPDATED",
                AuditLogEventTypeV1.ChainletAutoscalingSettingsChanged => "CHAINLET_AUTOSCALING_SETTINGS_CHANGED",
                AuditLogEventTypeV1.ChainletInstanceTypeChanged => "CHAINLET_INSTANCE_TYPE_CHANGED",
                AuditLogEventTypeV1.ChainDeleted => "CHAIN_DELETED",
                AuditLogEventTypeV1.ChainDeployed => "CHAIN_DEPLOYED",
                AuditLogEventTypeV1.ChainDeploymentActivated => "CHAIN_DEPLOYMENT_ACTIVATED",
                AuditLogEventTypeV1.ChainDeploymentDeactivated => "CHAIN_DEPLOYMENT_DEACTIVATED",
                AuditLogEventTypeV1.ChainDeploymentDeleted => "CHAIN_DEPLOYMENT_DELETED",
                AuditLogEventTypeV1.ChainDeploymentPromoted => "CHAIN_DEPLOYMENT_PROMOTED",
                AuditLogEventTypeV1.ChainEnvironmentCreated => "CHAIN_ENVIRONMENT_CREATED",
                AuditLogEventTypeV1.ChainEnvironmentUpdated => "CHAIN_ENVIRONMENT_UPDATED",
                AuditLogEventTypeV1.CustomRoleCreated => "CUSTOM_ROLE_CREATED",
                AuditLogEventTypeV1.CustomRoleDeleted => "CUSTOM_ROLE_DELETED",
                AuditLogEventTypeV1.CustomRoleUpdated => "CUSTOM_ROLE_UPDATED",
                AuditLogEventTypeV1.DirectoryGroupRoleUpdated => "DIRECTORY_GROUP_ROLE_UPDATED",
                AuditLogEventTypeV1.EnvironmentCreated => "ENVIRONMENT_CREATED",
                AuditLogEventTypeV1.EnvironmentDeleted => "ENVIRONMENT_DELETED",
                AuditLogEventTypeV1.EnvironmentUpdated => "ENVIRONMENT_UPDATED",
                AuditLogEventTypeV1.GatewayEndpointCreated => "GATEWAY_ENDPOINT_CREATED",
                AuditLogEventTypeV1.GatewayEndpointDeleted => "GATEWAY_ENDPOINT_DELETED",
                AuditLogEventTypeV1.GatewayEndpointUpdated => "GATEWAY_ENDPOINT_UPDATED",
                AuditLogEventTypeV1.GridGuardrailCreated => "GRID_GUARDRAIL_CREATED",
                AuditLogEventTypeV1.GridGuardrailDeleted => "GRID_GUARDRAIL_DELETED",
                AuditLogEventTypeV1.GridGuardrailUpdated => "GRID_GUARDRAIL_UPDATED",
                AuditLogEventTypeV1.GridMachineUserCreated => "GRID_MACHINE_USER_CREATED",
                AuditLogEventTypeV1.GridMachineUserDeleted => "GRID_MACHINE_USER_DELETED",
                AuditLogEventTypeV1.GridMachineUserUpdated => "GRID_MACHINE_USER_UPDATED",
                AuditLogEventTypeV1.IdentityProviderCreated => "IDENTITY_PROVIDER_CREATED",
                AuditLogEventTypeV1.IdentityProviderDeleted => "IDENTITY_PROVIDER_DELETED",
                AuditLogEventTypeV1.IdentityProviderUpdated => "IDENTITY_PROVIDER_UPDATED",
                AuditLogEventTypeV1.InvitedUserRemoved => "INVITED_USER_REMOVED",
                AuditLogEventTypeV1.InvitedUserRemovedFromTeam => "INVITED_USER_REMOVED_FROM_TEAM",
                AuditLogEventTypeV1.InvitedUserRoleUpdated => "INVITED_USER_ROLE_UPDATED",
                AuditLogEventTypeV1.InvitedUserTeamRoleUpdated => "INVITED_USER_TEAM_ROLE_UPDATED",
                AuditLogEventTypeV1.LoopsCheckpointDeleted => "LOOPS_CHECKPOINT_DELETED",
                AuditLogEventTypeV1.LoopsCheckpointDeployed => "LOOPS_CHECKPOINT_DEPLOYED",
                AuditLogEventTypeV1.LoopsCheckpointTtlUpdated => "LOOPS_CHECKPOINT_TTL_UPDATED",
                AuditLogEventTypeV1.LoopsRunCreated => "LOOPS_RUN_CREATED",
                AuditLogEventTypeV1.LoopsRunDeactivated => "LOOPS_RUN_DEACTIVATED",
                AuditLogEventTypeV1.LoopsRunDeleted => "LOOPS_RUN_DELETED",
                AuditLogEventTypeV1.LoopsRunRenamed => "LOOPS_RUN_RENAMED",
                AuditLogEventTypeV1.LoopsSamplerCreated => "LOOPS_SAMPLER_CREATED",
                AuditLogEventTypeV1.LoopsSamplerDeactivated => "LOOPS_SAMPLER_DEACTIVATED",
                AuditLogEventTypeV1.ModelDeleted => "MODEL_DELETED",
                AuditLogEventTypeV1.ModelDeployed => "MODEL_DEPLOYED",
                AuditLogEventTypeV1.ModelDeploymentActivated => "MODEL_DEPLOYMENT_ACTIVATED",
                AuditLogEventTypeV1.ModelDeploymentAutoscalingSettingsChanged => "MODEL_DEPLOYMENT_AUTOSCALING_SETTINGS_CHANGED",
                AuditLogEventTypeV1.ModelDeploymentDeactivated => "MODEL_DEPLOYMENT_DEACTIVATED",
                AuditLogEventTypeV1.ModelDeploymentDeleted => "MODEL_DEPLOYMENT_DELETED",
                AuditLogEventTypeV1.ModelDeploymentInstanceTypeChanged => "MODEL_DEPLOYMENT_INSTANCE_TYPE_CHANGED",
                AuditLogEventTypeV1.ModelDeploymentPromoted => "MODEL_DEPLOYMENT_PROMOTED",
                AuditLogEventTypeV1.ModelDeploymentRequestBackpressureSettingsChanged => "MODEL_DEPLOYMENT_REQUEST_BACKPRESSURE_SETTINGS_CHANGED",
                AuditLogEventTypeV1.ModelDeploymentRetried => "MODEL_DEPLOYMENT_RETRIED",
                AuditLogEventTypeV1.ModelPromotionControlAction => "MODEL_PROMOTION_CONTROL_ACTION",
                AuditLogEventTypeV1.ModelRenamed => "MODEL_RENAMED",
                AuditLogEventTypeV1.OrganizationAccessSettingsUpdated => "ORGANIZATION_ACCESS_SETTINGS_UPDATED",
                AuditLogEventTypeV1.OrganizationApiKeySettingsUpdated => "ORGANIZATION_API_KEY_SETTINGS_UPDATED",
                AuditLogEventTypeV1.OrganizationCheckpointTtlPolicyUpdated => "ORGANIZATION_CHECKPOINT_TTL_POLICY_UPDATED",
                AuditLogEventTypeV1.OrganizationDefaultRolesUpdated => "ORGANIZATION_DEFAULT_ROLES_UPDATED",
                AuditLogEventTypeV1.OrganizationIpAllowlistUpdated => "ORGANIZATION_IP_ALLOWLIST_UPDATED",
                AuditLogEventTypeV1.ProviderConnectionCreated => "PROVIDER_CONNECTION_CREATED",
                AuditLogEventTypeV1.ProviderConnectionDeleted => "PROVIDER_CONNECTION_DELETED",
                AuditLogEventTypeV1.ProviderConnectionUpdated => "PROVIDER_CONNECTION_UPDATED",
                AuditLogEventTypeV1.ReplicaTerminated => "REPLICA_TERMINATED",
                AuditLogEventTypeV1.RequireGroupBasedAdminsEnabled => "REQUIRE_GROUP_BASED_ADMINS_ENABLED",
                AuditLogEventTypeV1.RoleAssignmentCreated => "ROLE_ASSIGNMENT_CREATED",
                AuditLogEventTypeV1.RoleAssignmentDeleted => "ROLE_ASSIGNMENT_DELETED",
                AuditLogEventTypeV1.SecretDeleted => "SECRET_DELETED",
                AuditLogEventTypeV1.SecretUpdated => "SECRET_UPDATED",
                AuditLogEventTypeV1.ServiceAccountCreated => "SERVICE_ACCOUNT_CREATED",
                AuditLogEventTypeV1.ServiceAccountDeleted => "SERVICE_ACCOUNT_DELETED",
                AuditLogEventTypeV1.ServiceAccountUpdated => "SERVICE_ACCOUNT_UPDATED",
                AuditLogEventTypeV1.SshCertificateSigned => "SSH_CERTIFICATE_SIGNED",
                AuditLogEventTypeV1.TeamCreated => "TEAM_CREATED",
                AuditLogEventTypeV1.TeamDeleted => "TEAM_DELETED",
                AuditLogEventTypeV1.TeamIpAllowlistUpdated => "TEAM_IP_ALLOWLIST_UPDATED",
                AuditLogEventTypeV1.TeamTrainingGpuCapacityUpdated => "TEAM_TRAINING_GPU_CAPACITY_UPDATED",
                AuditLogEventTypeV1.TeamUpdated => "TEAM_UPDATED",
                AuditLogEventTypeV1.TelemetryExportCreated => "TELEMETRY_EXPORT_CREATED",
                AuditLogEventTypeV1.TelemetryExportDeleted => "TELEMETRY_EXPORT_DELETED",
                AuditLogEventTypeV1.TelemetryExportUpdated => "TELEMETRY_EXPORT_UPDATED",
                AuditLogEventTypeV1.TrainingJobArtifactsDownloaded => "TRAINING_JOB_ARTIFACTS_DOWNLOADED",
                AuditLogEventTypeV1.TrainingJobCheckpointDeleted => "TRAINING_JOB_CHECKPOINT_DELETED",
                AuditLogEventTypeV1.TrainingJobCheckpointDeployed => "TRAINING_JOB_CHECKPOINT_DEPLOYED",
                AuditLogEventTypeV1.TrainingJobCheckpointTtlUpdated => "TRAINING_JOB_CHECKPOINT_TTL_UPDATED",
                AuditLogEventTypeV1.TrainingJobCreated => "TRAINING_JOB_CREATED",
                AuditLogEventTypeV1.TrainingJobDeleted => "TRAINING_JOB_DELETED",
                AuditLogEventTypeV1.TrainingJobInteractiveSessionStarted => "TRAINING_JOB_INTERACTIVE_SESSION_STARTED",
                AuditLogEventTypeV1.TrainingJobStopped => "TRAINING_JOB_STOPPED",
                AuditLogEventTypeV1.TrainingJobUpdated => "TRAINING_JOB_UPDATED",
                AuditLogEventTypeV1.TrainingProjectCreated => "TRAINING_PROJECT_CREATED",
                AuditLogEventTypeV1.TrainingProjectDeleted => "TRAINING_PROJECT_DELETED",
                AuditLogEventTypeV1.TrustRuleCreated => "TRUST_RULE_CREATED",
                AuditLogEventTypeV1.TrustRuleDeleted => "TRUST_RULE_DELETED",
                AuditLogEventTypeV1.TrustRuleUpdated => "TRUST_RULE_UPDATED",
                AuditLogEventTypeV1.UserInvited => "USER_INVITED",
                AuditLogEventTypeV1.UserJoinedOrganization => "USER_JOINED_ORGANIZATION",
                AuditLogEventTypeV1.UserRemoved => "USER_REMOVED",
                AuditLogEventTypeV1.UserRemovedFromTeam => "USER_REMOVED_FROM_TEAM",
                AuditLogEventTypeV1.UserRoleUpdated => "USER_ROLE_UPDATED",
                AuditLogEventTypeV1.UserTeamRoleUpdated => "USER_TEAM_ROLE_UPDATED",
                AuditLogEventTypeV1.VolumeDeleted => "VOLUME_DELETED",
                AuditLogEventTypeV1.VolumeSyncCanceled => "VOLUME_SYNC_CANCELED",
                AuditLogEventTypeV1.VolumeSyncCreated => "VOLUME_SYNC_CREATED",
                AuditLogEventTypeV1.VolumeTagDeleted => "VOLUME_TAG_DELETED",
                AuditLogEventTypeV1.VolumeTagSet => "VOLUME_TAG_SET",
                AuditLogEventTypeV1.VolumeUpdated => "VOLUME_UPDATED",
                AuditLogEventTypeV1.VolumeVersionDeleted => "VOLUME_VERSION_DELETED",
                AuditLogEventTypeV1.VolumeVersionRestored => "VOLUME_VERSION_RESTORED",
                AuditLogEventTypeV1.WebhookSigningSecretCreated => "WEBHOOK_SIGNING_SECRET_CREATED",
                AuditLogEventTypeV1.WebhookSigningSecretDeleted => "WEBHOOK_SIGNING_SECRET_DELETED",
                AuditLogEventTypeV1.WebhookSigningSecretRotated => "WEBHOOK_SIGNING_SECRET_ROTATED",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static AuditLogEventTypeV1? ToEnum(string value)
        {
            return value switch
            {
                "API_KEY_CREATED" => AuditLogEventTypeV1.ApiKeyCreated,
                "API_KEY_DELETED" => AuditLogEventTypeV1.ApiKeyDeleted,
                "API_KEY_LIFETIME_LIMITS_UPDATED" => AuditLogEventTypeV1.ApiKeyLifetimeLimitsUpdated,
                "CHAINLET_AUTOSCALING_SETTINGS_CHANGED" => AuditLogEventTypeV1.ChainletAutoscalingSettingsChanged,
                "CHAINLET_INSTANCE_TYPE_CHANGED" => AuditLogEventTypeV1.ChainletInstanceTypeChanged,
                "CHAIN_DELETED" => AuditLogEventTypeV1.ChainDeleted,
                "CHAIN_DEPLOYED" => AuditLogEventTypeV1.ChainDeployed,
                "CHAIN_DEPLOYMENT_ACTIVATED" => AuditLogEventTypeV1.ChainDeploymentActivated,
                "CHAIN_DEPLOYMENT_DEACTIVATED" => AuditLogEventTypeV1.ChainDeploymentDeactivated,
                "CHAIN_DEPLOYMENT_DELETED" => AuditLogEventTypeV1.ChainDeploymentDeleted,
                "CHAIN_DEPLOYMENT_PROMOTED" => AuditLogEventTypeV1.ChainDeploymentPromoted,
                "CHAIN_ENVIRONMENT_CREATED" => AuditLogEventTypeV1.ChainEnvironmentCreated,
                "CHAIN_ENVIRONMENT_UPDATED" => AuditLogEventTypeV1.ChainEnvironmentUpdated,
                "CUSTOM_ROLE_CREATED" => AuditLogEventTypeV1.CustomRoleCreated,
                "CUSTOM_ROLE_DELETED" => AuditLogEventTypeV1.CustomRoleDeleted,
                "CUSTOM_ROLE_UPDATED" => AuditLogEventTypeV1.CustomRoleUpdated,
                "DIRECTORY_GROUP_ROLE_UPDATED" => AuditLogEventTypeV1.DirectoryGroupRoleUpdated,
                "ENVIRONMENT_CREATED" => AuditLogEventTypeV1.EnvironmentCreated,
                "ENVIRONMENT_DELETED" => AuditLogEventTypeV1.EnvironmentDeleted,
                "ENVIRONMENT_UPDATED" => AuditLogEventTypeV1.EnvironmentUpdated,
                "GATEWAY_ENDPOINT_CREATED" => AuditLogEventTypeV1.GatewayEndpointCreated,
                "GATEWAY_ENDPOINT_DELETED" => AuditLogEventTypeV1.GatewayEndpointDeleted,
                "GATEWAY_ENDPOINT_UPDATED" => AuditLogEventTypeV1.GatewayEndpointUpdated,
                "GRID_GUARDRAIL_CREATED" => AuditLogEventTypeV1.GridGuardrailCreated,
                "GRID_GUARDRAIL_DELETED" => AuditLogEventTypeV1.GridGuardrailDeleted,
                "GRID_GUARDRAIL_UPDATED" => AuditLogEventTypeV1.GridGuardrailUpdated,
                "GRID_MACHINE_USER_CREATED" => AuditLogEventTypeV1.GridMachineUserCreated,
                "GRID_MACHINE_USER_DELETED" => AuditLogEventTypeV1.GridMachineUserDeleted,
                "GRID_MACHINE_USER_UPDATED" => AuditLogEventTypeV1.GridMachineUserUpdated,
                "IDENTITY_PROVIDER_CREATED" => AuditLogEventTypeV1.IdentityProviderCreated,
                "IDENTITY_PROVIDER_DELETED" => AuditLogEventTypeV1.IdentityProviderDeleted,
                "IDENTITY_PROVIDER_UPDATED" => AuditLogEventTypeV1.IdentityProviderUpdated,
                "INVITED_USER_REMOVED" => AuditLogEventTypeV1.InvitedUserRemoved,
                "INVITED_USER_REMOVED_FROM_TEAM" => AuditLogEventTypeV1.InvitedUserRemovedFromTeam,
                "INVITED_USER_ROLE_UPDATED" => AuditLogEventTypeV1.InvitedUserRoleUpdated,
                "INVITED_USER_TEAM_ROLE_UPDATED" => AuditLogEventTypeV1.InvitedUserTeamRoleUpdated,
                "LOOPS_CHECKPOINT_DELETED" => AuditLogEventTypeV1.LoopsCheckpointDeleted,
                "LOOPS_CHECKPOINT_DEPLOYED" => AuditLogEventTypeV1.LoopsCheckpointDeployed,
                "LOOPS_CHECKPOINT_TTL_UPDATED" => AuditLogEventTypeV1.LoopsCheckpointTtlUpdated,
                "LOOPS_RUN_CREATED" => AuditLogEventTypeV1.LoopsRunCreated,
                "LOOPS_RUN_DEACTIVATED" => AuditLogEventTypeV1.LoopsRunDeactivated,
                "LOOPS_RUN_DELETED" => AuditLogEventTypeV1.LoopsRunDeleted,
                "LOOPS_RUN_RENAMED" => AuditLogEventTypeV1.LoopsRunRenamed,
                "LOOPS_SAMPLER_CREATED" => AuditLogEventTypeV1.LoopsSamplerCreated,
                "LOOPS_SAMPLER_DEACTIVATED" => AuditLogEventTypeV1.LoopsSamplerDeactivated,
                "MODEL_DELETED" => AuditLogEventTypeV1.ModelDeleted,
                "MODEL_DEPLOYED" => AuditLogEventTypeV1.ModelDeployed,
                "MODEL_DEPLOYMENT_ACTIVATED" => AuditLogEventTypeV1.ModelDeploymentActivated,
                "MODEL_DEPLOYMENT_AUTOSCALING_SETTINGS_CHANGED" => AuditLogEventTypeV1.ModelDeploymentAutoscalingSettingsChanged,
                "MODEL_DEPLOYMENT_DEACTIVATED" => AuditLogEventTypeV1.ModelDeploymentDeactivated,
                "MODEL_DEPLOYMENT_DELETED" => AuditLogEventTypeV1.ModelDeploymentDeleted,
                "MODEL_DEPLOYMENT_INSTANCE_TYPE_CHANGED" => AuditLogEventTypeV1.ModelDeploymentInstanceTypeChanged,
                "MODEL_DEPLOYMENT_PROMOTED" => AuditLogEventTypeV1.ModelDeploymentPromoted,
                "MODEL_DEPLOYMENT_REQUEST_BACKPRESSURE_SETTINGS_CHANGED" => AuditLogEventTypeV1.ModelDeploymentRequestBackpressureSettingsChanged,
                "MODEL_DEPLOYMENT_RETRIED" => AuditLogEventTypeV1.ModelDeploymentRetried,
                "MODEL_PROMOTION_CONTROL_ACTION" => AuditLogEventTypeV1.ModelPromotionControlAction,
                "MODEL_RENAMED" => AuditLogEventTypeV1.ModelRenamed,
                "ORGANIZATION_ACCESS_SETTINGS_UPDATED" => AuditLogEventTypeV1.OrganizationAccessSettingsUpdated,
                "ORGANIZATION_API_KEY_SETTINGS_UPDATED" => AuditLogEventTypeV1.OrganizationApiKeySettingsUpdated,
                "ORGANIZATION_CHECKPOINT_TTL_POLICY_UPDATED" => AuditLogEventTypeV1.OrganizationCheckpointTtlPolicyUpdated,
                "ORGANIZATION_DEFAULT_ROLES_UPDATED" => AuditLogEventTypeV1.OrganizationDefaultRolesUpdated,
                "ORGANIZATION_IP_ALLOWLIST_UPDATED" => AuditLogEventTypeV1.OrganizationIpAllowlistUpdated,
                "PROVIDER_CONNECTION_CREATED" => AuditLogEventTypeV1.ProviderConnectionCreated,
                "PROVIDER_CONNECTION_DELETED" => AuditLogEventTypeV1.ProviderConnectionDeleted,
                "PROVIDER_CONNECTION_UPDATED" => AuditLogEventTypeV1.ProviderConnectionUpdated,
                "REPLICA_TERMINATED" => AuditLogEventTypeV1.ReplicaTerminated,
                "REQUIRE_GROUP_BASED_ADMINS_ENABLED" => AuditLogEventTypeV1.RequireGroupBasedAdminsEnabled,
                "ROLE_ASSIGNMENT_CREATED" => AuditLogEventTypeV1.RoleAssignmentCreated,
                "ROLE_ASSIGNMENT_DELETED" => AuditLogEventTypeV1.RoleAssignmentDeleted,
                "SECRET_DELETED" => AuditLogEventTypeV1.SecretDeleted,
                "SECRET_UPDATED" => AuditLogEventTypeV1.SecretUpdated,
                "SERVICE_ACCOUNT_CREATED" => AuditLogEventTypeV1.ServiceAccountCreated,
                "SERVICE_ACCOUNT_DELETED" => AuditLogEventTypeV1.ServiceAccountDeleted,
                "SERVICE_ACCOUNT_UPDATED" => AuditLogEventTypeV1.ServiceAccountUpdated,
                "SSH_CERTIFICATE_SIGNED" => AuditLogEventTypeV1.SshCertificateSigned,
                "TEAM_CREATED" => AuditLogEventTypeV1.TeamCreated,
                "TEAM_DELETED" => AuditLogEventTypeV1.TeamDeleted,
                "TEAM_IP_ALLOWLIST_UPDATED" => AuditLogEventTypeV1.TeamIpAllowlistUpdated,
                "TEAM_TRAINING_GPU_CAPACITY_UPDATED" => AuditLogEventTypeV1.TeamTrainingGpuCapacityUpdated,
                "TEAM_UPDATED" => AuditLogEventTypeV1.TeamUpdated,
                "TELEMETRY_EXPORT_CREATED" => AuditLogEventTypeV1.TelemetryExportCreated,
                "TELEMETRY_EXPORT_DELETED" => AuditLogEventTypeV1.TelemetryExportDeleted,
                "TELEMETRY_EXPORT_UPDATED" => AuditLogEventTypeV1.TelemetryExportUpdated,
                "TRAINING_JOB_ARTIFACTS_DOWNLOADED" => AuditLogEventTypeV1.TrainingJobArtifactsDownloaded,
                "TRAINING_JOB_CHECKPOINT_DELETED" => AuditLogEventTypeV1.TrainingJobCheckpointDeleted,
                "TRAINING_JOB_CHECKPOINT_DEPLOYED" => AuditLogEventTypeV1.TrainingJobCheckpointDeployed,
                "TRAINING_JOB_CHECKPOINT_TTL_UPDATED" => AuditLogEventTypeV1.TrainingJobCheckpointTtlUpdated,
                "TRAINING_JOB_CREATED" => AuditLogEventTypeV1.TrainingJobCreated,
                "TRAINING_JOB_DELETED" => AuditLogEventTypeV1.TrainingJobDeleted,
                "TRAINING_JOB_INTERACTIVE_SESSION_STARTED" => AuditLogEventTypeV1.TrainingJobInteractiveSessionStarted,
                "TRAINING_JOB_STOPPED" => AuditLogEventTypeV1.TrainingJobStopped,
                "TRAINING_JOB_UPDATED" => AuditLogEventTypeV1.TrainingJobUpdated,
                "TRAINING_PROJECT_CREATED" => AuditLogEventTypeV1.TrainingProjectCreated,
                "TRAINING_PROJECT_DELETED" => AuditLogEventTypeV1.TrainingProjectDeleted,
                "TRUST_RULE_CREATED" => AuditLogEventTypeV1.TrustRuleCreated,
                "TRUST_RULE_DELETED" => AuditLogEventTypeV1.TrustRuleDeleted,
                "TRUST_RULE_UPDATED" => AuditLogEventTypeV1.TrustRuleUpdated,
                "USER_INVITED" => AuditLogEventTypeV1.UserInvited,
                "USER_JOINED_ORGANIZATION" => AuditLogEventTypeV1.UserJoinedOrganization,
                "USER_REMOVED" => AuditLogEventTypeV1.UserRemoved,
                "USER_REMOVED_FROM_TEAM" => AuditLogEventTypeV1.UserRemovedFromTeam,
                "USER_ROLE_UPDATED" => AuditLogEventTypeV1.UserRoleUpdated,
                "USER_TEAM_ROLE_UPDATED" => AuditLogEventTypeV1.UserTeamRoleUpdated,
                "VOLUME_DELETED" => AuditLogEventTypeV1.VolumeDeleted,
                "VOLUME_SYNC_CANCELED" => AuditLogEventTypeV1.VolumeSyncCanceled,
                "VOLUME_SYNC_CREATED" => AuditLogEventTypeV1.VolumeSyncCreated,
                "VOLUME_TAG_DELETED" => AuditLogEventTypeV1.VolumeTagDeleted,
                "VOLUME_TAG_SET" => AuditLogEventTypeV1.VolumeTagSet,
                "VOLUME_UPDATED" => AuditLogEventTypeV1.VolumeUpdated,
                "VOLUME_VERSION_DELETED" => AuditLogEventTypeV1.VolumeVersionDeleted,
                "VOLUME_VERSION_RESTORED" => AuditLogEventTypeV1.VolumeVersionRestored,
                "WEBHOOK_SIGNING_SECRET_CREATED" => AuditLogEventTypeV1.WebhookSigningSecretCreated,
                "WEBHOOK_SIGNING_SECRET_DELETED" => AuditLogEventTypeV1.WebhookSigningSecretDeleted,
                "WEBHOOK_SIGNING_SECRET_ROTATED" => AuditLogEventTypeV1.WebhookSigningSecretRotated,
                _ => null,
            };
        }
    }
}