
#nullable enable

namespace Baseten
{
    /// <summary>
    ///
    /// </summary>
    public enum AuditLogEntryV1EventDataDiscriminatorEventType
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
    public static class AuditLogEntryV1EventDataDiscriminatorEventTypeExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this AuditLogEntryV1EventDataDiscriminatorEventType value)
        {
            return value switch
            {
                AuditLogEntryV1EventDataDiscriminatorEventType.ApiKeyCreated => "API_KEY_CREATED",
                AuditLogEntryV1EventDataDiscriminatorEventType.ApiKeyDeleted => "API_KEY_DELETED",
                AuditLogEntryV1EventDataDiscriminatorEventType.ApiKeyLifetimeLimitsUpdated => "API_KEY_LIFETIME_LIMITS_UPDATED",
                AuditLogEntryV1EventDataDiscriminatorEventType.ChainletAutoscalingSettingsChanged => "CHAINLET_AUTOSCALING_SETTINGS_CHANGED",
                AuditLogEntryV1EventDataDiscriminatorEventType.ChainletInstanceTypeChanged => "CHAINLET_INSTANCE_TYPE_CHANGED",
                AuditLogEntryV1EventDataDiscriminatorEventType.ChainDeleted => "CHAIN_DELETED",
                AuditLogEntryV1EventDataDiscriminatorEventType.ChainDeployed => "CHAIN_DEPLOYED",
                AuditLogEntryV1EventDataDiscriminatorEventType.ChainDeploymentActivated => "CHAIN_DEPLOYMENT_ACTIVATED",
                AuditLogEntryV1EventDataDiscriminatorEventType.ChainDeploymentDeactivated => "CHAIN_DEPLOYMENT_DEACTIVATED",
                AuditLogEntryV1EventDataDiscriminatorEventType.ChainDeploymentDeleted => "CHAIN_DEPLOYMENT_DELETED",
                AuditLogEntryV1EventDataDiscriminatorEventType.ChainDeploymentPromoted => "CHAIN_DEPLOYMENT_PROMOTED",
                AuditLogEntryV1EventDataDiscriminatorEventType.ChainEnvironmentCreated => "CHAIN_ENVIRONMENT_CREATED",
                AuditLogEntryV1EventDataDiscriminatorEventType.ChainEnvironmentUpdated => "CHAIN_ENVIRONMENT_UPDATED",
                AuditLogEntryV1EventDataDiscriminatorEventType.CustomRoleCreated => "CUSTOM_ROLE_CREATED",
                AuditLogEntryV1EventDataDiscriminatorEventType.CustomRoleDeleted => "CUSTOM_ROLE_DELETED",
                AuditLogEntryV1EventDataDiscriminatorEventType.CustomRoleUpdated => "CUSTOM_ROLE_UPDATED",
                AuditLogEntryV1EventDataDiscriminatorEventType.DirectoryGroupRoleUpdated => "DIRECTORY_GROUP_ROLE_UPDATED",
                AuditLogEntryV1EventDataDiscriminatorEventType.EnvironmentCreated => "ENVIRONMENT_CREATED",
                AuditLogEntryV1EventDataDiscriminatorEventType.EnvironmentDeleted => "ENVIRONMENT_DELETED",
                AuditLogEntryV1EventDataDiscriminatorEventType.EnvironmentUpdated => "ENVIRONMENT_UPDATED",
                AuditLogEntryV1EventDataDiscriminatorEventType.GatewayEndpointCreated => "GATEWAY_ENDPOINT_CREATED",
                AuditLogEntryV1EventDataDiscriminatorEventType.GatewayEndpointDeleted => "GATEWAY_ENDPOINT_DELETED",
                AuditLogEntryV1EventDataDiscriminatorEventType.GatewayEndpointUpdated => "GATEWAY_ENDPOINT_UPDATED",
                AuditLogEntryV1EventDataDiscriminatorEventType.GridGuardrailCreated => "GRID_GUARDRAIL_CREATED",
                AuditLogEntryV1EventDataDiscriminatorEventType.GridGuardrailDeleted => "GRID_GUARDRAIL_DELETED",
                AuditLogEntryV1EventDataDiscriminatorEventType.GridGuardrailUpdated => "GRID_GUARDRAIL_UPDATED",
                AuditLogEntryV1EventDataDiscriminatorEventType.GridMachineUserCreated => "GRID_MACHINE_USER_CREATED",
                AuditLogEntryV1EventDataDiscriminatorEventType.GridMachineUserDeleted => "GRID_MACHINE_USER_DELETED",
                AuditLogEntryV1EventDataDiscriminatorEventType.GridMachineUserUpdated => "GRID_MACHINE_USER_UPDATED",
                AuditLogEntryV1EventDataDiscriminatorEventType.IdentityProviderCreated => "IDENTITY_PROVIDER_CREATED",
                AuditLogEntryV1EventDataDiscriminatorEventType.IdentityProviderDeleted => "IDENTITY_PROVIDER_DELETED",
                AuditLogEntryV1EventDataDiscriminatorEventType.IdentityProviderUpdated => "IDENTITY_PROVIDER_UPDATED",
                AuditLogEntryV1EventDataDiscriminatorEventType.InvitedUserRemoved => "INVITED_USER_REMOVED",
                AuditLogEntryV1EventDataDiscriminatorEventType.InvitedUserRemovedFromTeam => "INVITED_USER_REMOVED_FROM_TEAM",
                AuditLogEntryV1EventDataDiscriminatorEventType.InvitedUserRoleUpdated => "INVITED_USER_ROLE_UPDATED",
                AuditLogEntryV1EventDataDiscriminatorEventType.InvitedUserTeamRoleUpdated => "INVITED_USER_TEAM_ROLE_UPDATED",
                AuditLogEntryV1EventDataDiscriminatorEventType.LoopsCheckpointDeleted => "LOOPS_CHECKPOINT_DELETED",
                AuditLogEntryV1EventDataDiscriminatorEventType.LoopsCheckpointDeployed => "LOOPS_CHECKPOINT_DEPLOYED",
                AuditLogEntryV1EventDataDiscriminatorEventType.LoopsCheckpointTtlUpdated => "LOOPS_CHECKPOINT_TTL_UPDATED",
                AuditLogEntryV1EventDataDiscriminatorEventType.LoopsRunCreated => "LOOPS_RUN_CREATED",
                AuditLogEntryV1EventDataDiscriminatorEventType.LoopsRunDeactivated => "LOOPS_RUN_DEACTIVATED",
                AuditLogEntryV1EventDataDiscriminatorEventType.LoopsRunDeleted => "LOOPS_RUN_DELETED",
                AuditLogEntryV1EventDataDiscriminatorEventType.LoopsRunRenamed => "LOOPS_RUN_RENAMED",
                AuditLogEntryV1EventDataDiscriminatorEventType.LoopsSamplerCreated => "LOOPS_SAMPLER_CREATED",
                AuditLogEntryV1EventDataDiscriminatorEventType.LoopsSamplerDeactivated => "LOOPS_SAMPLER_DEACTIVATED",
                AuditLogEntryV1EventDataDiscriminatorEventType.ModelDeleted => "MODEL_DELETED",
                AuditLogEntryV1EventDataDiscriminatorEventType.ModelDeployed => "MODEL_DEPLOYED",
                AuditLogEntryV1EventDataDiscriminatorEventType.ModelDeploymentActivated => "MODEL_DEPLOYMENT_ACTIVATED",
                AuditLogEntryV1EventDataDiscriminatorEventType.ModelDeploymentAutoscalingSettingsChanged => "MODEL_DEPLOYMENT_AUTOSCALING_SETTINGS_CHANGED",
                AuditLogEntryV1EventDataDiscriminatorEventType.ModelDeploymentDeactivated => "MODEL_DEPLOYMENT_DEACTIVATED",
                AuditLogEntryV1EventDataDiscriminatorEventType.ModelDeploymentDeleted => "MODEL_DEPLOYMENT_DELETED",
                AuditLogEntryV1EventDataDiscriminatorEventType.ModelDeploymentInstanceTypeChanged => "MODEL_DEPLOYMENT_INSTANCE_TYPE_CHANGED",
                AuditLogEntryV1EventDataDiscriminatorEventType.ModelDeploymentPromoted => "MODEL_DEPLOYMENT_PROMOTED",
                AuditLogEntryV1EventDataDiscriminatorEventType.ModelDeploymentRequestBackpressureSettingsChanged => "MODEL_DEPLOYMENT_REQUEST_BACKPRESSURE_SETTINGS_CHANGED",
                AuditLogEntryV1EventDataDiscriminatorEventType.ModelDeploymentRetried => "MODEL_DEPLOYMENT_RETRIED",
                AuditLogEntryV1EventDataDiscriminatorEventType.ModelPromotionControlAction => "MODEL_PROMOTION_CONTROL_ACTION",
                AuditLogEntryV1EventDataDiscriminatorEventType.ModelRenamed => "MODEL_RENAMED",
                AuditLogEntryV1EventDataDiscriminatorEventType.OrganizationAccessSettingsUpdated => "ORGANIZATION_ACCESS_SETTINGS_UPDATED",
                AuditLogEntryV1EventDataDiscriminatorEventType.OrganizationApiKeySettingsUpdated => "ORGANIZATION_API_KEY_SETTINGS_UPDATED",
                AuditLogEntryV1EventDataDiscriminatorEventType.OrganizationCheckpointTtlPolicyUpdated => "ORGANIZATION_CHECKPOINT_TTL_POLICY_UPDATED",
                AuditLogEntryV1EventDataDiscriminatorEventType.OrganizationDefaultRolesUpdated => "ORGANIZATION_DEFAULT_ROLES_UPDATED",
                AuditLogEntryV1EventDataDiscriminatorEventType.OrganizationIpAllowlistUpdated => "ORGANIZATION_IP_ALLOWLIST_UPDATED",
                AuditLogEntryV1EventDataDiscriminatorEventType.ProviderConnectionCreated => "PROVIDER_CONNECTION_CREATED",
                AuditLogEntryV1EventDataDiscriminatorEventType.ProviderConnectionDeleted => "PROVIDER_CONNECTION_DELETED",
                AuditLogEntryV1EventDataDiscriminatorEventType.ProviderConnectionUpdated => "PROVIDER_CONNECTION_UPDATED",
                AuditLogEntryV1EventDataDiscriminatorEventType.ReplicaTerminated => "REPLICA_TERMINATED",
                AuditLogEntryV1EventDataDiscriminatorEventType.RequireGroupBasedAdminsEnabled => "REQUIRE_GROUP_BASED_ADMINS_ENABLED",
                AuditLogEntryV1EventDataDiscriminatorEventType.RoleAssignmentCreated => "ROLE_ASSIGNMENT_CREATED",
                AuditLogEntryV1EventDataDiscriminatorEventType.RoleAssignmentDeleted => "ROLE_ASSIGNMENT_DELETED",
                AuditLogEntryV1EventDataDiscriminatorEventType.SecretDeleted => "SECRET_DELETED",
                AuditLogEntryV1EventDataDiscriminatorEventType.SecretUpdated => "SECRET_UPDATED",
                AuditLogEntryV1EventDataDiscriminatorEventType.ServiceAccountCreated => "SERVICE_ACCOUNT_CREATED",
                AuditLogEntryV1EventDataDiscriminatorEventType.ServiceAccountDeleted => "SERVICE_ACCOUNT_DELETED",
                AuditLogEntryV1EventDataDiscriminatorEventType.ServiceAccountUpdated => "SERVICE_ACCOUNT_UPDATED",
                AuditLogEntryV1EventDataDiscriminatorEventType.SshCertificateSigned => "SSH_CERTIFICATE_SIGNED",
                AuditLogEntryV1EventDataDiscriminatorEventType.TeamCreated => "TEAM_CREATED",
                AuditLogEntryV1EventDataDiscriminatorEventType.TeamDeleted => "TEAM_DELETED",
                AuditLogEntryV1EventDataDiscriminatorEventType.TeamIpAllowlistUpdated => "TEAM_IP_ALLOWLIST_UPDATED",
                AuditLogEntryV1EventDataDiscriminatorEventType.TeamTrainingGpuCapacityUpdated => "TEAM_TRAINING_GPU_CAPACITY_UPDATED",
                AuditLogEntryV1EventDataDiscriminatorEventType.TeamUpdated => "TEAM_UPDATED",
                AuditLogEntryV1EventDataDiscriminatorEventType.TelemetryExportCreated => "TELEMETRY_EXPORT_CREATED",
                AuditLogEntryV1EventDataDiscriminatorEventType.TelemetryExportDeleted => "TELEMETRY_EXPORT_DELETED",
                AuditLogEntryV1EventDataDiscriminatorEventType.TelemetryExportUpdated => "TELEMETRY_EXPORT_UPDATED",
                AuditLogEntryV1EventDataDiscriminatorEventType.TrainingJobArtifactsDownloaded => "TRAINING_JOB_ARTIFACTS_DOWNLOADED",
                AuditLogEntryV1EventDataDiscriminatorEventType.TrainingJobCheckpointDeleted => "TRAINING_JOB_CHECKPOINT_DELETED",
                AuditLogEntryV1EventDataDiscriminatorEventType.TrainingJobCheckpointDeployed => "TRAINING_JOB_CHECKPOINT_DEPLOYED",
                AuditLogEntryV1EventDataDiscriminatorEventType.TrainingJobCheckpointTtlUpdated => "TRAINING_JOB_CHECKPOINT_TTL_UPDATED",
                AuditLogEntryV1EventDataDiscriminatorEventType.TrainingJobCreated => "TRAINING_JOB_CREATED",
                AuditLogEntryV1EventDataDiscriminatorEventType.TrainingJobDeleted => "TRAINING_JOB_DELETED",
                AuditLogEntryV1EventDataDiscriminatorEventType.TrainingJobInteractiveSessionStarted => "TRAINING_JOB_INTERACTIVE_SESSION_STARTED",
                AuditLogEntryV1EventDataDiscriminatorEventType.TrainingJobStopped => "TRAINING_JOB_STOPPED",
                AuditLogEntryV1EventDataDiscriminatorEventType.TrainingJobUpdated => "TRAINING_JOB_UPDATED",
                AuditLogEntryV1EventDataDiscriminatorEventType.TrainingProjectCreated => "TRAINING_PROJECT_CREATED",
                AuditLogEntryV1EventDataDiscriminatorEventType.TrainingProjectDeleted => "TRAINING_PROJECT_DELETED",
                AuditLogEntryV1EventDataDiscriminatorEventType.TrustRuleCreated => "TRUST_RULE_CREATED",
                AuditLogEntryV1EventDataDiscriminatorEventType.TrustRuleDeleted => "TRUST_RULE_DELETED",
                AuditLogEntryV1EventDataDiscriminatorEventType.TrustRuleUpdated => "TRUST_RULE_UPDATED",
                AuditLogEntryV1EventDataDiscriminatorEventType.UserInvited => "USER_INVITED",
                AuditLogEntryV1EventDataDiscriminatorEventType.UserJoinedOrganization => "USER_JOINED_ORGANIZATION",
                AuditLogEntryV1EventDataDiscriminatorEventType.UserRemoved => "USER_REMOVED",
                AuditLogEntryV1EventDataDiscriminatorEventType.UserRemovedFromTeam => "USER_REMOVED_FROM_TEAM",
                AuditLogEntryV1EventDataDiscriminatorEventType.UserRoleUpdated => "USER_ROLE_UPDATED",
                AuditLogEntryV1EventDataDiscriminatorEventType.UserTeamRoleUpdated => "USER_TEAM_ROLE_UPDATED",
                AuditLogEntryV1EventDataDiscriminatorEventType.VolumeDeleted => "VOLUME_DELETED",
                AuditLogEntryV1EventDataDiscriminatorEventType.VolumeSyncCanceled => "VOLUME_SYNC_CANCELED",
                AuditLogEntryV1EventDataDiscriminatorEventType.VolumeSyncCreated => "VOLUME_SYNC_CREATED",
                AuditLogEntryV1EventDataDiscriminatorEventType.VolumeTagDeleted => "VOLUME_TAG_DELETED",
                AuditLogEntryV1EventDataDiscriminatorEventType.VolumeTagSet => "VOLUME_TAG_SET",
                AuditLogEntryV1EventDataDiscriminatorEventType.VolumeUpdated => "VOLUME_UPDATED",
                AuditLogEntryV1EventDataDiscriminatorEventType.VolumeVersionDeleted => "VOLUME_VERSION_DELETED",
                AuditLogEntryV1EventDataDiscriminatorEventType.VolumeVersionRestored => "VOLUME_VERSION_RESTORED",
                AuditLogEntryV1EventDataDiscriminatorEventType.WebhookSigningSecretCreated => "WEBHOOK_SIGNING_SECRET_CREATED",
                AuditLogEntryV1EventDataDiscriminatorEventType.WebhookSigningSecretDeleted => "WEBHOOK_SIGNING_SECRET_DELETED",
                AuditLogEntryV1EventDataDiscriminatorEventType.WebhookSigningSecretRotated => "WEBHOOK_SIGNING_SECRET_ROTATED",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static AuditLogEntryV1EventDataDiscriminatorEventType? ToEnum(string value)
        {
            return value switch
            {
                "API_KEY_CREATED" => AuditLogEntryV1EventDataDiscriminatorEventType.ApiKeyCreated,
                "API_KEY_DELETED" => AuditLogEntryV1EventDataDiscriminatorEventType.ApiKeyDeleted,
                "API_KEY_LIFETIME_LIMITS_UPDATED" => AuditLogEntryV1EventDataDiscriminatorEventType.ApiKeyLifetimeLimitsUpdated,
                "CHAINLET_AUTOSCALING_SETTINGS_CHANGED" => AuditLogEntryV1EventDataDiscriminatorEventType.ChainletAutoscalingSettingsChanged,
                "CHAINLET_INSTANCE_TYPE_CHANGED" => AuditLogEntryV1EventDataDiscriminatorEventType.ChainletInstanceTypeChanged,
                "CHAIN_DELETED" => AuditLogEntryV1EventDataDiscriminatorEventType.ChainDeleted,
                "CHAIN_DEPLOYED" => AuditLogEntryV1EventDataDiscriminatorEventType.ChainDeployed,
                "CHAIN_DEPLOYMENT_ACTIVATED" => AuditLogEntryV1EventDataDiscriminatorEventType.ChainDeploymentActivated,
                "CHAIN_DEPLOYMENT_DEACTIVATED" => AuditLogEntryV1EventDataDiscriminatorEventType.ChainDeploymentDeactivated,
                "CHAIN_DEPLOYMENT_DELETED" => AuditLogEntryV1EventDataDiscriminatorEventType.ChainDeploymentDeleted,
                "CHAIN_DEPLOYMENT_PROMOTED" => AuditLogEntryV1EventDataDiscriminatorEventType.ChainDeploymentPromoted,
                "CHAIN_ENVIRONMENT_CREATED" => AuditLogEntryV1EventDataDiscriminatorEventType.ChainEnvironmentCreated,
                "CHAIN_ENVIRONMENT_UPDATED" => AuditLogEntryV1EventDataDiscriminatorEventType.ChainEnvironmentUpdated,
                "CUSTOM_ROLE_CREATED" => AuditLogEntryV1EventDataDiscriminatorEventType.CustomRoleCreated,
                "CUSTOM_ROLE_DELETED" => AuditLogEntryV1EventDataDiscriminatorEventType.CustomRoleDeleted,
                "CUSTOM_ROLE_UPDATED" => AuditLogEntryV1EventDataDiscriminatorEventType.CustomRoleUpdated,
                "DIRECTORY_GROUP_ROLE_UPDATED" => AuditLogEntryV1EventDataDiscriminatorEventType.DirectoryGroupRoleUpdated,
                "ENVIRONMENT_CREATED" => AuditLogEntryV1EventDataDiscriminatorEventType.EnvironmentCreated,
                "ENVIRONMENT_DELETED" => AuditLogEntryV1EventDataDiscriminatorEventType.EnvironmentDeleted,
                "ENVIRONMENT_UPDATED" => AuditLogEntryV1EventDataDiscriminatorEventType.EnvironmentUpdated,
                "GATEWAY_ENDPOINT_CREATED" => AuditLogEntryV1EventDataDiscriminatorEventType.GatewayEndpointCreated,
                "GATEWAY_ENDPOINT_DELETED" => AuditLogEntryV1EventDataDiscriminatorEventType.GatewayEndpointDeleted,
                "GATEWAY_ENDPOINT_UPDATED" => AuditLogEntryV1EventDataDiscriminatorEventType.GatewayEndpointUpdated,
                "GRID_GUARDRAIL_CREATED" => AuditLogEntryV1EventDataDiscriminatorEventType.GridGuardrailCreated,
                "GRID_GUARDRAIL_DELETED" => AuditLogEntryV1EventDataDiscriminatorEventType.GridGuardrailDeleted,
                "GRID_GUARDRAIL_UPDATED" => AuditLogEntryV1EventDataDiscriminatorEventType.GridGuardrailUpdated,
                "GRID_MACHINE_USER_CREATED" => AuditLogEntryV1EventDataDiscriminatorEventType.GridMachineUserCreated,
                "GRID_MACHINE_USER_DELETED" => AuditLogEntryV1EventDataDiscriminatorEventType.GridMachineUserDeleted,
                "GRID_MACHINE_USER_UPDATED" => AuditLogEntryV1EventDataDiscriminatorEventType.GridMachineUserUpdated,
                "IDENTITY_PROVIDER_CREATED" => AuditLogEntryV1EventDataDiscriminatorEventType.IdentityProviderCreated,
                "IDENTITY_PROVIDER_DELETED" => AuditLogEntryV1EventDataDiscriminatorEventType.IdentityProviderDeleted,
                "IDENTITY_PROVIDER_UPDATED" => AuditLogEntryV1EventDataDiscriminatorEventType.IdentityProviderUpdated,
                "INVITED_USER_REMOVED" => AuditLogEntryV1EventDataDiscriminatorEventType.InvitedUserRemoved,
                "INVITED_USER_REMOVED_FROM_TEAM" => AuditLogEntryV1EventDataDiscriminatorEventType.InvitedUserRemovedFromTeam,
                "INVITED_USER_ROLE_UPDATED" => AuditLogEntryV1EventDataDiscriminatorEventType.InvitedUserRoleUpdated,
                "INVITED_USER_TEAM_ROLE_UPDATED" => AuditLogEntryV1EventDataDiscriminatorEventType.InvitedUserTeamRoleUpdated,
                "LOOPS_CHECKPOINT_DELETED" => AuditLogEntryV1EventDataDiscriminatorEventType.LoopsCheckpointDeleted,
                "LOOPS_CHECKPOINT_DEPLOYED" => AuditLogEntryV1EventDataDiscriminatorEventType.LoopsCheckpointDeployed,
                "LOOPS_CHECKPOINT_TTL_UPDATED" => AuditLogEntryV1EventDataDiscriminatorEventType.LoopsCheckpointTtlUpdated,
                "LOOPS_RUN_CREATED" => AuditLogEntryV1EventDataDiscriminatorEventType.LoopsRunCreated,
                "LOOPS_RUN_DEACTIVATED" => AuditLogEntryV1EventDataDiscriminatorEventType.LoopsRunDeactivated,
                "LOOPS_RUN_DELETED" => AuditLogEntryV1EventDataDiscriminatorEventType.LoopsRunDeleted,
                "LOOPS_RUN_RENAMED" => AuditLogEntryV1EventDataDiscriminatorEventType.LoopsRunRenamed,
                "LOOPS_SAMPLER_CREATED" => AuditLogEntryV1EventDataDiscriminatorEventType.LoopsSamplerCreated,
                "LOOPS_SAMPLER_DEACTIVATED" => AuditLogEntryV1EventDataDiscriminatorEventType.LoopsSamplerDeactivated,
                "MODEL_DELETED" => AuditLogEntryV1EventDataDiscriminatorEventType.ModelDeleted,
                "MODEL_DEPLOYED" => AuditLogEntryV1EventDataDiscriminatorEventType.ModelDeployed,
                "MODEL_DEPLOYMENT_ACTIVATED" => AuditLogEntryV1EventDataDiscriminatorEventType.ModelDeploymentActivated,
                "MODEL_DEPLOYMENT_AUTOSCALING_SETTINGS_CHANGED" => AuditLogEntryV1EventDataDiscriminatorEventType.ModelDeploymentAutoscalingSettingsChanged,
                "MODEL_DEPLOYMENT_DEACTIVATED" => AuditLogEntryV1EventDataDiscriminatorEventType.ModelDeploymentDeactivated,
                "MODEL_DEPLOYMENT_DELETED" => AuditLogEntryV1EventDataDiscriminatorEventType.ModelDeploymentDeleted,
                "MODEL_DEPLOYMENT_INSTANCE_TYPE_CHANGED" => AuditLogEntryV1EventDataDiscriminatorEventType.ModelDeploymentInstanceTypeChanged,
                "MODEL_DEPLOYMENT_PROMOTED" => AuditLogEntryV1EventDataDiscriminatorEventType.ModelDeploymentPromoted,
                "MODEL_DEPLOYMENT_REQUEST_BACKPRESSURE_SETTINGS_CHANGED" => AuditLogEntryV1EventDataDiscriminatorEventType.ModelDeploymentRequestBackpressureSettingsChanged,
                "MODEL_DEPLOYMENT_RETRIED" => AuditLogEntryV1EventDataDiscriminatorEventType.ModelDeploymentRetried,
                "MODEL_PROMOTION_CONTROL_ACTION" => AuditLogEntryV1EventDataDiscriminatorEventType.ModelPromotionControlAction,
                "MODEL_RENAMED" => AuditLogEntryV1EventDataDiscriminatorEventType.ModelRenamed,
                "ORGANIZATION_ACCESS_SETTINGS_UPDATED" => AuditLogEntryV1EventDataDiscriminatorEventType.OrganizationAccessSettingsUpdated,
                "ORGANIZATION_API_KEY_SETTINGS_UPDATED" => AuditLogEntryV1EventDataDiscriminatorEventType.OrganizationApiKeySettingsUpdated,
                "ORGANIZATION_CHECKPOINT_TTL_POLICY_UPDATED" => AuditLogEntryV1EventDataDiscriminatorEventType.OrganizationCheckpointTtlPolicyUpdated,
                "ORGANIZATION_DEFAULT_ROLES_UPDATED" => AuditLogEntryV1EventDataDiscriminatorEventType.OrganizationDefaultRolesUpdated,
                "ORGANIZATION_IP_ALLOWLIST_UPDATED" => AuditLogEntryV1EventDataDiscriminatorEventType.OrganizationIpAllowlistUpdated,
                "PROVIDER_CONNECTION_CREATED" => AuditLogEntryV1EventDataDiscriminatorEventType.ProviderConnectionCreated,
                "PROVIDER_CONNECTION_DELETED" => AuditLogEntryV1EventDataDiscriminatorEventType.ProviderConnectionDeleted,
                "PROVIDER_CONNECTION_UPDATED" => AuditLogEntryV1EventDataDiscriminatorEventType.ProviderConnectionUpdated,
                "REPLICA_TERMINATED" => AuditLogEntryV1EventDataDiscriminatorEventType.ReplicaTerminated,
                "REQUIRE_GROUP_BASED_ADMINS_ENABLED" => AuditLogEntryV1EventDataDiscriminatorEventType.RequireGroupBasedAdminsEnabled,
                "ROLE_ASSIGNMENT_CREATED" => AuditLogEntryV1EventDataDiscriminatorEventType.RoleAssignmentCreated,
                "ROLE_ASSIGNMENT_DELETED" => AuditLogEntryV1EventDataDiscriminatorEventType.RoleAssignmentDeleted,
                "SECRET_DELETED" => AuditLogEntryV1EventDataDiscriminatorEventType.SecretDeleted,
                "SECRET_UPDATED" => AuditLogEntryV1EventDataDiscriminatorEventType.SecretUpdated,
                "SERVICE_ACCOUNT_CREATED" => AuditLogEntryV1EventDataDiscriminatorEventType.ServiceAccountCreated,
                "SERVICE_ACCOUNT_DELETED" => AuditLogEntryV1EventDataDiscriminatorEventType.ServiceAccountDeleted,
                "SERVICE_ACCOUNT_UPDATED" => AuditLogEntryV1EventDataDiscriminatorEventType.ServiceAccountUpdated,
                "SSH_CERTIFICATE_SIGNED" => AuditLogEntryV1EventDataDiscriminatorEventType.SshCertificateSigned,
                "TEAM_CREATED" => AuditLogEntryV1EventDataDiscriminatorEventType.TeamCreated,
                "TEAM_DELETED" => AuditLogEntryV1EventDataDiscriminatorEventType.TeamDeleted,
                "TEAM_IP_ALLOWLIST_UPDATED" => AuditLogEntryV1EventDataDiscriminatorEventType.TeamIpAllowlistUpdated,
                "TEAM_TRAINING_GPU_CAPACITY_UPDATED" => AuditLogEntryV1EventDataDiscriminatorEventType.TeamTrainingGpuCapacityUpdated,
                "TEAM_UPDATED" => AuditLogEntryV1EventDataDiscriminatorEventType.TeamUpdated,
                "TELEMETRY_EXPORT_CREATED" => AuditLogEntryV1EventDataDiscriminatorEventType.TelemetryExportCreated,
                "TELEMETRY_EXPORT_DELETED" => AuditLogEntryV1EventDataDiscriminatorEventType.TelemetryExportDeleted,
                "TELEMETRY_EXPORT_UPDATED" => AuditLogEntryV1EventDataDiscriminatorEventType.TelemetryExportUpdated,
                "TRAINING_JOB_ARTIFACTS_DOWNLOADED" => AuditLogEntryV1EventDataDiscriminatorEventType.TrainingJobArtifactsDownloaded,
                "TRAINING_JOB_CHECKPOINT_DELETED" => AuditLogEntryV1EventDataDiscriminatorEventType.TrainingJobCheckpointDeleted,
                "TRAINING_JOB_CHECKPOINT_DEPLOYED" => AuditLogEntryV1EventDataDiscriminatorEventType.TrainingJobCheckpointDeployed,
                "TRAINING_JOB_CHECKPOINT_TTL_UPDATED" => AuditLogEntryV1EventDataDiscriminatorEventType.TrainingJobCheckpointTtlUpdated,
                "TRAINING_JOB_CREATED" => AuditLogEntryV1EventDataDiscriminatorEventType.TrainingJobCreated,
                "TRAINING_JOB_DELETED" => AuditLogEntryV1EventDataDiscriminatorEventType.TrainingJobDeleted,
                "TRAINING_JOB_INTERACTIVE_SESSION_STARTED" => AuditLogEntryV1EventDataDiscriminatorEventType.TrainingJobInteractiveSessionStarted,
                "TRAINING_JOB_STOPPED" => AuditLogEntryV1EventDataDiscriminatorEventType.TrainingJobStopped,
                "TRAINING_JOB_UPDATED" => AuditLogEntryV1EventDataDiscriminatorEventType.TrainingJobUpdated,
                "TRAINING_PROJECT_CREATED" => AuditLogEntryV1EventDataDiscriminatorEventType.TrainingProjectCreated,
                "TRAINING_PROJECT_DELETED" => AuditLogEntryV1EventDataDiscriminatorEventType.TrainingProjectDeleted,
                "TRUST_RULE_CREATED" => AuditLogEntryV1EventDataDiscriminatorEventType.TrustRuleCreated,
                "TRUST_RULE_DELETED" => AuditLogEntryV1EventDataDiscriminatorEventType.TrustRuleDeleted,
                "TRUST_RULE_UPDATED" => AuditLogEntryV1EventDataDiscriminatorEventType.TrustRuleUpdated,
                "USER_INVITED" => AuditLogEntryV1EventDataDiscriminatorEventType.UserInvited,
                "USER_JOINED_ORGANIZATION" => AuditLogEntryV1EventDataDiscriminatorEventType.UserJoinedOrganization,
                "USER_REMOVED" => AuditLogEntryV1EventDataDiscriminatorEventType.UserRemoved,
                "USER_REMOVED_FROM_TEAM" => AuditLogEntryV1EventDataDiscriminatorEventType.UserRemovedFromTeam,
                "USER_ROLE_UPDATED" => AuditLogEntryV1EventDataDiscriminatorEventType.UserRoleUpdated,
                "USER_TEAM_ROLE_UPDATED" => AuditLogEntryV1EventDataDiscriminatorEventType.UserTeamRoleUpdated,
                "VOLUME_DELETED" => AuditLogEntryV1EventDataDiscriminatorEventType.VolumeDeleted,
                "VOLUME_SYNC_CANCELED" => AuditLogEntryV1EventDataDiscriminatorEventType.VolumeSyncCanceled,
                "VOLUME_SYNC_CREATED" => AuditLogEntryV1EventDataDiscriminatorEventType.VolumeSyncCreated,
                "VOLUME_TAG_DELETED" => AuditLogEntryV1EventDataDiscriminatorEventType.VolumeTagDeleted,
                "VOLUME_TAG_SET" => AuditLogEntryV1EventDataDiscriminatorEventType.VolumeTagSet,
                "VOLUME_UPDATED" => AuditLogEntryV1EventDataDiscriminatorEventType.VolumeUpdated,
                "VOLUME_VERSION_DELETED" => AuditLogEntryV1EventDataDiscriminatorEventType.VolumeVersionDeleted,
                "VOLUME_VERSION_RESTORED" => AuditLogEntryV1EventDataDiscriminatorEventType.VolumeVersionRestored,
                "WEBHOOK_SIGNING_SECRET_CREATED" => AuditLogEntryV1EventDataDiscriminatorEventType.WebhookSigningSecretCreated,
                "WEBHOOK_SIGNING_SECRET_DELETED" => AuditLogEntryV1EventDataDiscriminatorEventType.WebhookSigningSecretDeleted,
                "WEBHOOK_SIGNING_SECRET_ROTATED" => AuditLogEntryV1EventDataDiscriminatorEventType.WebhookSigningSecretRotated,
                _ => null,
            };
        }
    }
}