
#nullable enable

namespace Baseten
{
    /// <summary>
    ///
    /// </summary>
    [global::System.Text.Json.Serialization.JsonSourceGenerationOptions(
        DefaultIgnoreCondition = global::System.Text.Json.Serialization.JsonIgnoreCondition.WhenWritingNull
    )]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.Dictionary<string, string>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.Dictionary<string, object>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.List<object>), TypeInfoPropertyName = "SystemCollectionsGeneric_ObjectList")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(string[]))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Text.Json.JsonElement?))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Baseten.TelemetryExportConfigV1))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(string))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Baseten.TelemetryExportTypeV1), TypeInfoPropertyName = "TelemetryExportTypeV12")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Baseten.TelemetryExportProtocolV1), TypeInfoPropertyName = "TelemetryExportProtocolV12")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Baseten.TelemetryExportMetricsTemporalityV1), TypeInfoPropertyName = "TelemetryExportMetricsTemporalityV12")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(object))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(bool))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(int))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.DateTime))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Baseten.TelemetryExportConfigsV1))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.IList<global::Baseten.TelemetryExportConfigV1>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Baseten.CreateTelemetryExportConfigRequestV1))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Baseten.TelemetryExportConfigTombstoneV1))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Baseten.UpdateTelemetryExportConfigRequestV1))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Baseten.PaginationResponseV1))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Baseten.VolumeTagV1))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Baseten.VolumeV1))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Baseten.VolumeVersionSummaryV1))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.IList<global::Baseten.VolumeTagV1>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(long))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Baseten.ListVolumesResponseV1))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.IList<global::Baseten.VolumeV1>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Baseten.VolumeHostingV1), TypeInfoPropertyName = "VolumeHostingV12")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Baseten.ListVolumesRequestV1))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Baseten.VolumeTokenScopeV1), TypeInfoPropertyName = "VolumeTokenScopeV12")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Baseten.CreateVolumeTokenRequestV1))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.IList<global::Baseten.VolumeTokenScopeV1>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.IList<string>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Baseten.CreateVolumeTokenResponseV1))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Baseten.ListVolumeNamespacesResponseV1))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Baseten.ListVolumeNamespacesRequestV1))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Baseten.VolumeSyncAuthenticationAWSAssumeRoleV1))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Baseten.VolumeSyncAuthenticationAWSOIDCV1))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Baseten.VolumeSyncAuthenticationGCPOIDCV1))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Baseten.VolumeSyncAuthenticationHuggingFaceOIDCV1))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Baseten.VolumeSyncDestinationV1))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Baseten.VolumeSyncErrorV1))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Baseten.VolumeSyncSourceAzureV1))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Baseten.VolumeSyncSourceBasetenTrainingV1))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Baseten.VolumeSyncSourceCoreWeaveV1))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Baseten.VolumeSyncSourceGCSV1))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Baseten.VolumeSyncSourceHuggingFaceV1))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Baseten.VolumeSyncSourceR2V1))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Baseten.VolumeSyncSourceS3V1))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Baseten.VolumeSyncStatusV1), TypeInfoPropertyName = "VolumeSyncStatusV12")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Baseten.VolumeSyncV1))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Baseten.Source), TypeInfoPropertyName = "Source2_3")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Baseten.VolumeSyncV1SourceDiscriminator))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Baseten.VolumeSyncV1SourceDiscriminatorType), TypeInfoPropertyName = "VolumeSyncV1SourceDiscriminatorType2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Baseten.VolumeSyncsV1))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.IList<global::Baseten.VolumeSyncV1>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Baseten.VolumeSyncsRequestV1))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Baseten.CreateVolumeSyncRequestV1))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Baseten.Source3), TypeInfoPropertyName = "Source32")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Baseten.CreateVolumeSyncRequestV1SourceDiscriminator))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Baseten.CreateVolumeSyncRequestV1SourceDiscriminatorType), TypeInfoPropertyName = "CreateVolumeSyncRequestV1SourceDiscriminatorType2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Baseten.DeleteVolumeRequestV1))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Baseten.DeleteVolumeResponseV1))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Baseten.VolumeHostingRequestV1))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Baseten.PatchVolumeRequestV1))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Baseten.PatchVolumeResponseV1))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Baseten.VolumeVersionV1))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Baseten.ListVolumeVersionsResponseV1))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.IList<global::Baseten.VolumeVersionV1>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Baseten.ListVolumeVersionsRequestV1))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Baseten.DeleteVolumeVersionRequestV1))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Baseten.DeleteVolumeVersionResponseV1))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Baseten.VolumeVersionDetailV1))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Baseten.RestoreVolumeVersionRequestV1))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Baseten.RestoreVolumeVersionResponseV1))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Baseten.SetVolumeTagRequestV1))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Baseten.SetVolumeTagResponseV1))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Baseten.DeleteVolumeTagRequestV1))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Baseten.DeleteVolumeTagResponseV1))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Baseten.TokenScopeV1), TypeInfoPropertyName = "TokenScopeV12")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Baseten.CreateTokenRequestV1))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.IList<global::Baseten.TokenScopeV1>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Baseten.TokenV1))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Baseten.SecretV1))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Baseten.SecretsV1))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.IList<global::Baseten.SecretV1>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Baseten.UpsertSecretRequestV1))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Baseten.SecretTombstoneV1))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Baseten.SecretDeploymentUsageV1))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Baseten.SecretDeploymentV1))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Baseten.SecretUsagesV1))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.IList<global::Baseten.SecretDeploymentUsageV1>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Baseten.SecretUsagesRequestV1))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Baseten.EnvironmentGroupManageAccessV1))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.IList<global::Baseten.EnvironmentGroupUserV1>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Baseten.EnvironmentGroupUserV1))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Baseten.EnvironmentGroupV1))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Baseten.EnvironmentGroupsV1))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.IList<global::Baseten.EnvironmentGroupV1>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Baseten.UpdateEnvironmentGroupManageAccessV1))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Baseten.UpdateEnvironmentGroupRequestV1))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Baseten.TeamV1))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Baseten.TeamsV1))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.IList<global::Baseten.TeamV1>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Baseten.TeamsRequestV1))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Baseten.CreateTeamRequestV1))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Baseten.TeamTombstoneV1))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Baseten.UpdateTeamRequestV1))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Baseten.TeamEffectiveRoleV1), TypeInfoPropertyName = "TeamEffectiveRoleV12")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Baseten.TeamRoleV1), TypeInfoPropertyName = "TeamRoleV12")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Baseten.TeamUserAccessRoleV1))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Baseten.TeamUserV1))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.IList<global::Baseten.TeamUserAccessRoleV1>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Baseten.TeamUsersV1))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.IList<global::Baseten.TeamUserV1>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Baseten.TeamUsersRequestV1))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Baseten.CreateTeamUserRequestV1))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Baseten.TeamUserTombstoneV1))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Baseten.UpdateTeamUserRequestV1))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Baseten.RegionV1))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Baseten.RegionsV1))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.IList<global::Baseten.RegionV1>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Baseten.InstanceTypeV1))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Baseten.InstanceTypesV1))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.IList<global::Baseten.InstanceTypeV1>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Baseten.LoopsUserConfigV1))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Baseten.GetLoopsUserConfigResponseV1))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Baseten.PatchLoopsUserConfigRequestV1))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Baseten.PatchLoopsUserConfigResponseV1))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Baseten.InstanceTypeWithPriceV1))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(double))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Baseten.InstanceTypePricesV1))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.IList<global::Baseten.InstanceTypeWithPriceV1>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Baseten.AutoscalingScheduleSettingsRequestV1))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Baseten.AutoscalingScheduleUpsertV1))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Baseten.AutoscalingScheduleUpsertV1Cadence), TypeInfoPropertyName = "AutoscalingScheduleUpsertV1Cadence2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.IList<global::Baseten.AutoscalingScheduleWeekdayV1>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Baseten.AutoscalingScheduleWeekdayV1), TypeInfoPropertyName = "AutoscalingScheduleWeekdayV12")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Baseten.DeploymentArchivePayloadV1))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Baseten.UpdateAutoscalingSettingsV1))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Baseten.UpdateRequestBackpressureSettingsV1))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Baseten.UpdateAutoscalingScheduleSettingsV1))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Baseten.UpdatePromotionSettingsV1))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Baseten.OneTimeAutoscalingScheduleUpsertV1))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Baseten.PromotionCleanupStrategyV1), TypeInfoPropertyName = "PromotionCleanupStrategyV12")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Baseten.RequestBackpressurePolicyV1), TypeInfoPropertyName = "RequestBackpressurePolicyV12")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Baseten.RollingDeployStrategyV1), TypeInfoPropertyName = "RollingDeployStrategyV12")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.IList<global::Baseten.SchedulesItem2>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Baseten.SchedulesItem2), TypeInfoPropertyName = "SchedulesItem22")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Baseten.UpdateAutoscalingScheduleSettingsV1ScheduleDiscriminator))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Baseten.UpdateAutoscalingScheduleSettingsV1ScheduleDiscriminatorCadence), TypeInfoPropertyName = "UpdateAutoscalingScheduleSettingsV1ScheduleDiscriminatorCadence2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Baseten.UpdateRollingDeployConfigV1))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Baseten.PrepareModelUploadRequestV1))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Baseten.AWSCredentialsV1))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Baseten.PrepareModelUploadResponseV1))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Baseten.AuditFieldChangeV1))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Baseten.AuditLogActorTypeV1), TypeInfoPropertyName = "AuditLogActorTypeV12")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Baseten.AuditLogActorV1))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Baseten.AuditLogApiKeyRevocationReasonV1), TypeInfoPropertyName = "AuditLogApiKeyRevocationReasonV12")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Baseten.AuditLogApiKeyTypeV1), TypeInfoPropertyName = "AuditLogApiKeyTypeV12")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Baseten.AuditLogCheckpointDeletionReasonV1), TypeInfoPropertyName = "AuditLogCheckpointDeletionReasonV12")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Baseten.AuditLogCheckpointTtlDefaultModeV1), TypeInfoPropertyName = "AuditLogCheckpointTtlDefaultModeV12")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Baseten.AuditLogEntryV1))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Baseten.AuditLogEventTypeV1), TypeInfoPropertyName = "AuditLogEventTypeV12")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Baseten.EventData), TypeInfoPropertyName = "EventData2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Baseten.AuditLogEventModelDeployedV1))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Baseten.AuditLogEventModelDeploymentActivatedV1))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Baseten.AuditLogEventModelDeploymentDeactivatedV1))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Baseten.AuditLogEventModelDeploymentRetriedV1))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Baseten.AuditLogEventModelDeploymentPromotedV1))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Baseten.AuditLogEventModelDeploymentAutoscalingSettingsChangedV1))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Baseten.AuditLogEventModelDeploymentRequestBackpressureSettingsChangedV1))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Baseten.AuditLogEventModelDeploymentInstanceTypeChangedV1))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Baseten.AuditLogEventModelDeploymentDeletedV1))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Baseten.AuditLogEventModelDeletedV1))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Baseten.AuditLogEventModelRenamedV1))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Baseten.AuditLogEventChainDeployedV1))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Baseten.AuditLogEventChainDeploymentActivatedV1))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Baseten.AuditLogEventChainDeploymentDeactivatedV1))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Baseten.AuditLogEventChainDeploymentPromotedV1))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Baseten.AuditLogEventChainletAutoscalingSettingsChangedV1))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Baseten.AuditLogEventChainletInstanceTypeChangedV1))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Baseten.AuditLogEventChainDeploymentDeletedV1))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Baseten.AuditLogEventChainDeletedV1))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Baseten.AuditLogEventChainEnvironmentCreatedV1))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Baseten.AuditLogEventChainEnvironmentUpdatedV1))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Baseten.AuditLogEventSecretUpdatedV1))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Baseten.AuditLogEventSecretDeletedV1))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Baseten.AuditLogEventApiKeyCreatedV1))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Baseten.AuditLogEventApiKeyDeletedV1))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Baseten.AuditLogEventApiKeyLifetimeLimitsUpdatedV1))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Baseten.AuditLogEventOrganizationApiKeySettingsUpdatedV1))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Baseten.AuditLogEventOrganizationIpAllowlistUpdatedV1))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Baseten.AuditLogEventTeamIpAllowlistUpdatedV1))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Baseten.AuditLogEventGatewayEndpointCreatedV1))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Baseten.AuditLogEventGatewayEndpointUpdatedV1))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Baseten.AuditLogEventGatewayEndpointDeletedV1))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Baseten.AuditLogEventProviderConnectionCreatedV1))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Baseten.AuditLogEventProviderConnectionUpdatedV1))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Baseten.AuditLogEventProviderConnectionDeletedV1))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Baseten.AuditLogEventGridMachineUserCreatedV1))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Baseten.AuditLogEventGridMachineUserUpdatedV1))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Baseten.AuditLogEventGridMachineUserDeletedV1))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Baseten.AuditLogEventGridGuardrailCreatedV1))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Baseten.AuditLogEventGridGuardrailUpdatedV1))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Baseten.AuditLogEventGridGuardrailDeletedV1))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Baseten.AuditLogEventUserInvitedV1))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Baseten.AuditLogEventUserJoinedOrganizationV1))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Baseten.AuditLogEventWebhookSigningSecretCreatedV1))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Baseten.AuditLogEventWebhookSigningSecretRotatedV1))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Baseten.AuditLogEventWebhookSigningSecretDeletedV1))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Baseten.AuditLogEventUserRoleUpdatedV1))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Baseten.AuditLogEventUserTeamRoleUpdatedV1))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Baseten.AuditLogEventUserRemovedFromTeamV1))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Baseten.AuditLogEventUserRemovedV1))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Baseten.AuditLogEventInvitedUserRoleUpdatedV1))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Baseten.AuditLogEventInvitedUserTeamRoleUpdatedV1))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Baseten.AuditLogEventInvitedUserRemovedFromTeamV1))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Baseten.AuditLogEventInvitedUserRemovedV1))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Baseten.AuditLogEventTeamCreatedV1))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Baseten.AuditLogEventTeamUpdatedV1))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Baseten.AuditLogEventTeamDeletedV1))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Baseten.AuditLogEventDirectoryGroupRoleUpdatedV1))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Baseten.AuditLogEventRequireGroupBasedAdminsEnabledV1))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Baseten.AuditLogEventEnvironmentCreatedV1))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Baseten.AuditLogEventEnvironmentUpdatedV1))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Baseten.AuditLogEventEnvironmentDeletedV1))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Baseten.AuditLogEventReplicaTerminatedV1))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Baseten.AuditLogEventModelPromotionControlActionV1))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Baseten.AuditLogEventSshCertificateSignedV1))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Baseten.AuditLogEventVolumeDeletedV1))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Baseten.AuditLogEventVolumeVersionDeletedV1))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Baseten.AuditLogEventVolumeVersionRestoredV1))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Baseten.AuditLogEventVolumeTagSetV1))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Baseten.AuditLogEventVolumeTagDeletedV1))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Baseten.AuditLogEventVolumeUpdatedV1))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Baseten.AuditLogEventVolumeSyncCreatedV1))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Baseten.AuditLogEventVolumeSyncCanceledV1))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Baseten.AuditLogEventTrainingProjectCreatedV1))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Baseten.AuditLogEventTrainingProjectDeletedV1))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Baseten.AuditLogEventTrainingJobCreatedV1))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Baseten.AuditLogEventTrainingJobStoppedV1))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Baseten.AuditLogEventTrainingJobDeletedV1))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Baseten.AuditLogEventTrainingJobUpdatedV1))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Baseten.AuditLogEventTrainingJobArtifactsDownloadedV1))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Baseten.AuditLogEventTrainingJobInteractiveSessionStartedV1))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Baseten.AuditLogEventTrainingJobCheckpointTtlUpdatedV1))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Baseten.AuditLogEventLoopsCheckpointTtlUpdatedV1))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Baseten.AuditLogEventTrainingJobCheckpointDeletedV1))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Baseten.AuditLogEventLoopsCheckpointDeletedV1))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Baseten.AuditLogEventTrainingJobCheckpointDeployedV1))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Baseten.AuditLogEventLoopsCheckpointDeployedV1))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Baseten.AuditLogEventLoopsRunCreatedV1))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Baseten.AuditLogEventLoopsRunDeactivatedV1))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Baseten.AuditLogEventLoopsSamplerCreatedV1))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Baseten.AuditLogEventLoopsSamplerDeactivatedV1))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Baseten.AuditLogEventLoopsRunRenamedV1))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Baseten.AuditLogEventLoopsRunDeletedV1))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Baseten.AuditLogEventTeamTrainingGpuCapacityUpdatedV1))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Baseten.AuditLogEventOrganizationCheckpointTtlPolicyUpdatedV1))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Baseten.AuditLogEventTelemetryExportCreatedV1))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Baseten.AuditLogEventTelemetryExportUpdatedV1))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Baseten.AuditLogEventTelemetryExportDeletedV1))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Baseten.AuditLogEventServiceAccountCreatedV1))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Baseten.AuditLogEventServiceAccountUpdatedV1))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Baseten.AuditLogEventServiceAccountDeletedV1))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Baseten.AuditLogEventIdentityProviderCreatedV1))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Baseten.AuditLogEventIdentityProviderUpdatedV1))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Baseten.AuditLogEventIdentityProviderDeletedV1))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Baseten.AuditLogEventTrustRuleCreatedV1))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Baseten.AuditLogEventTrustRuleUpdatedV1))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Baseten.AuditLogEventTrustRuleDeletedV1))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Baseten.AuditLogEventCustomRoleCreatedV1))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Baseten.AuditLogEventCustomRoleUpdatedV1))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Baseten.AuditLogEventCustomRoleDeletedV1))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Baseten.AuditLogEventRoleAssignmentCreatedV1))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Baseten.AuditLogEventRoleAssignmentDeletedV1))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Baseten.AuditLogEventOrganizationAccessSettingsUpdatedV1))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Baseten.AuditLogEventOrganizationDefaultRolesUpdatedV1))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Baseten.AuditLogEntryV1EventDataDiscriminator))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Baseten.AuditLogEntryV1EventDataDiscriminatorEventType), TypeInfoPropertyName = "AuditLogEntryV1EventDataDiscriminatorEventType2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Baseten.AuditLogSourceV1), TypeInfoPropertyName = "AuditLogSourceV12")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Baseten.AuditLogEventAutoscalingScheduleActionV1), TypeInfoPropertyName = "AuditLogEventAutoscalingScheduleActionV12")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Baseten.AuditLogEventAutoscalingScheduleChangeV1))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Baseten.AuditLogEventAutoscalingScheduleSettingsV1))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Baseten.AuditLogEventAutoscalingScheduleOperationsV1))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.IList<global::Baseten.AuditLogEventAutoscalingScheduleUpsertV1>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Baseten.AuditLogEventAutoscalingScheduleUpsertV1))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Baseten.AuditLogEventAutoscalingSettingsUpdateV1))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Baseten.AuditLogEventAutoscalingSettingsV1))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Baseten.AuditLogEventCustomIdentityProviderConfigV1))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.Dictionary<string, global::Baseten.AuditFieldChangeV1>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Baseten.AuditLogEventDefaultRoleV1))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Baseten.AuditLogEventEnvironmentSettingsV1))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.IList<global::Baseten.AuditLogEventAutoscalingScheduleChangeV1>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Baseten.AuditLogEventPredefinedIdentityProviderConfigV1))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.IList<global::Baseten.AuditLogEventDefaultRoleV1>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Baseten.AuditLogEventInvitedUserTeamAssignmentV1))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Baseten.AuditLogLoopsScopeV1), TypeInfoPropertyName = "AuditLogLoopsScopeV12")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Baseten.AuditLogLoopsDeactivationReasonV1), TypeInfoPropertyName = "AuditLogLoopsDeactivationReasonV12")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Baseten.AuditLogEventPromotionSettingsOverrideV1))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Baseten.AuditLogEventRequestBackpressureSettingsUpdateV1))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Baseten.AuditLogPromotionControlActionV1), TypeInfoPropertyName = "AuditLogPromotionControlActionV12")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.IList<global::Baseten.AuditLogEventRoleAssignmentResourceSetV1>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Baseten.AuditLogEventRoleAssignmentResourceSetV1))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.IList<global::Baseten.AuditLogEventRoleAssignmentResourceV1>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Baseten.AuditLogEventRoleAssignmentResourceV1))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Baseten.AuditLogEventServiceAccountPresetPermissionsV1))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Baseten.AuditLogEventTelemetryExportCreatedV1ExportType), TypeInfoPropertyName = "AuditLogEventTelemetryExportCreatedV1ExportType2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Baseten.AuditLogEventTelemetryExportDeletedV1ExportType), TypeInfoPropertyName = "AuditLogEventTelemetryExportDeletedV1ExportType2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Baseten.AuditLogEventTelemetryExportUpdatedV1ExportType), TypeInfoPropertyName = "AuditLogEventTelemetryExportUpdatedV1ExportType2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Baseten.AuditLogTrainingLifecycleReasonV1), TypeInfoPropertyName = "AuditLogTrainingLifecycleReasonV12")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Baseten.V1InteractiveSessionProvider), TypeInfoPropertyName = "V1InteractiveSessionProvider2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Baseten.V1InteractiveSessionAuthProvider), TypeInfoPropertyName = "V1InteractiveSessionAuthProvider2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Baseten.AvailabilityModelV1), TypeInfoPropertyName = "AvailabilityModelV12")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.IList<global::Baseten.AuditLogEventInvitedUserTeamAssignmentV1>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Baseten.ListAuditLogsResponseV1))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.IList<global::Baseten.AuditLogEntryV1>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Baseten.AuditLogEventTypeGroupV1), TypeInfoPropertyName = "AuditLogEventTypeGroupV12")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Baseten.AuditLogSortDirectionV1), TypeInfoPropertyName = "AuditLogSortDirectionV12")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Baseten.ListAuditLogsRequestV1))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.IList<global::Baseten.AuditLogEventTypeGroupV1>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.IList<global::Baseten.AuditLogSourceV1>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Baseten.ModelV1))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Baseten.ModelsV1))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.IList<global::Baseten.ModelV1>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Baseten.ModelsRequestV1))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Baseten.LibraryListingSourceV1))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Baseten.ModelArchiveSourceV1))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Baseten.CreateModelRequestV1))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Baseten.Source2), TypeInfoPropertyName = "Source22")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Baseten.CreateModelRequestV1SourceDiscriminator))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Baseten.CreateModelRequestV1SourceDiscriminatorKind), TypeInfoPropertyName = "CreateModelRequestV1SourceDiscriminatorKind2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Baseten.AutoscalingSettingsV1))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Baseten.DeploymentStatusV1), TypeInfoPropertyName = "DeploymentStatusV12")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Baseten.DeploymentV1))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Baseten.RequestBackpressureSettingsV1))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Baseten.CreatedModelDeploymentV1))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Baseten.ModelTombstoneV1))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Baseten.UpdateModelRequestV1))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Baseten.DeploymentsV1))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.IList<global::Baseten.DeploymentV1>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Baseten.DeploymentsRequestV1))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Baseten.DeploymentArchiveSourceV1))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Baseten.CreateModelDeploymentRequestV1))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Baseten.CreateModelDeploymentRequestV1SourceDiscriminator))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Baseten.CreateModelDeploymentRequestV1SourceDiscriminatorKind), TypeInfoPropertyName = "CreateModelDeploymentRequestV1SourceDiscriminatorKind2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Baseten.DeploymentTombstoneV1))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Baseten.UpdateDeploymentRequestV1))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Baseten.UpdateAutoscalingSettingsStatusV1), TypeInfoPropertyName = "UpdateAutoscalingSettingsStatusV12")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Baseten.UpdateAutoscalingSettingsResponseV1))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Baseten.PromotionEnvironmentSettingsUpdateV1))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Baseten.PromoteRequestV1))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Baseten.ActivateResponseV1))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Baseten.DeactivateResponseV1))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Baseten.RetryDeploymentResponseV1))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Baseten.HotLoadLoadingStateV1))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Baseten.HotLoadReplicaV1))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Baseten.HotLoadReplicaV1ReplicaStatus), TypeInfoPropertyName = "HotLoadReplicaV1ReplicaStatus2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Baseten.HotLoadStatusV1))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.IList<global::Baseten.HotLoadReplicaV1>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Baseten.HotLoadIncrementalSnapshotMetadataV1))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Baseten.HotLoadRequestV1))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Baseten.HotLoadResponseV1))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Baseten.DownloadDeploymentResponseV1))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Baseten.DeploymentConfigResponseV1))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Baseten.DeploymentConfigOutputFormat), TypeInfoPropertyName = "DeploymentConfigOutputFormat2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Baseten.GetDeploymentConfigRequestV1))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Baseten.LogLevelV1), TypeInfoPropertyName = "LogLevelV12")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Baseten.LogV1))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Baseten.GetLogsResponseV1))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.IList<global::Baseten.LogV1>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Baseten.SortOrderV1), TypeInfoPropertyName = "SortOrderV12")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Baseten.GetDeploymentLogsRequestV1))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Baseten.DeploymentPatchActionV1), TypeInfoPropertyName = "DeploymentPatchActionV12")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Baseten.DeploymentPatchOpConfigV1))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Baseten.DeploymentPatchOpEnvVarV1))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Baseten.DeploymentPatchOpExternalDataV1))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Baseten.DeploymentPatchOpModelCodeV1))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Baseten.DeploymentPatchOpPackageV1))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Baseten.DeploymentPatchOpPythonRequirementV1))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Baseten.DeploymentPatchPointV1))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Baseten.CreateDeploymentPatchRequestV1))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.IList<global::Baseten.PatchOpsItem>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Baseten.PatchOpsItem), TypeInfoPropertyName = "PatchOpsItem2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Baseten.CreateDeploymentPatchRequestV1PatchOpDiscriminator))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Baseten.CreateDeploymentPatchRequestV1PatchOpDiscriminatorType), TypeInfoPropertyName = "CreateDeploymentPatchRequestV1PatchOpDiscriminatorType2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Baseten.DeploymentPatchPointWithHashV1))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Baseten.CreateDeploymentPatchResponseV1))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Baseten.GetDeploymentPatchesStateResponseV1))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Baseten.SyncDeploymentPatchesRequestV1))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Baseten.SyncDeploymentPatchesResponseV1))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Baseten.MetricDescriptorV1))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Baseten.MetricUnitHintV1), TypeInfoPropertyName = "MetricUnitHintV12")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Baseten.MetricKindV1), TypeInfoPropertyName = "MetricKindV12")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.IList<global::System.Collections.Generic.Dictionary<string, string>>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Baseten.MetricModeV1), TypeInfoPropertyName = "MetricModeV12")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Baseten.MetricValueSetV1))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.IList<global::System.Collections.Generic.IList<double?>>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.IList<double?>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Baseten.GetMetricsResponseV1))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.IList<global::Baseten.MetricDescriptorV1>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.IList<global::Baseten.MetricValueSetV1>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Baseten.GetDeploymentMetricsRequestV1))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Baseten.StartupAttemptV1))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Baseten.StartupOutcomeV1), TypeInfoPropertyName = "StartupOutcomeV12")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.IList<global::Baseten.StartupPhaseSummaryV1>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Baseten.StartupPhaseSummaryV1))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Baseten.StartupPhaseStatusV1), TypeInfoPropertyName = "StartupPhaseStatusV12")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Baseten.StartupPhaseV1), TypeInfoPropertyName = "StartupPhaseV12")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Baseten.StartupAttemptsV1))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.IList<global::Baseten.StartupAttemptV1>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Baseten.StartupSortFieldV1), TypeInfoPropertyName = "StartupSortFieldV12")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Baseten.GetStartupAttemptsRequestV1))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.IList<global::Baseten.StartupOutcomeV1>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Baseten.StartupPercentilesV1))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Baseten.StartupPhasePercentilesV1))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Baseten.StartupSummaryV1))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.IList<global::Baseten.StartupPhasePercentilesV1>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Baseten.GetStartupSummaryRequestV1))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Baseten.DeploymentReplicaStatusV1), TypeInfoPropertyName = "DeploymentReplicaStatusV12")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Baseten.DeploymentReplicaV1))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Baseten.DeploymentReplicasV1))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.IList<global::Baseten.DeploymentReplicaV1>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Baseten.DeploymentReplicasRequestV1))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.IList<global::Baseten.DeploymentReplicaStatusV1>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Baseten.TerminateReplicaResponseV1))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Baseten.SignSSHCertificateRequestV1))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Baseten.SignSSHCertificateResponseV1))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Baseten.AutoscalingScheduleSettingsV1))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Baseten.AutoscalingScheduleStateV1))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Baseten.AutoscalingScheduleV1))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Baseten.AutoscalingScheduleV1Cadence), TypeInfoPropertyName = "AutoscalingScheduleV1Cadence2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Baseten.EnvironmentAutoscalingSchedulesV1))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.IList<global::Baseten.SchedulesItem>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Baseten.SchedulesItem), TypeInfoPropertyName = "SchedulesItem2_3")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Baseten.OneTimeAutoscalingScheduleV1))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Baseten.EnvironmentAutoscalingSchedulesV1ScheduleDiscriminator))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Baseten.EnvironmentAutoscalingSchedulesV1ScheduleDiscriminatorCadence), TypeInfoPropertyName = "EnvironmentAutoscalingSchedulesV1ScheduleDiscriminatorCadence2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Baseten.EnvironmentTrafficRoutingV1))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.IList<global::Baseten.TrafficRoutingRuleV1>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Baseten.TrafficRoutingRuleV1))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Baseten.EnvironmentV1))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Baseten.InProgressPromotionV1))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Baseten.ModelPromotionSettingsV1))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Baseten.InProgressPromotionStatusV1), TypeInfoPropertyName = "InProgressPromotionStatusV12")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Baseten.RollingDeployConfigV1))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Baseten.TrafficRoutingRuleShadowSamplingModeV1), TypeInfoPropertyName = "TrafficRoutingRuleShadowSamplingModeV12")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.IList<global::Baseten.TrafficRoutingTargetV1>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Baseten.TrafficRoutingTargetV1))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Baseten.EnvironmentsV1))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.IList<global::Baseten.EnvironmentV1>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Baseten.UpdateModelPromotionSettingsV1))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Baseten.CreateEnvironmentRequestV1))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Baseten.EnvironmentTombstoneV1))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Baseten.TrafficRoutingRuleUpsertV1))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.IList<global::Baseten.TrafficRoutingTargetUpsertV1>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Baseten.TrafficRoutingTargetUpsertV1))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Baseten.UpdateTrafficRoutingSettingsV1))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.IList<global::Baseten.TrafficRoutingRuleUpsertV1>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Baseten.UpdateEnvironmentRequestV1))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Baseten.UpdateEnvironmentResponseV1))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Baseten.GetEnvironmentLogsRequestV1))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Baseten.GetEnvironmentMetricsRequestV1))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Baseten.PromoteToEnvironmentRequestV1))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Baseten.CancelPromotionStatusV1), TypeInfoPropertyName = "CancelPromotionStatusV12")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Baseten.CancelPromotionResponseV1))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Baseten.SignalPromotionResponseV1))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Baseten.ChainV1))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Baseten.ChainsV1))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.IList<global::Baseten.ChainV1>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Baseten.ChainTombstoneV1))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Baseten.ChainDeploymentV1))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.IList<global::Baseten.ChainletV1>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Baseten.ChainletV1))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Baseten.ChainDeploymentsV1))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.IList<global::Baseten.ChainDeploymentV1>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Baseten.ChainDeploymentTombstoneV1))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Baseten.ChainletEnvironmentSettingsRequestV1))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Baseten.CreateChainEnvironmentRequestV1))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.IList<global::Baseten.ChainletEnvironmentSettingsRequestV1>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Baseten.ChainletEnvironmentSettingsV1))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Baseten.PromotionSettingsV1))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Baseten.ChainEnvironmentV1))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.IList<global::Baseten.ChainletEnvironmentSettingsV1>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Baseten.UpdateChainEnvironmentRequestV1))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Baseten.UpdateChainEnvironmentResponseV1))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Baseten.PromoteToChainEnvironmentRequestV1))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Baseten.ChainletEnvironmentAutoscalingSettingsUpdateV1))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Baseten.UpdateChainletEnvironmentAutoscalingSettingsRequestV1))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.IList<global::Baseten.ChainletEnvironmentAutoscalingSettingsUpdateV1>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Baseten.ChainletEnvironmentInstanceTypeUpdateV1))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Baseten.UpdateChainletEnvironmentInstanceTypeRequestV1))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.IList<global::Baseten.ChainletEnvironmentInstanceTypeUpdateV1>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Baseten.UpdateChainletEnvironmentInstanceTypeResponseV1))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Baseten.UpsertTrainingProjectV1))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Baseten.UpsertTrainingProjectRequestV1))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Baseten.CheckpointSyncStatus), TypeInfoPropertyName = "CheckpointSyncStatus2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Baseten.TrainingBDNConfigResponseV1))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.IList<global::Baseten.TrainingBDNMountResponseV1>))]
    internal sealed partial class SourceGenerationContextChunk0 : global::System.Text.Json.Serialization.JsonSerializerContext
    {
    }

    /// <summary>
    ///
    /// </summary>
    [global::System.Text.Json.Serialization.JsonSourceGenerationOptions(
        DefaultIgnoreCondition = global::System.Text.Json.Serialization.JsonIgnoreCondition.WhenWritingNull
    )]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Baseten.TrainingBDNMountResponseV1))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Baseten.TrainingBDNMountResponseV1UpdatePolicy), TypeInfoPropertyName = "TrainingBDNMountResponseV1UpdatePolicy2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Baseten.TrainingJobV1))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Baseten.TrainingProjectSummaryV1))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Baseten.UserV1))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Baseten.TrainingProjectV1))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Baseten.UpsertTrainingProjectResponseV1))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Baseten.ListTrainingProjectsResponseV1))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.IList<global::Baseten.TrainingProjectV1>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Baseten.ListTrainingProjectsRequestV1))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Baseten.ListTrainingJobsResponseV1))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.IList<global::Baseten.TrainingJobV1>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Baseten.ListTrainingJobsRequestV1))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Baseten.AuthMethod), TypeInfoPropertyName = "AuthMethod2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Baseten.AwsAssumeRoleDockerAuthV1))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Baseten.AwsIamDockerAuthV1))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Baseten.SecretReferenceV1))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Baseten.AwsOidcDockerAuthV1))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Baseten.BasetenLatestCheckpointConfig))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Baseten.BasetenNamedCheckpointConfig))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Baseten.CreateJobWeightConfigV1))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Baseten.TrainingWeightAuthV1))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Baseten.CreateTrainingJobAcceleratorV1))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Baseten.CreateTrainingJobCacheConfig))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Baseten.CreateTrainingJobCheckpointingConfig))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Baseten.CreateTrainingJobComputeV1))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Baseten.CreateTrainingJobFabricV1))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Baseten.CreateTrainingJobImageV1))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Baseten.DockerAuthV1))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Baseten.CreateTrainingJobOIDCConfigV1))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Baseten.CreateTrainingJobRuntimeV1))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Baseten.AnyOf<string, global::Baseten.SecretReferenceV1>), TypeInfoPropertyName = "AnyOfStringSecretReferenceV12")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.IList<global::Baseten.CreateTrainingJobS3Artifact>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Baseten.CreateTrainingJobS3Artifact))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Baseten.LoadCheckpointConfig))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Baseten.CreateTrainingJobV1))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Baseten.TrainingBDNConfigV1))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Baseten.TrussUserEnv))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Baseten.InteractiveSessionConfigV1))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.IList<global::Baseten.CreateJobWeightConfigV1>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Baseten.DockerAuthType), TypeInfoPropertyName = "DockerAuthType2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Baseten.GcpServiceAccountJsonDockerAuthV1))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Baseten.GcpOidcDockerAuthV1))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Baseten.RegistrySecretDockerAuthV1))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Baseten.GitInfo))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Baseten.V1InteractiveSessionTrigger), TypeInfoPropertyName = "V1InteractiveSessionTrigger2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.IList<global::Baseten.CheckpointsItem>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Baseten.CheckpointsItem), TypeInfoPropertyName = "CheckpointsItem2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Baseten.LoopsCheckpointConfig))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Baseten.LoadCheckpointConfigCheckpointDiscriminator))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Baseten.LoadCheckpointConfigCheckpointDiscriminatorTyp), TypeInfoPropertyName = "LoadCheckpointConfigCheckpointDiscriminatorTyp2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Baseten.LoopsCheckpointConfigTarget), TypeInfoPropertyName = "LoopsCheckpointConfigTarget2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.IList<global::Baseten.TrainingBDNMountV1>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Baseten.TrainingBDNMountV1))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Baseten.TrainingBDNMountV1UpdatePolicy), TypeInfoPropertyName = "TrainingBDNMountV1UpdatePolicy2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Baseten.CreateTrainingJobRequestV1))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Baseten.CreateTrainingJobResponseV1))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Baseten.TrainingJobTombstoneV1))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Baseten.GetTrainingJobResponseV1))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Baseten.UpdateTrainingJobRequestV1))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Baseten.UpdateTrainingJobResponseV1))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Baseten.DownloadTrainingJobResponseV1))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Baseten.RecreateTrainingJobResponseV1))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Baseten.GetTrainingJobLogsRequestV1))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Baseten.StorageMetricsV1))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.IList<global::Baseten.TrainingJobMetricV1>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Baseten.TrainingJobMetricV1))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Baseten.TrainingJobMetricsV1))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.Dictionary<string, global::System.Collections.Generic.IList<global::Baseten.TrainingJobMetricV1>>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Baseten.TrainingJobNodeMetricsV1))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Baseten.GetTrainingJobMetricsResponseV1))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.IList<global::Baseten.TrainingJobNodeMetricsV1>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Baseten.GetTrainingJobMetricsRequestV1))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Baseten.StopTrainingJobRequestV1))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Baseten.StopTrainingJobResponseV1))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Baseten.TrainingJobCheckpointV1))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Baseten.GetTrainingJobCheckpointsResponseV1))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.IList<global::Baseten.TrainingJobCheckpointV1>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Baseten.TrainingJobCheckpointTombstoneV1))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Baseten.SetTrainingJobCheckpointTtlRequestV1))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Baseten.CheckpointFile))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Baseten.GetTrainingJobCheckpointFilesResponseV1))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.IList<global::Baseten.CheckpointFile>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Baseten.GetTrainingJobCheckpointFilesRequestV1))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Baseten.AuthCodeV1))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Baseten.GetAuthCodesResponseV1))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.IList<global::Baseten.AuthCodeV1>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Baseten.PatchInteractiveSessionRequestV1))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Baseten.InteractiveSessionV1))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Baseten.PatchInteractiveSessionResponseV1))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Baseten.FileSummary))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Baseten.GetCacheSummaryResponseV1))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.IList<global::Baseten.FileSummary>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Baseten.TrainingProjectTombstoneV1))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Baseten.GetTrainingProjectResponseV1))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Baseten.OrderByV1))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Baseten.SearchTrainingJobsRequestV1))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.IList<global::Baseten.OrderByV1>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Baseten.SearchTrainingJobsResponseV1))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Baseten.EnablementDetailsV1))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Baseten.LoopsServerlessPricingV1))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Baseten.AnyOf<double?, string>), TypeInfoPropertyName = "AnyOfDoubleString2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Baseten.SupportedModelV1))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Baseten.GetLoopsCapabilitiesResponseV1))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.IList<global::Baseten.SupportedModelV1>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Baseten.LoopsUseCaseV1), TypeInfoPropertyName = "LoopsUseCaseV12")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Baseten.GetLoopsCapabilitiesQueryParamsV1))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Baseten.LoopsSessionV1))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Baseten.CreateLoopsSessionResponseV1))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Baseten.GetLoopsSessionResponseV1))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Baseten.LoopsRunStatusNameV1), TypeInfoPropertyName = "LoopsRunStatusNameV12")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Baseten.LoopsRunStatusV1))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Baseten.LoopsRunV1))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Baseten.LoopsSamplerV1))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Baseten.LoopsSamplerStatusV1))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Baseten.ListLoopsRunsResponseV1))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.IList<global::Baseten.LoopsRunV1>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Baseten.ListLoopsRunsQueryParamsV1))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Baseten.CreateLoopsRunRequestV1))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Baseten.CreateLoopsRunResponseV1))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Baseten.DeactivateLoopsRunResponseV1))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Baseten.LoopsCheckpointV1))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Baseten.LoopsLoRAConfigV1))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Baseten.TrainerCheckpointTarget), TypeInfoPropertyName = "TrainerCheckpointTarget2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Baseten.LoopsLoRAConfigV1ExpertLayout), TypeInfoPropertyName = "LoopsLoRAConfigV1ExpertLayout2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Baseten.DeleteLoopsRunResponseV1))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.IList<global::Baseten.LoopsCheckpointV1>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Baseten.GetLoopsRunResponseV1))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Baseten.LoopsPlacementScopeV1), TypeInfoPropertyName = "LoopsPlacementScopeV12")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Baseten.CreateLoopsTrainerRequestV1))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Baseten.ListLoopsSamplersResponseV1))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.IList<global::Baseten.LoopsSamplerV1>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Baseten.ListLoopsSamplersRequestV1))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Baseten.CreateLoopsSamplerRequestV1))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Baseten.CreateLoopsSamplerResponseV1))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Baseten.DeactivateLoopsSamplerResponseV1))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Baseten.GetLoopsSamplerResponseV1))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Baseten.ListLoopsCheckpointsResponseV1))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Baseten.ListLoopsCheckpointsQueryParamsV1))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Baseten.ValidateLoopsCheckpointRequestV1))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Baseten.ValidateLoopsCheckpointResponseV1))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Baseten.DeployLoopsCheckpointRequestV1))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Baseten.DeployLoopsCheckpointResponseV1))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Baseten.LoopsCheckpointTombstoneV1))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Baseten.LoopsCheckpointFilesResponseV1))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Baseten.GetLoopsCheckpointFilesRequestV1))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Baseten.LoopsCheckpointS3SourceV1))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Baseten.LoopsCheckpointVolumeSourceV1))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Baseten.LoopsCheckpointSourceResponseV1))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Baseten.Source4), TypeInfoPropertyName = "Source42")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Baseten.LoopsCheckpointSourceResponseV1SourceDiscriminator))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Baseten.LoopsCheckpointSourceResponseV1SourceDiscriminatorKind), TypeInfoPropertyName = "LoopsCheckpointSourceResponseV1SourceDiscriminatorKind2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Baseten.SetLoopsCheckpointTtlRequestV1))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Baseten.LoopsDeploymentStatusV1))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Baseten.Name), TypeInfoPropertyName = "Name2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Baseten.LoopsDeploymentV1))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Baseten.ListLoopsDeploymentsResponseV1))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.IList<global::Baseten.LoopsDeploymentV1>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Baseten.ListLoopsDeploymentsRequestV1))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Baseten.DeactivateLoopsDeploymentResponseV1))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Baseten.GetLoopsDeploymentResponseV1))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Baseten.LoopsDebugArchiveFilesResponseV1))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Baseten.GetLoopsDebugArchiveFilesRequestV1))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Baseten.GetLoopsDeploymentMetricsRequestV1))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Baseten.InferenceVolumeByStatusDatapointV1))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Baseten.LoopsDeploymentMetricsV1))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.IList<global::Baseten.ResponseTimeDatapointV1>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Baseten.ResponseTimeDatapointV1))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.IList<global::Baseten.InferenceVolumeByStatusDatapointV1>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.IList<global::Baseten.LoopsDeploymentNodeMetricsV1>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Baseten.LoopsDeploymentNodeMetricsV1))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Baseten.GetLoopsDeploymentMetricsResponseV1))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Baseten.GetLoopsDeploymentLogsRequestV1))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Baseten.TeamTrainingGpuCapacityItemV1))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Baseten.TrainingGpuCapacityItemV1))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Baseten.GetTrainingGpuCapacityResponseV1))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.IList<global::Baseten.TrainingGpuCapacityItemV1>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.IList<global::Baseten.TeamTrainingGpuCapacityItemV1>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Baseten.PatchTeamTrainingGpuCapacityRequestV1))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Baseten.PatchTeamTrainingGpuCapacityResponseV1))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Baseten.TrainingCheckpointTtlDefaultModeV1), TypeInfoPropertyName = "TrainingCheckpointTtlDefaultModeV12")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Baseten.TrainingCheckpointTtlPolicyV1))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Baseten.SetTrainingCheckpointTtlPolicyRequestV1))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Baseten.ActiveJobAtSubmitV1))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Baseten.CapacityAtSubmitV1))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Baseten.PendingJobAheadAtSubmitV1))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Baseten.QueueEventV1))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Baseten.GetTrainingJobQueueContextResponseV1))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.IList<global::Baseten.ActiveJobAtSubmitV1>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.IList<global::Baseten.PendingJobAheadAtSubmitV1>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.IList<global::Baseten.QueueEventV1>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Baseten.GetBlobCredentialsResponseV1))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Baseten.APIKeyCategory), TypeInfoPropertyName = "APIKeyCategory2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Baseten.CreateAPIKeyRequestV1))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Baseten.APIKeyV1))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Baseten.APIKeyInfoV1))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Baseten.APIKeyOwnerV1))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Baseten.APIKeysV1))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.IList<global::Baseten.APIKeyInfoV1>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Baseten.APIKeysRequestV1))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Baseten.APIKeyTombstoneV1))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Baseten.LimitTypeV1), TypeInfoPropertyName = "LimitTypeV12")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Baseten.ModelAPIOrgDetailsV1))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Baseten.ModelAPIRateLimitV1))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Baseten.RateLimitUnitV1), TypeInfoPropertyName = "RateLimitUnitV12")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Baseten.ModelAPIServiceTierV1), TypeInfoPropertyName = "ModelAPIServiceTierV12")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Baseten.ModelAPITeamDetailsV1))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.IList<global::Baseten.ModelAPIRateLimitV1>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Baseten.ModelAPIV1))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.IList<global::Baseten.ModelAPITeamDetailsV1>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Baseten.ModelAPIsResponseV1))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.IList<global::Baseten.ModelAPIV1>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Baseten.ModelAPIsRequestV1))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Baseten.ModelApisUsageBucketV1))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.IList<global::Baseten.ModelApisUsageResultV1>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Baseten.ModelApisUsageResultV1))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Baseten.ModelApisUsageResponseV1))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.IList<global::Baseten.ModelApisUsageBucketV1>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Baseten.BucketWidth), TypeInfoPropertyName = "BucketWidth2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Baseten.UsageDimensionV1), TypeInfoPropertyName = "UsageDimensionV12")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Baseten.ModelApisUsageRequestV1))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.IList<global::Baseten.UsageDimensionV1>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Baseten.GetModelAPIMetricsRequestV1))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Baseten.ModelAPIRequestV1))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Baseten.EgressRestrictionsV1))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Baseten.LLMMetricsEndpointRequestV1))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Baseten.LLMRuntimeV1))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Baseten.RuntimeOidcV1))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Baseten.CreateLLMModelRequestV1))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.IList<object>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Baseten.AnyOf<object, global::System.Collections.Generic.IList<string>>), TypeInfoPropertyName = "AnyOfObjectIListString2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Baseten.LLMModelHandleV1))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Baseten.CreateLLMModelVersionRequestV1))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Baseten.LibraryListingMetadataV1))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.IList<global::Baseten.LibraryListingModality>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Baseten.LibraryListingModality), TypeInfoPropertyName = "LibraryListingModality2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Baseten.LibraryListingV1))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Baseten.LibraryListingsV1))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.IList<global::Baseten.LibraryListingV1>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Baseten.CreateLibraryListingRequestV1))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Baseten.LibraryListingTombstoneV1))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Baseten.UpdateLibraryListingRequestV1))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Baseten.BenchmarkSnapshotV1))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Baseten.LLMBenchmarkMetricsV1))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Baseten.TTSBenchmarkMetricsV1))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Baseten.EmbeddingBenchmarkMetricsV1))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Baseten.LibraryListingVersionV1))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Baseten.LibraryListingVersionsV1))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.IList<global::Baseten.LibraryListingVersionV1>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Baseten.CreateLibraryListingVersionRequestV1))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Baseten.LibraryListingVersionTombstoneV1))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Baseten.UpdateLibraryListingVersionRequestV1))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Baseten.ModelApisCostBucketV1))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.IList<global::Baseten.ModelApisCostResultV1>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Baseten.ModelApisCostResultV1))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Baseten.ModelApisCostsResponseV1))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.IList<global::Baseten.ModelApisCostBucketV1>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Baseten.ModelApiCostDimensionV1), TypeInfoPropertyName = "ModelApiCostDimensionV12")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Baseten.ModelApisCostsRequestV1))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.IList<global::Baseten.ModelApiCostDimensionV1>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Baseten.BillableResourceV1))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Baseten.ResourceKind), TypeInfoPropertyName = "ResourceKind2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Baseten.ChainMetadataV1))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Baseten.DailyDedicatedUsageV1))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Baseten.DailyLoopsUsageV1))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Baseten.LoopsMeterUsageV1))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Baseten.DailyModelApiUsageV1))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Baseten.DailyTrainingUsageV1))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Baseten.DedicatedItemV1))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.IList<global::Baseten.DailyDedicatedUsageV1>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Baseten.DedicatedUsageV1))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.IList<global::Baseten.DedicatedItemV1>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Baseten.LoopsBaseModelItemV1))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.IList<global::Baseten.DailyLoopsUsageV1>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.IList<global::Baseten.LoopsResourceItemV1>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Baseten.LoopsResourceItemV1))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Baseten.LoopsUsageV1))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.IList<global::Baseten.LoopsBaseModelItemV1>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Baseten.ModelApiItemV1))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.IList<global::Baseten.DailyModelApiUsageV1>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Baseten.ModelApisUsageV1))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.IList<global::Baseten.ModelApiItemV1>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Baseten.TrainingItemV1))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.IList<global::Baseten.DailyTrainingUsageV1>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Baseten.TrainingUsageV1))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.IList<global::Baseten.TrainingItemV1>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Baseten.UsageSummaryV1))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Baseten.UsageSummaryRequestV1))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Baseten.ToolCallUsageBucketV1))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Baseten.ToolCallUsageResponseV1))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.IList<global::Baseten.ToolCallUsageBucketV1>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Baseten.ToolCallUsageDimensionV1), TypeInfoPropertyName = "ToolCallUsageDimensionV12")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Baseten.ToolCallUsageRequestV1))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.IList<global::Baseten.ToolCallUsageDimensionV1>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Baseten.UserInfoV1))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Baseten.UsersResponseV1))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.IList<global::Baseten.UserInfoV1>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Baseten.UsersRequestV1))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Baseten.AccessAssignmentV1))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Baseten.AccessGrantedViaV1), TypeInfoPropertyName = "AccessGrantedViaV12")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Baseten.AccessSubjectTypeV1), TypeInfoPropertyName = "AccessSubjectTypeV12")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.IList<global::Baseten.AccessResourceSetV1>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Baseten.AccessResourceSetV1))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.IList<global::Baseten.AccessResourceV1>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Baseten.AccessResourceV1))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Baseten.AccessResourceTypeV1), TypeInfoPropertyName = "AccessResourceTypeV12")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Baseten.EffectiveAccessGrantV1))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Baseten.EffectiveAccessPermissionV1))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.IList<global::Baseten.EffectiveAccessGrantV1>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Baseten.EffectiveAccessV1))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.IList<global::Baseten.AccessAssignmentV1>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.IList<global::Baseten.EffectiveAccessPermissionV1>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Baseten.AwsAssumeRoleV1))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Baseten.OrganizationInfoV1))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Baseten.UpdateOrganizationRequestV1))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Baseten.ServiceAccountPresetPermissionsV1))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Baseten.ServiceAccountPresetTypeV1), TypeInfoPropertyName = "ServiceAccountPresetTypeV12")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Baseten.ServiceAccountV1))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Baseten.ServiceAccountsV1))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.IList<global::Baseten.ServiceAccountV1>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Baseten.ServiceAccountsRequestV1))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Baseten.ServiceAccountPresetPermissionsRequestV1))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Baseten.CreateServiceAccountRequestV1))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Baseten.DeletedServiceAccountV1))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Baseten.UpdateServiceAccountRequestV1))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Baseten.PredefinedIdentityProviderKindV1), TypeInfoPropertyName = "PredefinedIdentityProviderKindV12")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Baseten.PredefinedIdentityProviderV1))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Baseten.PredefinedIdentityProvidersV1))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.IList<global::Baseten.PredefinedIdentityProviderV1>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Baseten.CustomIdentityProviderConfigV1))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Baseten.IdentityProviderJwksV1))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Baseten.IdentityProviderJwksTypeV1), TypeInfoPropertyName = "IdentityProviderJwksTypeV12")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Baseten.IdentityProviderV1))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Baseten.PredefinedIdentityProviderConfigV1))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Baseten.IdentityProvidersV1))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.IList<global::Baseten.IdentityProviderV1>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Baseten.IdentityProviderTypeV1), TypeInfoPropertyName = "IdentityProviderTypeV12")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Baseten.IdentityProvidersRequestV1))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Baseten.CreateCustomIdentityProviderConfigV1))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Baseten.RequestIdentityProviderJwksV1))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Baseten.CreatePredefinedIdentityProviderConfigV1))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Baseten.CreateIdentityProviderRequestV1))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Baseten.VerifyCustomIdentityProviderConfigV1))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Baseten.VerifyPredefinedIdentityProviderConfigV1))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Baseten.VerifyIdentityProviderRequestV1))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Baseten.VerificationV1))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Baseten.DeletedIdentityProviderV1))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Baseten.UpdateCustomIdentityProviderConfigV1))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Baseten.UpdateIdentityProviderRequestV1))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Baseten.AccessTrustRuleV1))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Baseten.AccessTrustRulesV1))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.IList<global::Baseten.AccessTrustRuleV1>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Baseten.AccessTrustRulesRequestV1))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Baseten.CreateAccessTrustRuleRequestV1))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Baseten.VerifyAccessTrustRuleRequestV1))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Baseten.DeletedAccessTrustRuleV1))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Baseten.UpdateAccessTrustRuleRequestV1))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Baseten.AccessPermissionCategoryV1))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.IList<global::Baseten.AccessResourceTypeV1>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Baseten.AccessPermissionV1))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.IList<global::Baseten.AccessRoleKindV1>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Baseten.AccessRoleKindV1), TypeInfoPropertyName = "AccessRoleKindV12")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Baseten.AccessPermissionsV1))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.IList<global::Baseten.AccessPermissionCategoryV1>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.IList<global::Baseten.AccessPermissionV1>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Baseten.AccessRoleV1))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Baseten.AccessRolesV1))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.IList<global::Baseten.AccessRoleV1>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Baseten.AccessRolesRequestV1))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Baseten.CreateAccessRoleRequestV1))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Baseten.AccessRoleDetailV1))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.IList<global::Baseten.AccessRoleDetailV1>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Baseten.AccessRoleTombstoneV1))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Baseten.DeleteAccessRoleRequestV1))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Baseten.AccessRoleRequestV1))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Baseten.UpdateAccessRoleRequestV1))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Baseten.AccessAssignmentsV1))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Baseten.AccessAssignmentsRequestV1))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Baseten.AccessResourceRequestV1))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Baseten.AccessResourceSetRequestV1))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.IList<global::Baseten.AccessResourceRequestV1>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Baseten.CreateAccessAssignmentRequestV1))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.IList<global::Baseten.AccessResourceSetRequestV1>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Baseten.AccessAssignmentTombstoneV1))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Baseten.AccessCheckV1))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Baseten.CheckAccessRequestV1))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.IList<global::Baseten.AccessCheckV1>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Baseten.AccessCheckDisallowedReasonV1), TypeInfoPropertyName = "AccessCheckDisallowedReasonV12")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Baseten.AccessCheckResultV1))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Baseten.CheckAccessResponseV1))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.IList<global::Baseten.AccessCheckResultV1>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Baseten.TokenExchangeRequestV1))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Baseten.TokenExchangeResponseV1))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Baseten.GatewayEventTokensV1))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Baseten.GatewayEventV1))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Baseten.GatewayEventsResponseV1))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.IList<global::Baseten.GatewayEventV1>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Baseten.GatewayEventsRequestV1))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Baseten.ExploreCostV1))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Baseten.ExploreCostValuesV1))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Baseten.ExploreMetadataAPIFormatsV1))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Baseten.ExploreMetadataV1))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Baseten.ExploreMetadataResponseV1))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.IList<global::Baseten.ExploreMetadataV1>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Baseten.ExploreMetadataRequestV1))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Baseten.CreateGridTokenRequestV1))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Baseten.GridTokenV1))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Baseten.GridRouteAliasKindV1), TypeInfoPropertyName = "GridRouteAliasKindV12")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Baseten.GridRouteAliasV1))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Baseten.GridRouteClassifierV1))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.IList<global::Baseten.GridRouteClassifierV1SupportedTradeoff>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Baseten.GridRouteClassifierV1SupportedTradeoff), TypeInfoPropertyName = "GridRouteClassifierV1SupportedTradeoff2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Baseten.GridRouteFallbackRuleV1))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.IList<global::Baseten.TargetsItem>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Baseten.TargetsItem), TypeInfoPropertyName = "TargetsItem2_3")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Baseten.GridRouteTargetBasetenModelAPIV1))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Baseten.GridRouteTargetConnectionV1))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Baseten.GridRouteTargetIntelligentV1))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Baseten.GridRouteFallbackRuleV1TargetDiscriminator))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Baseten.GridRouteFallbackRuleV1TargetDiscriminatorType), TypeInfoPropertyName = "GridRouteFallbackRuleV1TargetDiscriminatorType2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.IList<global::Baseten.ConditionsItem>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Baseten.ConditionsItem), TypeInfoPropertyName = "ConditionsItem2_3")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Baseten.GridRouteUpstreamErrorFallbackConditionV1))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Baseten.GridRouteFallbackRuleV1ConditionDiscriminator))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Baseten.GridRouteFallbackRuleV1ConditionDiscriminatorType), TypeInfoPropertyName = "GridRouteFallbackRuleV1ConditionDiscriminatorType2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Baseten.GridRouteFallbacksV1))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.IList<global::Baseten.GridRouteFallbackRuleV1>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Baseten.GridRouteMetadataV1))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.IList<global::Baseten.GridRouteMetadataV1ApiFormat>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Baseten.GridRouteMetadataV1ApiFormat), TypeInfoPropertyName = "GridRouteMetadataV1ApiFormat2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Baseten.GridRouteTargetIntelligentV1Tradeoff), TypeInfoPropertyName = "GridRouteTargetIntelligentV1Tradeoff2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Baseten.GridRouteV1))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.IList<global::Baseten.GridRouteAliasV1>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Baseten.Target), TypeInfoPropertyName = "Target2_3")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Baseten.GridRouteV1TargetDiscriminator))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Baseten.GridRouteV1TargetDiscriminatorType), TypeInfoPropertyName = "GridRouteV1TargetDiscriminatorType2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Baseten.GridRoutesResponseV1))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.IList<global::Baseten.GridRouteV1>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Baseten.GridRoutesRequestV1))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Baseten.UpsertGridRouteFallbackRuleV1))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.IList<global::Baseten.TargetsItem2>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Baseten.TargetsItem2), TypeInfoPropertyName = "TargetsItem22")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Baseten.UpsertGridRouteTargetBasetenModelAPIV1))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Baseten.UpsertGridRouteTargetConnectionV1))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Baseten.UpsertGridRouteTargetIntelligentV1))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Baseten.UpsertGridRouteFallbackRuleV1TargetDiscriminator))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Baseten.UpsertGridRouteFallbackRuleV1TargetDiscriminatorType), TypeInfoPropertyName = "UpsertGridRouteFallbackRuleV1TargetDiscriminatorType2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.IList<global::Baseten.ConditionsItem2>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Baseten.ConditionsItem2), TypeInfoPropertyName = "ConditionsItem22")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Baseten.UpsertGridRouteUpstreamErrorFallbackConditionV1))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Baseten.UpsertGridRouteFallbackRuleV1ConditionDiscriminator))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Baseten.UpsertGridRouteFallbackRuleV1ConditionDiscriminatorType), TypeInfoPropertyName = "UpsertGridRouteFallbackRuleV1ConditionDiscriminatorType2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Baseten.UpsertGridRouteFallbacksV1))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.IList<global::Baseten.UpsertGridRouteFallbackRuleV1>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Baseten.UpsertGridRouteTargetIntelligentV1Tradeoff), TypeInfoPropertyName = "UpsertGridRouteTargetIntelligentV1Tradeoff2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Baseten.CreateGridRouteRequestV1))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Baseten.Target2), TypeInfoPropertyName = "Target22")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Baseten.CreateGridRouteRequestV1TargetDiscriminator))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Baseten.CreateGridRouteRequestV1TargetDiscriminatorType), TypeInfoPropertyName = "CreateGridRouteRequestV1TargetDiscriminatorType2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Baseten.GridProviderV1), TypeInfoPropertyName = "GridProviderV12")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Baseten.GridRouteUsageBucketV1))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.IList<global::Baseten.GridRouteUsageResultV1>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Baseten.GridRouteUsageResultV1))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Baseten.GridRouteUsageHarnessV1), TypeInfoPropertyName = "GridRouteUsageHarnessV12")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Baseten.GridRouteUsageResponseV1))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.IList<global::Baseten.GridRouteUsageBucketV1>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Baseten.GridRouteUsageDimensionV1), TypeInfoPropertyName = "GridRouteUsageDimensionV12")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Baseten.GridRouteUsageRequestV1))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.IList<global::Baseten.GridRouteUsageDimensionV1>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.IList<global::Baseten.GridProviderV1>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.IList<global::Baseten.GridRouteUsageHarnessV1>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Baseten.GridRouteTombstoneV1))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Baseten.UpdateGridRouteRequestV1))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Baseten.GridHarnessDefaultsV1))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Baseten.GridHarnessModelsV1))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Baseten.GridHarnessModelV1))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Baseten.GridSettingSourceV1), TypeInfoPropertyName = "GridSettingSourceV12")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Baseten.GridTeamSpendLimitSettingV1))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Baseten.GridTeamSettingsV1))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Baseten.GridTeamSettingsRequestV1))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Baseten.UpdateGridHarnessDefaultsV1))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Baseten.UpdateGridHarnessModelsV1))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Baseten.UpdateGridTeamSpendLimitSettingV1))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Baseten.UpdateGridTeamSettingsRequestV1))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Baseten.GridEffectiveSpendLimitV1))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Baseten.GridSpendBlockedByV1), TypeInfoPropertyName = "GridSpendBlockedByV12")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Baseten.GridSpendLimitSettingV1))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Baseten.GridSpendLimitTeamDefaultV1))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Baseten.GridTeamUserSettingsV1))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Baseten.GridTeamUserSettingsListV1))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.IList<global::Baseten.GridTeamUserSettingsV1>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Baseten.GridTeamUserSettingsListRequestV1))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Baseten.UpdateGridSpendLimitSettingV1))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Baseten.UpdateGridUserSettingsRequestV1))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Baseten.GridConnectionAccessKeysAuthV1))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Baseten.GridConnectionAnthropicOidcAuthV1))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Baseten.GridConnectionOidcTrustV1))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Guid))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Baseten.GridConnectionApiKeyAuthV1))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Baseten.GridConnectionConfigAnthropicV1))]
    internal sealed partial class SourceGenerationContextChunk1 : global::System.Text.Json.Serialization.JsonSerializerContext
    {
    }

    /// <summary>
    ///
    /// </summary>
    [global::System.Text.Json.Serialization.JsonSourceGenerationOptions(
        DefaultIgnoreCondition = global::System.Text.Json.Serialization.JsonIgnoreCondition.WhenWritingNull
    )]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Baseten.Auth3), TypeInfoPropertyName = "Auth32")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Baseten.GridConnectionConfigAnthropicV1AuthDiscriminator))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Baseten.GridConnectionConfigAnthropicV1AuthDiscriminatorMethod), TypeInfoPropertyName = "GridConnectionConfigAnthropicV1AuthDiscriminatorMethod2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Baseten.GridConnectionConfigAzureV1))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Baseten.GridConnectionConfigBedrockV1))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Baseten.Auth2), TypeInfoPropertyName = "Auth22")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Baseten.GridConnectionConfigBedrockV1AuthDiscriminator))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Baseten.GridConnectionConfigBedrockV1AuthDiscriminatorMethod), TypeInfoPropertyName = "GridConnectionConfigBedrockV1AuthDiscriminatorMethod2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Baseten.GridConnectionConfigOpenAIV1))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Baseten.Auth), TypeInfoPropertyName = "Auth2_3")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Baseten.GridConnectionOpenAIOidcAuthV1))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Baseten.GridConnectionConfigOpenAIV1AuthDiscriminator))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Baseten.GridConnectionConfigOpenAIV1AuthDiscriminatorMethod), TypeInfoPropertyName = "GridConnectionConfigOpenAIV1AuthDiscriminatorMethod2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Baseten.GridConnectionConfigVertexV1))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Baseten.GridConnectionServiceAccountAuthV1))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Baseten.GridConnectionConfigXAIV1))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Baseten.GridConnectionV1))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Baseten.Config), TypeInfoPropertyName = "Config2_3")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Baseten.GridConnectionV1ConfigDiscriminator))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Baseten.GridConnectionV1ConfigDiscriminatorProvider), TypeInfoPropertyName = "GridConnectionV1ConfigDiscriminatorProvider2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Baseten.GridConnectionsResponseV1))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.IList<global::Baseten.GridConnectionV1>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Baseten.GridConnectionsRequestV1))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Baseten.UpsertGridConnectionAccessKeysAuthV1))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Baseten.UpsertGridConnectionAnthropicOidcAuthV1))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Baseten.UpsertGridConnectionApiKeyAuthV1))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Baseten.UpsertGridConnectionConfigAnthropicV1))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Baseten.Auth6), TypeInfoPropertyName = "Auth62")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Baseten.UpsertGridConnectionConfigAnthropicV1AuthDiscriminator))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Baseten.UpsertGridConnectionConfigAnthropicV1AuthDiscriminatorMethod), TypeInfoPropertyName = "UpsertGridConnectionConfigAnthropicV1AuthDiscriminatorMethod2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Baseten.UpsertGridConnectionConfigAzureV1))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Baseten.UpsertGridConnectionConfigBedrockV1))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Baseten.Auth5), TypeInfoPropertyName = "Auth52")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Baseten.UpsertGridConnectionConfigBedrockV1AuthDiscriminator))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Baseten.UpsertGridConnectionConfigBedrockV1AuthDiscriminatorMethod), TypeInfoPropertyName = "UpsertGridConnectionConfigBedrockV1AuthDiscriminatorMethod2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Baseten.UpsertGridConnectionConfigOpenAIV1))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Baseten.Auth4), TypeInfoPropertyName = "Auth42")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Baseten.UpsertGridConnectionOpenAIOidcAuthV1))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Baseten.UpsertGridConnectionConfigOpenAIV1AuthDiscriminator))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Baseten.UpsertGridConnectionConfigOpenAIV1AuthDiscriminatorMethod), TypeInfoPropertyName = "UpsertGridConnectionConfigOpenAIV1AuthDiscriminatorMethod2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Baseten.UpsertGridConnectionConfigVertexV1))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Baseten.UpsertGridConnectionServiceAccountAuthV1))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Baseten.UpsertGridConnectionConfigXAIV1))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Baseten.CreateGridConnectionRequestV1))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Baseten.Config2), TypeInfoPropertyName = "Config22")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Baseten.CreateGridConnectionRequestV1ConfigDiscriminator))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Baseten.CreateGridConnectionRequestV1ConfigDiscriminatorProvider), TypeInfoPropertyName = "CreateGridConnectionRequestV1ConfigDiscriminatorProvider2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Baseten.GridConnectionTombstoneV1))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Baseten.UpdateGridConnectionRequestV1))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Baseten.Config3), TypeInfoPropertyName = "Config32")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Baseten.UpdateGridConnectionRequestV1ConfigDiscriminator))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Baseten.UpdateGridConnectionRequestV1ConfigDiscriminatorProvider), TypeInfoPropertyName = "UpdateGridConnectionRequestV1ConfigDiscriminatorProvider2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Baseten.GridRouteClassifiersResponseV1))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.IList<global::Baseten.GridRouteClassifierV1>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Baseten.GridRouteClassifiersRequestV1))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Baseten.EndpointTargetV1))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Baseten.GatewayEndpointProviderV1), TypeInfoPropertyName = "GatewayEndpointProviderV12")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Baseten.VertexTargetConfigV1))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Baseten.EndpointV1))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Baseten.SharedEndpointRegionV1), TypeInfoPropertyName = "SharedEndpointRegionV12")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.IList<global::Baseten.EndpointTargetV1>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Baseten.EndpointsResponseV1))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.IList<global::Baseten.EndpointV1>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Baseten.EndpointTargetRequestV1))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Baseten.CreateEndpointRequestV1))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.IList<global::Baseten.EndpointTargetRequestV1>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Baseten.EndpointTombstoneV1))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Baseten.UpdateEndpointRequestV1))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Baseten.EffectiveModelConfigV1))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.IList<global::Baseten.EffectiveRateLimitV1>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Baseten.EffectiveRateLimitV1))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.IList<global::Baseten.EffectiveUsageLimitV1>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Baseten.EffectiveUsageLimitV1))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Baseten.UsageLimitUnitV1), TypeInfoPropertyName = "UsageLimitUnitV12")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Baseten.GroupHierarchyV1))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Baseten.LimitEnforcementV1), TypeInfoPropertyName = "LimitEnforcementV12")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Baseten.GroupMetadataV1))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Baseten.GroupV1))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.IList<global::Baseten.ModelConfigV1>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Baseten.ModelConfigV1))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.IList<global::Baseten.EffectiveModelConfigV1>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.IList<global::Baseten.RateLimitV1>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Baseten.RateLimitV1))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.IList<global::Baseten.UsageLimitV1>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Baseten.UsageLimitV1))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Baseten.GroupsResponseV1))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.IList<global::Baseten.GroupV1>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Baseten.CreateGroupHierarchyV1))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Baseten.CreateGroupRequestV1))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Baseten.UpdateGroupMetadataV1))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Baseten.UpdateGroupRequestV1))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Baseten.GatewayKeyInfoV1))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Baseten.KeysForGroupResponseV1))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.IList<global::Baseten.GatewayKeyInfoV1>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Baseten.CreateApiKeyForGroupRequestV1))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Baseten.CreateApiKeyForGroupResponseV1))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Baseten.RegisterAPIKeyRequestV1))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Baseten.RegisterAPIKeyResponseV1))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Baseten.SandboxLogsV1))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.IList<global::Baseten.SandboxLogEntryV1>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Baseten.SandboxLogEntryV1))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Baseten.SandboxMetricModeV1), TypeInfoPropertyName = "SandboxMetricModeV12")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Baseten.SandboxMetricNameV1), TypeInfoPropertyName = "SandboxMetricNameV12")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Baseten.SandboxMetricsV1))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.IList<global::Baseten.SandboxMetricDescriptorV1>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Baseten.SandboxMetricDescriptorV1))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.IList<global::Baseten.SandboxMetricValueSetV1>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Baseten.SandboxMetricValueSetV1))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Baseten.SandboxMetricDescriptorV1UnitHint), TypeInfoPropertyName = "SandboxMetricDescriptorV1UnitHint2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Baseten.SandboxMetricDescriptorV1Kind), TypeInfoPropertyName = "SandboxMetricDescriptorV1Kind2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Baseten.GetSandboxConfigurationResponseV1))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.IList<global::Baseten.SandboxRegionV1>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Baseten.SandboxRegionV1))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Baseten.SandboxRegionV1InfoGeneration), TypeInfoPropertyName = "SandboxRegionV1InfoGeneration2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Baseten.SandboxImageBuildLogV1))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Baseten.SandboxImageBuildLogsResponseV1))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.IList<global::Baseten.SandboxImageBuildLogV1>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Baseten.SandboxLifecycleV1))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.IList<global::Baseten.SandboxExpirationPolicyV1>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Baseten.SandboxExpirationPolicyV1), TypeInfoPropertyName = "SandboxExpirationPolicyV12")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Baseten.SandboxTTLIdleExpirationPolicyV1))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Baseten.SandboxTTLMaxAgeExpirationPolicyV1))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Baseten.SandboxDateExpirationPolicyV1))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Baseten.SandboxExpirationPolicyV1Discriminator))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Baseten.SandboxExpirationPolicyV1DiscriminatorType), TypeInfoPropertyName = "SandboxExpirationPolicyV1DiscriminatorType2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Baseten.SandboxTTLIdleExpirationPolicyV1Action), TypeInfoPropertyName = "SandboxTTLIdleExpirationPolicyV1Action2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Baseten.SandboxTTLIdleExpirationPolicyV1Type), TypeInfoPropertyName = "SandboxTTLIdleExpirationPolicyV1Type2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Baseten.SandboxTTLMaxAgeExpirationPolicyV1Action), TypeInfoPropertyName = "SandboxTTLMaxAgeExpirationPolicyV1Action2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Baseten.SandboxTTLMaxAgeExpirationPolicyV1Type), TypeInfoPropertyName = "SandboxTTLMaxAgeExpirationPolicyV1Type2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Baseten.SandboxDateExpirationPolicyV1Action), TypeInfoPropertyName = "SandboxDateExpirationPolicyV1Action2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Baseten.SandboxDateExpirationPolicyV1Type), TypeInfoPropertyName = "SandboxDateExpirationPolicyV1Type2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Baseten.SandboxEnvV1))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.IList<global::Baseten.SandboxPortV1>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Baseten.SandboxPortV1))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Baseten.SandboxPortV1Protocol), TypeInfoPropertyName = "SandboxPortV1Protocol2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Baseten.SandboxFilesystemV1))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Baseten.OneOf<string, int?>), TypeInfoPropertyName = "OneOfStringInt322")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Baseten.SandboxNetworkV1))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Baseten.SandboxFirewallConfigV1))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Baseten.SandboxProxyConfigV1))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.IList<global::Baseten.SandboxFirewallConfigV1Ruleset>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Baseten.SandboxFirewallConfigV1Ruleset), TypeInfoPropertyName = "SandboxFirewallConfigV1Ruleset2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.IList<global::Baseten.SandboxProxyTargetV1>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Baseten.SandboxProxyTargetV1))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Baseten.SandboxConfigurationV1))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.IList<global::Baseten.SandboxEnvV1>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.IList<global::Baseten.SandboxVolumeAttachmentV1>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Baseten.SandboxVolumeAttachmentV1))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Baseten.CreateSandboxRequestV1))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Baseten.UpdateSandboxRequestV1))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Baseten.ForkSandboxRequestV1))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Baseten.CreateSandboxSnapshotRequestV1))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Baseten.SandboxSnapshotStatusV1), TypeInfoPropertyName = "SandboxSnapshotStatusV12")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Baseten.SandboxSnapshotV1))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Baseten.ListSandboxSnapshotsResponseV1))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.IList<global::Baseten.SandboxSnapshotV1>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Baseten.SandboxApiPaginationV1))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Baseten.ForkSandboxSnapshotRequestV1))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Baseten.SandboxScheduleTypeV1), TypeInfoPropertyName = "SandboxScheduleTypeV12")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Baseten.SandboxScheduleInputV1))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Baseten.CreateSandboxScheduleRequestV1))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Baseten.UpdateSandboxScheduleRequestV1))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Baseten.SandboxScheduleV1))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Baseten.ListSandboxSchedulesResponseV1))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.IList<global::Baseten.SandboxScheduleV1>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Baseten.SandboxScheduleExecutionStatusV1), TypeInfoPropertyName = "SandboxScheduleExecutionStatusV12")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Baseten.SandboxScheduleExecutionV1))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Baseten.ListSandboxScheduleExecutionsResponseV1))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.IList<global::Baseten.SandboxScheduleExecutionV1>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Baseten.SandboxV1), TypeInfoPropertyName = "SandboxV12")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Baseten.SandboxV1Variant2))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Baseten.SandboxStatusV1), TypeInfoPropertyName = "SandboxStatusV12")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Baseten.ListSandboxesResponseV1))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.IList<global::Baseten.SandboxV1>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Baseten.ListSandboxImagesResponseV1))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.IList<global::Baseten.SandboxImageV1>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Baseten.SandboxImageV1))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Baseten.ListSandboxImageTagsResponseV1))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.IList<global::Baseten.SandboxImageTagV1>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Baseten.SandboxImageTagV1))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Baseten.SandboxImageStatusV1), TypeInfoPropertyName = "SandboxImageStatusV12")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Baseten.PushSandboxImageRequestV1))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Baseten.PushSandboxImageResponseV1))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Baseten.SandboxLibraryImageVolumeV1))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Baseten.SandboxLibraryImageCreationOptionsV1))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.IList<global::Baseten.SandboxLibraryImageVolumeV1>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Baseten.SandboxLibraryImageV1))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Baseten.ListSandboxLibraryImagesResponseV1))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.IList<global::Baseten.SandboxLibraryImageV1>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Baseten.CleanupSandboxImagesResponseV1))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Baseten.SandboxPreviewStatusV1), TypeInfoPropertyName = "SandboxPreviewStatusV12")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Baseten.SandboxPreviewConfigurationV1))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Baseten.CreateSandboxPreviewRequestV1), TypeInfoPropertyName = "CreateSandboxPreviewRequestV12")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Baseten.CreateSandboxPreviewRequestV1Variant2))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Baseten.UpdateSandboxPreviewRequestV1), TypeInfoPropertyName = "UpdateSandboxPreviewRequestV12")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Baseten.UpdateSandboxPreviewRequestV1Variant2))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Baseten.SandboxPreviewV1), TypeInfoPropertyName = "SandboxPreviewV12")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Baseten.SandboxPreviewV1Variant2))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Baseten.ListSandboxPreviewsResponseV1))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.IList<global::Baseten.SandboxPreviewV1>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Baseten.CreateSandboxPreviewTokenRequestV1))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Baseten.SandboxPreviewTokenV1))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Baseten.ListSandboxPreviewTokensResponseV1))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.IList<global::Baseten.SandboxPreviewTokenV1>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Baseten.SandboxVolumeStatusV1), TypeInfoPropertyName = "SandboxVolumeStatusV12")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Baseten.CreateSandboxVolumeRequestV1))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Baseten.UpdateSandboxVolumeRequestV1))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Baseten.SandboxVolumeV1))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Baseten.ListSandboxVolumesResponseV1))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.IList<global::Baseten.SandboxVolumeV1>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Baseten.DriveStatusV1), TypeInfoPropertyName = "DriveStatusV12")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Baseten.CreateDriveRequestV1))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Baseten.UpdateDriveRequestV1))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Baseten.DriveV1))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Baseten.ListDrivesResponseV1))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.IList<global::Baseten.DriveV1>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.IList<global::Baseten.SandboxMetricNameV1>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.IList<global::Baseten.SandboxVolumeStatusV1>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.IList<global::Baseten.DriveStatusV1>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Baseten.TelemetryExportTypeV1?), TypeInfoPropertyName = "NullableTelemetryExportTypeV12")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Baseten.TelemetryExportProtocolV1?), TypeInfoPropertyName = "NullableTelemetryExportProtocolV12")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Baseten.TelemetryExportMetricsTemporalityV1?), TypeInfoPropertyName = "NullableTelemetryExportMetricsTemporalityV12")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(bool?))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(int?))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.DateTime?))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(long?))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Baseten.VolumeHostingV1?), TypeInfoPropertyName = "NullableVolumeHostingV12")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Baseten.VolumeTokenScopeV1?), TypeInfoPropertyName = "NullableVolumeTokenScopeV12")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Baseten.VolumeSyncStatusV1?), TypeInfoPropertyName = "NullableVolumeSyncStatusV12")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Baseten.Source?), TypeInfoPropertyName = "NullableSource2_3")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Baseten.VolumeSyncV1SourceDiscriminatorType?), TypeInfoPropertyName = "NullableVolumeSyncV1SourceDiscriminatorType2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Baseten.Source3?), TypeInfoPropertyName = "NullableSource32")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Baseten.CreateVolumeSyncRequestV1SourceDiscriminatorType?), TypeInfoPropertyName = "NullableCreateVolumeSyncRequestV1SourceDiscriminatorType2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Baseten.TokenScopeV1?), TypeInfoPropertyName = "NullableTokenScopeV12")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Baseten.TeamEffectiveRoleV1?), TypeInfoPropertyName = "NullableTeamEffectiveRoleV12")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Baseten.TeamRoleV1?), TypeInfoPropertyName = "NullableTeamRoleV12")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(double?))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Baseten.AutoscalingScheduleUpsertV1Cadence?), TypeInfoPropertyName = "NullableAutoscalingScheduleUpsertV1Cadence2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Baseten.AutoscalingScheduleWeekdayV1?), TypeInfoPropertyName = "NullableAutoscalingScheduleWeekdayV12")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Baseten.PromotionCleanupStrategyV1?), TypeInfoPropertyName = "NullablePromotionCleanupStrategyV12")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Baseten.RequestBackpressurePolicyV1?), TypeInfoPropertyName = "NullableRequestBackpressurePolicyV12")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Baseten.RollingDeployStrategyV1?), TypeInfoPropertyName = "NullableRollingDeployStrategyV12")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Baseten.SchedulesItem2?), TypeInfoPropertyName = "NullableSchedulesItem22")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Baseten.UpdateAutoscalingScheduleSettingsV1ScheduleDiscriminatorCadence?), TypeInfoPropertyName = "NullableUpdateAutoscalingScheduleSettingsV1ScheduleDiscriminatorCadence2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Baseten.AuditLogActorTypeV1?), TypeInfoPropertyName = "NullableAuditLogActorTypeV12")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Baseten.AuditLogApiKeyRevocationReasonV1?), TypeInfoPropertyName = "NullableAuditLogApiKeyRevocationReasonV12")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Baseten.AuditLogApiKeyTypeV1?), TypeInfoPropertyName = "NullableAuditLogApiKeyTypeV12")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Baseten.AuditLogCheckpointDeletionReasonV1?), TypeInfoPropertyName = "NullableAuditLogCheckpointDeletionReasonV12")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Baseten.AuditLogCheckpointTtlDefaultModeV1?), TypeInfoPropertyName = "NullableAuditLogCheckpointTtlDefaultModeV12")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Baseten.AuditLogEventTypeV1?), TypeInfoPropertyName = "NullableAuditLogEventTypeV12")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Baseten.EventData?), TypeInfoPropertyName = "NullableEventData2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Baseten.AuditLogEntryV1EventDataDiscriminatorEventType?), TypeInfoPropertyName = "NullableAuditLogEntryV1EventDataDiscriminatorEventType2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Baseten.AuditLogSourceV1?), TypeInfoPropertyName = "NullableAuditLogSourceV12")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Baseten.AuditLogEventAutoscalingScheduleActionV1?), TypeInfoPropertyName = "NullableAuditLogEventAutoscalingScheduleActionV12")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Baseten.AuditLogLoopsScopeV1?), TypeInfoPropertyName = "NullableAuditLogLoopsScopeV12")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Baseten.AuditLogLoopsDeactivationReasonV1?), TypeInfoPropertyName = "NullableAuditLogLoopsDeactivationReasonV12")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Baseten.AuditLogPromotionControlActionV1?), TypeInfoPropertyName = "NullableAuditLogPromotionControlActionV12")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Baseten.AuditLogEventTelemetryExportCreatedV1ExportType?), TypeInfoPropertyName = "NullableAuditLogEventTelemetryExportCreatedV1ExportType2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Baseten.AuditLogEventTelemetryExportDeletedV1ExportType?), TypeInfoPropertyName = "NullableAuditLogEventTelemetryExportDeletedV1ExportType2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Baseten.AuditLogEventTelemetryExportUpdatedV1ExportType?), TypeInfoPropertyName = "NullableAuditLogEventTelemetryExportUpdatedV1ExportType2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Baseten.AuditLogTrainingLifecycleReasonV1?), TypeInfoPropertyName = "NullableAuditLogTrainingLifecycleReasonV12")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Baseten.V1InteractiveSessionProvider?), TypeInfoPropertyName = "NullableV1InteractiveSessionProvider2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Baseten.V1InteractiveSessionAuthProvider?), TypeInfoPropertyName = "NullableV1InteractiveSessionAuthProvider2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Baseten.AvailabilityModelV1?), TypeInfoPropertyName = "NullableAvailabilityModelV12")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Baseten.AuditLogEventTypeGroupV1?), TypeInfoPropertyName = "NullableAuditLogEventTypeGroupV12")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Baseten.AuditLogSortDirectionV1?), TypeInfoPropertyName = "NullableAuditLogSortDirectionV12")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Baseten.Source2?), TypeInfoPropertyName = "NullableSource22")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Baseten.CreateModelRequestV1SourceDiscriminatorKind?), TypeInfoPropertyName = "NullableCreateModelRequestV1SourceDiscriminatorKind2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Baseten.DeploymentStatusV1?), TypeInfoPropertyName = "NullableDeploymentStatusV12")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Baseten.CreateModelDeploymentRequestV1SourceDiscriminatorKind?), TypeInfoPropertyName = "NullableCreateModelDeploymentRequestV1SourceDiscriminatorKind2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Baseten.UpdateAutoscalingSettingsStatusV1?), TypeInfoPropertyName = "NullableUpdateAutoscalingSettingsStatusV12")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Baseten.HotLoadReplicaV1ReplicaStatus?), TypeInfoPropertyName = "NullableHotLoadReplicaV1ReplicaStatus2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Baseten.DeploymentConfigOutputFormat?), TypeInfoPropertyName = "NullableDeploymentConfigOutputFormat2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Baseten.LogLevelV1?), TypeInfoPropertyName = "NullableLogLevelV12")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Baseten.SortOrderV1?), TypeInfoPropertyName = "NullableSortOrderV12")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Baseten.DeploymentPatchActionV1?), TypeInfoPropertyName = "NullableDeploymentPatchActionV12")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Baseten.PatchOpsItem?), TypeInfoPropertyName = "NullablePatchOpsItem2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Baseten.CreateDeploymentPatchRequestV1PatchOpDiscriminatorType?), TypeInfoPropertyName = "NullableCreateDeploymentPatchRequestV1PatchOpDiscriminatorType2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Baseten.MetricUnitHintV1?), TypeInfoPropertyName = "NullableMetricUnitHintV12")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Baseten.MetricKindV1?), TypeInfoPropertyName = "NullableMetricKindV12")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Baseten.MetricModeV1?), TypeInfoPropertyName = "NullableMetricModeV12")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Baseten.StartupOutcomeV1?), TypeInfoPropertyName = "NullableStartupOutcomeV12")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Baseten.StartupPhaseStatusV1?), TypeInfoPropertyName = "NullableStartupPhaseStatusV12")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Baseten.StartupPhaseV1?), TypeInfoPropertyName = "NullableStartupPhaseV12")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Baseten.StartupSortFieldV1?), TypeInfoPropertyName = "NullableStartupSortFieldV12")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Baseten.DeploymentReplicaStatusV1?), TypeInfoPropertyName = "NullableDeploymentReplicaStatusV12")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Baseten.AutoscalingScheduleV1Cadence?), TypeInfoPropertyName = "NullableAutoscalingScheduleV1Cadence2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Baseten.SchedulesItem?), TypeInfoPropertyName = "NullableSchedulesItem2_3")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Baseten.EnvironmentAutoscalingSchedulesV1ScheduleDiscriminatorCadence?), TypeInfoPropertyName = "NullableEnvironmentAutoscalingSchedulesV1ScheduleDiscriminatorCadence2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Baseten.InProgressPromotionStatusV1?), TypeInfoPropertyName = "NullableInProgressPromotionStatusV12")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Baseten.TrafficRoutingRuleShadowSamplingModeV1?), TypeInfoPropertyName = "NullableTrafficRoutingRuleShadowSamplingModeV12")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Baseten.CancelPromotionStatusV1?), TypeInfoPropertyName = "NullableCancelPromotionStatusV12")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Baseten.CheckpointSyncStatus?), TypeInfoPropertyName = "NullableCheckpointSyncStatus2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Baseten.TrainingBDNMountResponseV1UpdatePolicy?), TypeInfoPropertyName = "NullableTrainingBDNMountResponseV1UpdatePolicy2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Baseten.AuthMethod?), TypeInfoPropertyName = "NullableAuthMethod2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Baseten.AnyOf<string, global::Baseten.SecretReferenceV1>?), TypeInfoPropertyName = "NullableAnyOfStringSecretReferenceV12")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Baseten.DockerAuthType?), TypeInfoPropertyName = "NullableDockerAuthType2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Baseten.V1InteractiveSessionTrigger?), TypeInfoPropertyName = "NullableV1InteractiveSessionTrigger2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Baseten.CheckpointsItem?), TypeInfoPropertyName = "NullableCheckpointsItem2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Baseten.LoadCheckpointConfigCheckpointDiscriminatorTyp?), TypeInfoPropertyName = "NullableLoadCheckpointConfigCheckpointDiscriminatorTyp2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Baseten.LoopsCheckpointConfigTarget?), TypeInfoPropertyName = "NullableLoopsCheckpointConfigTarget2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Baseten.TrainingBDNMountV1UpdatePolicy?), TypeInfoPropertyName = "NullableTrainingBDNMountV1UpdatePolicy2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Baseten.AnyOf<double?, string>?), TypeInfoPropertyName = "NullableAnyOfDoubleString2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Baseten.LoopsUseCaseV1?), TypeInfoPropertyName = "NullableLoopsUseCaseV12")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Baseten.LoopsRunStatusNameV1?), TypeInfoPropertyName = "NullableLoopsRunStatusNameV12")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Baseten.TrainerCheckpointTarget?), TypeInfoPropertyName = "NullableTrainerCheckpointTarget2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Baseten.LoopsLoRAConfigV1ExpertLayout?), TypeInfoPropertyName = "NullableLoopsLoRAConfigV1ExpertLayout2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Baseten.LoopsPlacementScopeV1?), TypeInfoPropertyName = "NullableLoopsPlacementScopeV12")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Baseten.Source4?), TypeInfoPropertyName = "NullableSource42")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Baseten.LoopsCheckpointSourceResponseV1SourceDiscriminatorKind?), TypeInfoPropertyName = "NullableLoopsCheckpointSourceResponseV1SourceDiscriminatorKind2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Baseten.Name?), TypeInfoPropertyName = "NullableName2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Baseten.TrainingCheckpointTtlDefaultModeV1?), TypeInfoPropertyName = "NullableTrainingCheckpointTtlDefaultModeV12")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Baseten.APIKeyCategory?), TypeInfoPropertyName = "NullableAPIKeyCategory2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Baseten.LimitTypeV1?), TypeInfoPropertyName = "NullableLimitTypeV12")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Baseten.RateLimitUnitV1?), TypeInfoPropertyName = "NullableRateLimitUnitV12")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Baseten.ModelAPIServiceTierV1?), TypeInfoPropertyName = "NullableModelAPIServiceTierV12")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Baseten.BucketWidth?), TypeInfoPropertyName = "NullableBucketWidth2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Baseten.UsageDimensionV1?), TypeInfoPropertyName = "NullableUsageDimensionV12")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Baseten.AnyOf<object, global::System.Collections.Generic.IList<string>>?), TypeInfoPropertyName = "NullableAnyOfObjectIListString2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Baseten.LibraryListingModality?), TypeInfoPropertyName = "NullableLibraryListingModality2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Baseten.ModelApiCostDimensionV1?), TypeInfoPropertyName = "NullableModelApiCostDimensionV12")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Baseten.ResourceKind?), TypeInfoPropertyName = "NullableResourceKind2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Baseten.ToolCallUsageDimensionV1?), TypeInfoPropertyName = "NullableToolCallUsageDimensionV12")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Baseten.AccessGrantedViaV1?), TypeInfoPropertyName = "NullableAccessGrantedViaV12")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Baseten.AccessSubjectTypeV1?), TypeInfoPropertyName = "NullableAccessSubjectTypeV12")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Baseten.AccessResourceTypeV1?), TypeInfoPropertyName = "NullableAccessResourceTypeV12")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Baseten.ServiceAccountPresetTypeV1?), TypeInfoPropertyName = "NullableServiceAccountPresetTypeV12")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Baseten.PredefinedIdentityProviderKindV1?), TypeInfoPropertyName = "NullablePredefinedIdentityProviderKindV12")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Baseten.IdentityProviderJwksTypeV1?), TypeInfoPropertyName = "NullableIdentityProviderJwksTypeV12")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Baseten.IdentityProviderTypeV1?), TypeInfoPropertyName = "NullableIdentityProviderTypeV12")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Baseten.AccessRoleKindV1?), TypeInfoPropertyName = "NullableAccessRoleKindV12")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Baseten.AccessCheckDisallowedReasonV1?), TypeInfoPropertyName = "NullableAccessCheckDisallowedReasonV12")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Baseten.GridRouteAliasKindV1?), TypeInfoPropertyName = "NullableGridRouteAliasKindV12")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Baseten.GridRouteClassifierV1SupportedTradeoff?), TypeInfoPropertyName = "NullableGridRouteClassifierV1SupportedTradeoff2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Baseten.TargetsItem?), TypeInfoPropertyName = "NullableTargetsItem2_3")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Baseten.GridRouteFallbackRuleV1TargetDiscriminatorType?), TypeInfoPropertyName = "NullableGridRouteFallbackRuleV1TargetDiscriminatorType2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Baseten.ConditionsItem?), TypeInfoPropertyName = "NullableConditionsItem2_3")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Baseten.GridRouteFallbackRuleV1ConditionDiscriminatorType?), TypeInfoPropertyName = "NullableGridRouteFallbackRuleV1ConditionDiscriminatorType2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Baseten.GridRouteMetadataV1ApiFormat?), TypeInfoPropertyName = "NullableGridRouteMetadataV1ApiFormat2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Baseten.GridRouteTargetIntelligentV1Tradeoff?), TypeInfoPropertyName = "NullableGridRouteTargetIntelligentV1Tradeoff2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Baseten.Target?), TypeInfoPropertyName = "NullableTarget2_3")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Baseten.GridRouteV1TargetDiscriminatorType?), TypeInfoPropertyName = "NullableGridRouteV1TargetDiscriminatorType2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Baseten.TargetsItem2?), TypeInfoPropertyName = "NullableTargetsItem22")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Baseten.UpsertGridRouteFallbackRuleV1TargetDiscriminatorType?), TypeInfoPropertyName = "NullableUpsertGridRouteFallbackRuleV1TargetDiscriminatorType2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Baseten.ConditionsItem2?), TypeInfoPropertyName = "NullableConditionsItem22")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Baseten.UpsertGridRouteFallbackRuleV1ConditionDiscriminatorType?), TypeInfoPropertyName = "NullableUpsertGridRouteFallbackRuleV1ConditionDiscriminatorType2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Baseten.UpsertGridRouteTargetIntelligentV1Tradeoff?), TypeInfoPropertyName = "NullableUpsertGridRouteTargetIntelligentV1Tradeoff2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Baseten.Target2?), TypeInfoPropertyName = "NullableTarget22")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Baseten.CreateGridRouteRequestV1TargetDiscriminatorType?), TypeInfoPropertyName = "NullableCreateGridRouteRequestV1TargetDiscriminatorType2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Baseten.GridProviderV1?), TypeInfoPropertyName = "NullableGridProviderV12")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Baseten.GridRouteUsageHarnessV1?), TypeInfoPropertyName = "NullableGridRouteUsageHarnessV12")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Baseten.GridRouteUsageDimensionV1?), TypeInfoPropertyName = "NullableGridRouteUsageDimensionV12")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Baseten.GridSettingSourceV1?), TypeInfoPropertyName = "NullableGridSettingSourceV12")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Baseten.GridSpendBlockedByV1?), TypeInfoPropertyName = "NullableGridSpendBlockedByV12")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Guid?))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Baseten.Auth3?), TypeInfoPropertyName = "NullableAuth32")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Baseten.GridConnectionConfigAnthropicV1AuthDiscriminatorMethod?), TypeInfoPropertyName = "NullableGridConnectionConfigAnthropicV1AuthDiscriminatorMethod2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Baseten.Auth2?), TypeInfoPropertyName = "NullableAuth22")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Baseten.GridConnectionConfigBedrockV1AuthDiscriminatorMethod?), TypeInfoPropertyName = "NullableGridConnectionConfigBedrockV1AuthDiscriminatorMethod2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Baseten.Auth?), TypeInfoPropertyName = "NullableAuth2_3")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Baseten.GridConnectionConfigOpenAIV1AuthDiscriminatorMethod?), TypeInfoPropertyName = "NullableGridConnectionConfigOpenAIV1AuthDiscriminatorMethod2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Baseten.Config?), TypeInfoPropertyName = "NullableConfig2_3")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Baseten.GridConnectionV1ConfigDiscriminatorProvider?), TypeInfoPropertyName = "NullableGridConnectionV1ConfigDiscriminatorProvider2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Baseten.Auth6?), TypeInfoPropertyName = "NullableAuth62")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Baseten.UpsertGridConnectionConfigAnthropicV1AuthDiscriminatorMethod?), TypeInfoPropertyName = "NullableUpsertGridConnectionConfigAnthropicV1AuthDiscriminatorMethod2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Baseten.Auth5?), TypeInfoPropertyName = "NullableAuth52")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Baseten.UpsertGridConnectionConfigBedrockV1AuthDiscriminatorMethod?), TypeInfoPropertyName = "NullableUpsertGridConnectionConfigBedrockV1AuthDiscriminatorMethod2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Baseten.Auth4?), TypeInfoPropertyName = "NullableAuth42")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Baseten.UpsertGridConnectionConfigOpenAIV1AuthDiscriminatorMethod?), TypeInfoPropertyName = "NullableUpsertGridConnectionConfigOpenAIV1AuthDiscriminatorMethod2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Baseten.Config2?), TypeInfoPropertyName = "NullableConfig22")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Baseten.CreateGridConnectionRequestV1ConfigDiscriminatorProvider?), TypeInfoPropertyName = "NullableCreateGridConnectionRequestV1ConfigDiscriminatorProvider2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Baseten.Config3?), TypeInfoPropertyName = "NullableConfig32")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Baseten.UpdateGridConnectionRequestV1ConfigDiscriminatorProvider?), TypeInfoPropertyName = "NullableUpdateGridConnectionRequestV1ConfigDiscriminatorProvider2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Baseten.GatewayEndpointProviderV1?), TypeInfoPropertyName = "NullableGatewayEndpointProviderV12")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Baseten.SharedEndpointRegionV1?), TypeInfoPropertyName = "NullableSharedEndpointRegionV12")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Baseten.UsageLimitUnitV1?), TypeInfoPropertyName = "NullableUsageLimitUnitV12")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Baseten.LimitEnforcementV1?), TypeInfoPropertyName = "NullableLimitEnforcementV12")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Baseten.SandboxMetricModeV1?), TypeInfoPropertyName = "NullableSandboxMetricModeV12")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Baseten.SandboxMetricNameV1?), TypeInfoPropertyName = "NullableSandboxMetricNameV12")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Baseten.SandboxMetricDescriptorV1UnitHint?), TypeInfoPropertyName = "NullableSandboxMetricDescriptorV1UnitHint2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Baseten.SandboxMetricDescriptorV1Kind?), TypeInfoPropertyName = "NullableSandboxMetricDescriptorV1Kind2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Baseten.SandboxRegionV1InfoGeneration?), TypeInfoPropertyName = "NullableSandboxRegionV1InfoGeneration2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Baseten.SandboxExpirationPolicyV1?), TypeInfoPropertyName = "NullableSandboxExpirationPolicyV12")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Baseten.SandboxExpirationPolicyV1DiscriminatorType?), TypeInfoPropertyName = "NullableSandboxExpirationPolicyV1DiscriminatorType2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Baseten.SandboxTTLIdleExpirationPolicyV1Action?), TypeInfoPropertyName = "NullableSandboxTTLIdleExpirationPolicyV1Action2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Baseten.SandboxTTLIdleExpirationPolicyV1Type?), TypeInfoPropertyName = "NullableSandboxTTLIdleExpirationPolicyV1Type2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Baseten.SandboxTTLMaxAgeExpirationPolicyV1Action?), TypeInfoPropertyName = "NullableSandboxTTLMaxAgeExpirationPolicyV1Action2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Baseten.SandboxTTLMaxAgeExpirationPolicyV1Type?), TypeInfoPropertyName = "NullableSandboxTTLMaxAgeExpirationPolicyV1Type2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Baseten.SandboxDateExpirationPolicyV1Action?), TypeInfoPropertyName = "NullableSandboxDateExpirationPolicyV1Action2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Baseten.SandboxDateExpirationPolicyV1Type?), TypeInfoPropertyName = "NullableSandboxDateExpirationPolicyV1Type2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Baseten.SandboxPortV1Protocol?), TypeInfoPropertyName = "NullableSandboxPortV1Protocol2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Baseten.OneOf<string, int?>?), TypeInfoPropertyName = "NullableOneOfStringInt322")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Baseten.SandboxFirewallConfigV1Ruleset?), TypeInfoPropertyName = "NullableSandboxFirewallConfigV1Ruleset2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Baseten.SandboxSnapshotStatusV1?), TypeInfoPropertyName = "NullableSandboxSnapshotStatusV12")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Baseten.SandboxScheduleTypeV1?), TypeInfoPropertyName = "NullableSandboxScheduleTypeV12")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Baseten.SandboxScheduleExecutionStatusV1?), TypeInfoPropertyName = "NullableSandboxScheduleExecutionStatusV12")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Baseten.SandboxV1?), TypeInfoPropertyName = "NullableSandboxV12")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Baseten.SandboxStatusV1?), TypeInfoPropertyName = "NullableSandboxStatusV12")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Baseten.SandboxImageStatusV1?), TypeInfoPropertyName = "NullableSandboxImageStatusV12")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Baseten.SandboxPreviewStatusV1?), TypeInfoPropertyName = "NullableSandboxPreviewStatusV12")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Baseten.CreateSandboxPreviewRequestV1?), TypeInfoPropertyName = "NullableCreateSandboxPreviewRequestV12")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Baseten.UpdateSandboxPreviewRequestV1?), TypeInfoPropertyName = "NullableUpdateSandboxPreviewRequestV12")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Baseten.SandboxPreviewV1?), TypeInfoPropertyName = "NullableSandboxPreviewV12")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Baseten.SandboxVolumeStatusV1?), TypeInfoPropertyName = "NullableSandboxVolumeStatusV12")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Baseten.DriveStatusV1?), TypeInfoPropertyName = "NullableDriveStatusV12")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.List<global::Baseten.TelemetryExportConfigV1>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.List<global::Baseten.VolumeTagV1>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.List<global::Baseten.VolumeV1>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.List<global::Baseten.VolumeTokenScopeV1>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.List<string>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.List<global::Baseten.VolumeSyncV1>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.List<global::Baseten.VolumeVersionV1>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.List<global::Baseten.TokenScopeV1>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.List<global::Baseten.SecretV1>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.List<global::Baseten.SecretDeploymentUsageV1>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.List<global::Baseten.EnvironmentGroupUserV1>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.List<global::Baseten.EnvironmentGroupV1>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.List<global::Baseten.TeamV1>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.List<global::Baseten.TeamUserAccessRoleV1>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.List<global::Baseten.TeamUserV1>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.List<global::Baseten.RegionV1>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.List<global::Baseten.InstanceTypeV1>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.List<global::Baseten.InstanceTypeWithPriceV1>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.List<global::Baseten.AutoscalingScheduleWeekdayV1>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.List<global::Baseten.SchedulesItem2>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.List<global::Baseten.AuditLogEventAutoscalingScheduleUpsertV1>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.List<global::Baseten.AuditLogEventAutoscalingScheduleChangeV1>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.List<global::Baseten.AuditLogEventDefaultRoleV1>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.List<global::Baseten.AuditLogEventRoleAssignmentResourceSetV1>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.List<global::Baseten.AuditLogEventRoleAssignmentResourceV1>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.List<global::Baseten.AuditLogEventInvitedUserTeamAssignmentV1>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.List<global::Baseten.AuditLogEntryV1>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.List<global::Baseten.AuditLogEventTypeGroupV1>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.List<global::Baseten.AuditLogSourceV1>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.List<global::Baseten.ModelV1>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.List<global::Baseten.DeploymentV1>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.List<global::Baseten.HotLoadReplicaV1>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.List<global::Baseten.LogV1>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.List<global::Baseten.PatchOpsItem>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.List<global::System.Collections.Generic.Dictionary<string, string>>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.List<global::System.Collections.Generic.List<double?>>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.List<double?>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.List<global::Baseten.MetricDescriptorV1>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.List<global::Baseten.MetricValueSetV1>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.List<global::Baseten.StartupPhaseSummaryV1>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.List<global::Baseten.StartupAttemptV1>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.List<global::Baseten.StartupOutcomeV1>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.List<global::Baseten.StartupPhasePercentilesV1>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.List<global::Baseten.DeploymentReplicaV1>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.List<global::Baseten.DeploymentReplicaStatusV1>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.List<global::Baseten.SchedulesItem>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.List<global::Baseten.TrafficRoutingRuleV1>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.List<global::Baseten.TrafficRoutingTargetV1>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.List<global::Baseten.EnvironmentV1>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.List<global::Baseten.TrafficRoutingTargetUpsertV1>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.List<global::Baseten.TrafficRoutingRuleUpsertV1>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.List<global::Baseten.ChainV1>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.List<global::Baseten.ChainletV1>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.List<global::Baseten.ChainDeploymentV1>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.List<global::Baseten.ChainletEnvironmentSettingsRequestV1>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.List<global::Baseten.ChainletEnvironmentSettingsV1>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.List<global::Baseten.ChainletEnvironmentAutoscalingSettingsUpdateV1>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.List<global::Baseten.ChainletEnvironmentInstanceTypeUpdateV1>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.List<global::Baseten.TrainingBDNMountResponseV1>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.List<global::Baseten.TrainingProjectV1>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.List<global::Baseten.TrainingJobV1>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.List<global::Baseten.CreateTrainingJobS3Artifact>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.List<global::Baseten.CreateJobWeightConfigV1>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.List<global::Baseten.CheckpointsItem>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.List<global::Baseten.TrainingBDNMountV1>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.List<global::Baseten.TrainingJobMetricV1>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.Dictionary<string, global::System.Collections.Generic.List<global::Baseten.TrainingJobMetricV1>>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.List<global::Baseten.TrainingJobNodeMetricsV1>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.List<global::Baseten.TrainingJobCheckpointV1>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.List<global::Baseten.CheckpointFile>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.List<global::Baseten.AuthCodeV1>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.List<global::Baseten.FileSummary>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.List<global::Baseten.OrderByV1>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.List<global::Baseten.SupportedModelV1>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.List<global::Baseten.LoopsRunV1>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.List<global::Baseten.LoopsCheckpointV1>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.List<global::Baseten.LoopsSamplerV1>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.List<global::Baseten.LoopsDeploymentV1>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.List<global::Baseten.ResponseTimeDatapointV1>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.List<global::Baseten.InferenceVolumeByStatusDatapointV1>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.List<global::Baseten.LoopsDeploymentNodeMetricsV1>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.List<global::Baseten.TrainingGpuCapacityItemV1>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.List<global::Baseten.TeamTrainingGpuCapacityItemV1>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.List<global::Baseten.ActiveJobAtSubmitV1>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.List<global::Baseten.PendingJobAheadAtSubmitV1>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.List<global::Baseten.QueueEventV1>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.List<global::Baseten.APIKeyInfoV1>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.List<global::Baseten.ModelAPIRateLimitV1>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.List<global::Baseten.ModelAPITeamDetailsV1>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.List<global::Baseten.ModelAPIV1>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.List<global::Baseten.ModelApisUsageResultV1>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.List<global::Baseten.ModelApisUsageBucketV1>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.List<global::Baseten.UsageDimensionV1>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Baseten.AnyOf<object, global::System.Collections.Generic.List<string>>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.List<global::Baseten.LibraryListingModality>))]
    internal sealed partial class SourceGenerationContextChunk2 : global::System.Text.Json.Serialization.JsonSerializerContext
    {
    }

    /// <summary>
    ///
    /// </summary>
    [global::System.Text.Json.Serialization.JsonSourceGenerationOptions(
        DefaultIgnoreCondition = global::System.Text.Json.Serialization.JsonIgnoreCondition.WhenWritingNull
    )]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.List<global::Baseten.LibraryListingV1>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.List<global::Baseten.LibraryListingVersionV1>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.List<global::Baseten.ModelApisCostResultV1>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.List<global::Baseten.ModelApisCostBucketV1>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.List<global::Baseten.ModelApiCostDimensionV1>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.List<global::Baseten.DailyDedicatedUsageV1>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.List<global::Baseten.DedicatedItemV1>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.List<global::Baseten.DailyLoopsUsageV1>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.List<global::Baseten.LoopsResourceItemV1>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.List<global::Baseten.LoopsBaseModelItemV1>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.List<global::Baseten.DailyModelApiUsageV1>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.List<global::Baseten.ModelApiItemV1>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.List<global::Baseten.DailyTrainingUsageV1>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.List<global::Baseten.TrainingItemV1>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.List<global::Baseten.ToolCallUsageBucketV1>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.List<global::Baseten.ToolCallUsageDimensionV1>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.List<global::Baseten.UserInfoV1>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.List<global::Baseten.AccessResourceSetV1>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.List<global::Baseten.AccessResourceV1>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.List<global::Baseten.EffectiveAccessGrantV1>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.List<global::Baseten.AccessAssignmentV1>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.List<global::Baseten.EffectiveAccessPermissionV1>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.List<global::Baseten.ServiceAccountV1>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.List<global::Baseten.PredefinedIdentityProviderV1>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.List<global::Baseten.IdentityProviderV1>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.List<global::Baseten.AccessTrustRuleV1>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.List<global::Baseten.AccessResourceTypeV1>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.List<global::Baseten.AccessRoleKindV1>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.List<global::Baseten.AccessPermissionCategoryV1>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.List<global::Baseten.AccessPermissionV1>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.List<global::Baseten.AccessRoleV1>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.List<global::Baseten.AccessRoleDetailV1>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.List<global::Baseten.AccessResourceRequestV1>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.List<global::Baseten.AccessResourceSetRequestV1>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.List<global::Baseten.AccessCheckV1>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.List<global::Baseten.AccessCheckResultV1>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.List<global::Baseten.GatewayEventV1>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.List<global::Baseten.ExploreMetadataV1>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.List<global::Baseten.GridRouteClassifierV1SupportedTradeoff>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.List<global::Baseten.TargetsItem>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.List<global::Baseten.ConditionsItem>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.List<global::Baseten.GridRouteFallbackRuleV1>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.List<global::Baseten.GridRouteMetadataV1ApiFormat>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.List<global::Baseten.GridRouteAliasV1>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.List<global::Baseten.GridRouteV1>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.List<global::Baseten.TargetsItem2>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.List<global::Baseten.ConditionsItem2>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.List<global::Baseten.UpsertGridRouteFallbackRuleV1>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.List<global::Baseten.GridRouteUsageResultV1>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.List<global::Baseten.GridRouteUsageBucketV1>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.List<global::Baseten.GridRouteUsageDimensionV1>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.List<global::Baseten.GridProviderV1>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.List<global::Baseten.GridRouteUsageHarnessV1>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.List<global::Baseten.GridTeamUserSettingsV1>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.List<global::Baseten.GridConnectionV1>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.List<global::Baseten.GridRouteClassifierV1>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.List<global::Baseten.EndpointTargetV1>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.List<global::Baseten.EndpointV1>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.List<global::Baseten.EndpointTargetRequestV1>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.List<global::Baseten.EffectiveRateLimitV1>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.List<global::Baseten.EffectiveUsageLimitV1>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.List<global::Baseten.ModelConfigV1>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.List<global::Baseten.EffectiveModelConfigV1>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.List<global::Baseten.RateLimitV1>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.List<global::Baseten.UsageLimitV1>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.List<global::Baseten.GroupV1>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.List<global::Baseten.GatewayKeyInfoV1>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.List<global::Baseten.SandboxLogEntryV1>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.List<global::Baseten.SandboxMetricDescriptorV1>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.List<global::Baseten.SandboxMetricValueSetV1>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.List<global::Baseten.SandboxRegionV1>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.List<global::Baseten.SandboxImageBuildLogV1>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.List<global::Baseten.SandboxExpirationPolicyV1>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.List<global::Baseten.SandboxPortV1>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.List<global::Baseten.SandboxFirewallConfigV1Ruleset>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.List<global::Baseten.SandboxProxyTargetV1>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.List<global::Baseten.SandboxEnvV1>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.List<global::Baseten.SandboxVolumeAttachmentV1>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.List<global::Baseten.SandboxSnapshotV1>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.List<global::Baseten.SandboxScheduleV1>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.List<global::Baseten.SandboxScheduleExecutionV1>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.List<global::Baseten.SandboxV1>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.List<global::Baseten.SandboxImageV1>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.List<global::Baseten.SandboxImageTagV1>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.List<global::Baseten.SandboxLibraryImageVolumeV1>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.List<global::Baseten.SandboxLibraryImageV1>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.List<global::Baseten.SandboxPreviewV1>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.List<global::Baseten.SandboxPreviewTokenV1>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.List<global::Baseten.SandboxVolumeV1>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.List<global::Baseten.DriveV1>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.List<global::Baseten.SandboxMetricNameV1>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.List<global::Baseten.SandboxVolumeStatusV1>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.List<global::Baseten.DriveStatusV1>))]
    internal sealed partial class SourceGenerationContextChunk3 : global::System.Text.Json.Serialization.JsonSerializerContext
    {
    }
    /// <summary>
    ///
    /// </summary>
    public sealed partial class SourceGenerationContext : global::System.Text.Json.Serialization.JsonSerializerContext
    {
        private static readonly global::System.Text.Json.Serialization.Metadata.IJsonTypeInfoResolver Resolver = new LazyChunkResolver();

        [global::System.ComponentModel.EditorBrowsable(global::System.ComponentModel.EditorBrowsableState.Never)]
        internal static global::System.Text.Json.Serialization.Metadata.IJsonTypeInfoResolver TypeInfoResolver => Resolver;


        private static readonly global::System.Text.Json.JsonSerializerOptions DefaultOptions = CreateDefaultOptions();

        /// <summary>
        ///
        /// </summary>
        public static SourceGenerationContext Default { get; } = new(DefaultOptions);

        private SourceGenerationContext(global::System.Text.Json.JsonSerializerOptions options)
            : base(options)
        {
        }

        /// <inheritdoc />
        protected override global::System.Text.Json.JsonSerializerOptions? GeneratedSerializerOptions => DefaultOptions;

        /// <inheritdoc />
        public override global::System.Text.Json.Serialization.Metadata.JsonTypeInfo? GetTypeInfo(global::System.Type type)
        {
            return Resolver.GetTypeInfo(type, Options);
        }

                internal static void AddConverters(global::System.Text.Json.JsonSerializerOptions options)
        {
            options.Converters.Add(new global::Baseten.JsonConverters.SourceJsonConverter());
            options.Converters.Add(new global::Baseten.JsonConverters.Source3JsonConverter());
            options.Converters.Add(new global::Baseten.JsonConverters.SchedulesItem2JsonConverter());
            options.Converters.Add(new global::Baseten.JsonConverters.EventDataJsonConverter());
            options.Converters.Add(new global::Baseten.JsonConverters.Source2JsonConverter());
            options.Converters.Add(new global::Baseten.JsonConverters.PatchOpsItemJsonConverter());
            options.Converters.Add(new global::Baseten.JsonConverters.SchedulesItemJsonConverter());
            options.Converters.Add(new global::Baseten.JsonConverters.CheckpointsItemJsonConverter());
            options.Converters.Add(new global::Baseten.JsonConverters.Source4JsonConverter());
            options.Converters.Add(new global::Baseten.JsonConverters.TargetsItemJsonConverter());
            options.Converters.Add(new global::Baseten.JsonConverters.ConditionsItemJsonConverter());
            options.Converters.Add(new global::Baseten.JsonConverters.TargetJsonConverter());
            options.Converters.Add(new global::Baseten.JsonConverters.TargetsItem2JsonConverter());
            options.Converters.Add(new global::Baseten.JsonConverters.ConditionsItem2JsonConverter());
            options.Converters.Add(new global::Baseten.JsonConverters.Target2JsonConverter());
            options.Converters.Add(new global::Baseten.JsonConverters.Auth3JsonConverter());
            options.Converters.Add(new global::Baseten.JsonConverters.Auth2JsonConverter());
            options.Converters.Add(new global::Baseten.JsonConverters.AuthJsonConverter());
            options.Converters.Add(new global::Baseten.JsonConverters.ConfigJsonConverter());
            options.Converters.Add(new global::Baseten.JsonConverters.Auth6JsonConverter());
            options.Converters.Add(new global::Baseten.JsonConverters.Auth5JsonConverter());
            options.Converters.Add(new global::Baseten.JsonConverters.Auth4JsonConverter());
            options.Converters.Add(new global::Baseten.JsonConverters.Config2JsonConverter());
            options.Converters.Add(new global::Baseten.JsonConverters.Config3JsonConverter());
            options.Converters.Add(new global::Baseten.JsonConverters.SandboxExpirationPolicyV1JsonConverter());
            options.Converters.Add(new global::Baseten.JsonConverters.SandboxV1JsonConverter());
            options.Converters.Add(new global::Baseten.JsonConverters.CreateSandboxPreviewRequestV1JsonConverter());
            options.Converters.Add(new global::Baseten.JsonConverters.UpdateSandboxPreviewRequestV1JsonConverter());
            options.Converters.Add(new global::Baseten.JsonConverters.SandboxPreviewV1JsonConverter());
            options.Converters.Add(new global::Baseten.JsonConverters.AnyOfJsonConverter<string, global::Baseten.SecretReferenceV1>());
            options.Converters.Add(new global::Baseten.JsonConverters.AnyOfJsonConverter<double?, string>());
            options.Converters.Add(new global::Baseten.JsonConverters.AnyOfJsonConverter<double?, string>());
            options.Converters.Add(new global::Baseten.JsonConverters.AnyOfJsonConverter<double?, string>());
            options.Converters.Add(new global::Baseten.JsonConverters.AnyOfJsonConverter<double?, string>());
            options.Converters.Add(new global::Baseten.JsonConverters.AnyOfJsonConverter<double?, string>());
            options.Converters.Add(new global::Baseten.JsonConverters.AnyOfJsonConverter<double?, string>());
            options.Converters.Add(new global::Baseten.JsonConverters.AnyOfJsonConverter<double?, string>());
            options.Converters.Add(new global::Baseten.JsonConverters.AnyOfJsonConverter<double?, string>());
            options.Converters.Add(new global::Baseten.JsonConverters.AnyOfJsonConverter<double?, string>());
            options.Converters.Add(new global::Baseten.JsonConverters.AnyOfJsonConverter<object, global::System.Collections.Generic.IList<string>>());
            options.Converters.Add(new global::Baseten.JsonConverters.AnyOfJsonConverter<object, global::System.Collections.Generic.IList<string>>());
            options.Converters.Add(new global::Baseten.JsonConverters.AnyOfJsonConverter<double?, string>());
            options.Converters.Add(new global::Baseten.JsonConverters.AnyOfJsonConverter<double?, string>());
            options.Converters.Add(new global::Baseten.JsonConverters.AnyOfJsonConverter<double?, string>());
            options.Converters.Add(new global::Baseten.JsonConverters.AnyOfJsonConverter<double?, string>());
            options.Converters.Add(new global::Baseten.JsonConverters.AnyOfJsonConverter<double?, string>());
            options.Converters.Add(new global::Baseten.JsonConverters.AnyOfJsonConverter<double?, string>());
            options.Converters.Add(new global::Baseten.JsonConverters.AnyOfJsonConverter<double?, string>());
            options.Converters.Add(new global::Baseten.JsonConverters.AnyOfJsonConverter<double?, string>());
            options.Converters.Add(new global::Baseten.JsonConverters.AnyOfJsonConverter<double?, string>());
            options.Converters.Add(new global::Baseten.JsonConverters.AnyOfJsonConverter<double?, string>());
            options.Converters.Add(new global::Baseten.JsonConverters.AnyOfJsonConverter<double?, string>());
            options.Converters.Add(new global::Baseten.JsonConverters.AnyOfJsonConverter<double?, string>());
            options.Converters.Add(new global::Baseten.JsonConverters.AnyOfJsonConverter<double?, string>());
            options.Converters.Add(new global::Baseten.JsonConverters.AnyOfJsonConverter<double?, string>());
            options.Converters.Add(new global::Baseten.JsonConverters.AnyOfJsonConverter<double?, string>());
            options.Converters.Add(new global::Baseten.JsonConverters.AnyOfJsonConverter<double?, string>());
            options.Converters.Add(new global::Baseten.JsonConverters.AnyOfJsonConverter<double?, string>());
            options.Converters.Add(new global::Baseten.JsonConverters.AnyOfJsonConverter<double?, string>());
            options.Converters.Add(new global::Baseten.JsonConverters.AnyOfJsonConverter<double?, string>());
            options.Converters.Add(new global::Baseten.JsonConverters.AnyOfJsonConverter<double?, string>());
            options.Converters.Add(new global::Baseten.JsonConverters.AnyOfJsonConverter<double?, string>());
            options.Converters.Add(new global::Baseten.JsonConverters.AnyOfJsonConverter<double?, string>());
            options.Converters.Add(new global::Baseten.JsonConverters.AnyOfJsonConverter<double?, string>());
            options.Converters.Add(new global::Baseten.JsonConverters.AnyOfJsonConverter<double?, string>());
            options.Converters.Add(new global::Baseten.JsonConverters.AnyOfJsonConverter<double?, string>());
            options.Converters.Add(new global::Baseten.JsonConverters.AnyOfJsonConverter<double?, string>());
            options.Converters.Add(new global::Baseten.JsonConverters.OneOfJsonConverter<string, int?>());
            options.Converters.Add(new global::Baseten.JsonConverters.OneOfJsonConverter<string, int?>());
            options.Converters.Add(new global::Baseten.JsonConverters.OneOfJsonConverter<string, int?>());
            options.Converters.Add(new global::Baseten.JsonConverters.OneOfJsonConverter<string, int?>());
            options.Converters.Add(new global::Baseten.JsonConverters.UnixTimestampJsonConverter());
            options.Converters.Add(new LazyEnumJsonConverterFactory());
        }

        private static global::System.Text.Json.JsonSerializerOptions CreateDefaultOptions()
        {
            var options = new global::System.Text.Json.JsonSerializerOptions
            {
                DefaultIgnoreCondition = global::System.Text.Json.Serialization.JsonIgnoreCondition.WhenWritingNull,
                TypeInfoResolver = Resolver,
            };
            AddConverters(options);

            return options;
        }


        private sealed class LazyEnumJsonConverterFactory : global::System.Text.Json.Serialization.JsonConverterFactory
        {
            public override bool CanConvert(global::System.Type typeToConvert)
            {
                return
                    typeToConvert == typeof(global::Baseten.TelemetryExportMetricsTemporalityV1)

                    || typeToConvert == typeof(global::Baseten.TelemetryExportMetricsTemporalityV1?)

                    || typeToConvert == typeof(global::Baseten.TelemetryExportProtocolV1)

                    || typeToConvert == typeof(global::Baseten.TelemetryExportProtocolV1?)

                    || typeToConvert == typeof(global::Baseten.TelemetryExportTypeV1)

                    || typeToConvert == typeof(global::Baseten.TelemetryExportTypeV1?)

                    || typeToConvert == typeof(global::Baseten.VolumeHostingV1)

                    || typeToConvert == typeof(global::Baseten.VolumeHostingV1?)

                    || typeToConvert == typeof(global::Baseten.VolumeTokenScopeV1)

                    || typeToConvert == typeof(global::Baseten.VolumeTokenScopeV1?)

                    || typeToConvert == typeof(global::Baseten.VolumeSyncStatusV1)

                    || typeToConvert == typeof(global::Baseten.VolumeSyncStatusV1?)

                    || typeToConvert == typeof(global::Baseten.VolumeSyncV1SourceDiscriminatorType)

                    || typeToConvert == typeof(global::Baseten.VolumeSyncV1SourceDiscriminatorType?)

                    || typeToConvert == typeof(global::Baseten.CreateVolumeSyncRequestV1SourceDiscriminatorType)

                    || typeToConvert == typeof(global::Baseten.CreateVolumeSyncRequestV1SourceDiscriminatorType?)

                    || typeToConvert == typeof(global::Baseten.TokenScopeV1)

                    || typeToConvert == typeof(global::Baseten.TokenScopeV1?)

                    || typeToConvert == typeof(global::Baseten.TeamEffectiveRoleV1)

                    || typeToConvert == typeof(global::Baseten.TeamEffectiveRoleV1?)

                    || typeToConvert == typeof(global::Baseten.TeamRoleV1)

                    || typeToConvert == typeof(global::Baseten.TeamRoleV1?)

                    || typeToConvert == typeof(global::Baseten.AutoscalingScheduleUpsertV1Cadence)

                    || typeToConvert == typeof(global::Baseten.AutoscalingScheduleUpsertV1Cadence?)

                    || typeToConvert == typeof(global::Baseten.AutoscalingScheduleWeekdayV1)

                    || typeToConvert == typeof(global::Baseten.AutoscalingScheduleWeekdayV1?)

                    || typeToConvert == typeof(global::Baseten.PromotionCleanupStrategyV1)

                    || typeToConvert == typeof(global::Baseten.PromotionCleanupStrategyV1?)

                    || typeToConvert == typeof(global::Baseten.RequestBackpressurePolicyV1)

                    || typeToConvert == typeof(global::Baseten.RequestBackpressurePolicyV1?)

                    || typeToConvert == typeof(global::Baseten.RollingDeployStrategyV1)

                    || typeToConvert == typeof(global::Baseten.RollingDeployStrategyV1?)

                    || typeToConvert == typeof(global::Baseten.UpdateAutoscalingScheduleSettingsV1ScheduleDiscriminatorCadence)

                    || typeToConvert == typeof(global::Baseten.UpdateAutoscalingScheduleSettingsV1ScheduleDiscriminatorCadence?)

                    || typeToConvert == typeof(global::Baseten.AuditLogActorTypeV1)

                    || typeToConvert == typeof(global::Baseten.AuditLogActorTypeV1?)

                    || typeToConvert == typeof(global::Baseten.AuditLogApiKeyRevocationReasonV1)

                    || typeToConvert == typeof(global::Baseten.AuditLogApiKeyRevocationReasonV1?)

                    || typeToConvert == typeof(global::Baseten.AuditLogApiKeyTypeV1)

                    || typeToConvert == typeof(global::Baseten.AuditLogApiKeyTypeV1?)

                    || typeToConvert == typeof(global::Baseten.AuditLogCheckpointDeletionReasonV1)

                    || typeToConvert == typeof(global::Baseten.AuditLogCheckpointDeletionReasonV1?)

                    || typeToConvert == typeof(global::Baseten.AuditLogCheckpointTtlDefaultModeV1)

                    || typeToConvert == typeof(global::Baseten.AuditLogCheckpointTtlDefaultModeV1?)

                    || typeToConvert == typeof(global::Baseten.AuditLogEntryV1EventDataDiscriminatorEventType)

                    || typeToConvert == typeof(global::Baseten.AuditLogEntryV1EventDataDiscriminatorEventType?)

                    || typeToConvert == typeof(global::Baseten.AuditLogEventAutoscalingScheduleActionV1)

                    || typeToConvert == typeof(global::Baseten.AuditLogEventAutoscalingScheduleActionV1?)

                    || typeToConvert == typeof(global::Baseten.AuditLogEventTelemetryExportCreatedV1ExportType)

                    || typeToConvert == typeof(global::Baseten.AuditLogEventTelemetryExportCreatedV1ExportType?)

                    || typeToConvert == typeof(global::Baseten.AuditLogEventTelemetryExportDeletedV1ExportType)

                    || typeToConvert == typeof(global::Baseten.AuditLogEventTelemetryExportDeletedV1ExportType?)

                    || typeToConvert == typeof(global::Baseten.AuditLogEventTelemetryExportUpdatedV1ExportType)

                    || typeToConvert == typeof(global::Baseten.AuditLogEventTelemetryExportUpdatedV1ExportType?)

                    || typeToConvert == typeof(global::Baseten.AuditLogEventTypeV1)

                    || typeToConvert == typeof(global::Baseten.AuditLogEventTypeV1?)

                    || typeToConvert == typeof(global::Baseten.AuditLogLoopsDeactivationReasonV1)

                    || typeToConvert == typeof(global::Baseten.AuditLogLoopsDeactivationReasonV1?)

                    || typeToConvert == typeof(global::Baseten.AuditLogLoopsScopeV1)

                    || typeToConvert == typeof(global::Baseten.AuditLogLoopsScopeV1?)

                    || typeToConvert == typeof(global::Baseten.AuditLogPromotionControlActionV1)

                    || typeToConvert == typeof(global::Baseten.AuditLogPromotionControlActionV1?)

                    || typeToConvert == typeof(global::Baseten.AuditLogSourceV1)

                    || typeToConvert == typeof(global::Baseten.AuditLogSourceV1?)

                    || typeToConvert == typeof(global::Baseten.AuditLogTrainingLifecycleReasonV1)

                    || typeToConvert == typeof(global::Baseten.AuditLogTrainingLifecycleReasonV1?)

                    || typeToConvert == typeof(global::Baseten.AvailabilityModelV1)

                    || typeToConvert == typeof(global::Baseten.AvailabilityModelV1?)

                    || typeToConvert == typeof(global::Baseten.V1InteractiveSessionAuthProvider)

                    || typeToConvert == typeof(global::Baseten.V1InteractiveSessionAuthProvider?)

                    || typeToConvert == typeof(global::Baseten.V1InteractiveSessionProvider)

                    || typeToConvert == typeof(global::Baseten.V1InteractiveSessionProvider?)

                    || typeToConvert == typeof(global::Baseten.AuditLogEventTypeGroupV1)

                    || typeToConvert == typeof(global::Baseten.AuditLogEventTypeGroupV1?)

                    || typeToConvert == typeof(global::Baseten.AuditLogSortDirectionV1)

                    || typeToConvert == typeof(global::Baseten.AuditLogSortDirectionV1?)

                    || typeToConvert == typeof(global::Baseten.CreateModelRequestV1SourceDiscriminatorKind)

                    || typeToConvert == typeof(global::Baseten.CreateModelRequestV1SourceDiscriminatorKind?)

                    || typeToConvert == typeof(global::Baseten.DeploymentStatusV1)

                    || typeToConvert == typeof(global::Baseten.DeploymentStatusV1?)

                    || typeToConvert == typeof(global::Baseten.CreateModelDeploymentRequestV1SourceDiscriminatorKind)

                    || typeToConvert == typeof(global::Baseten.CreateModelDeploymentRequestV1SourceDiscriminatorKind?)

                    || typeToConvert == typeof(global::Baseten.UpdateAutoscalingSettingsStatusV1)

                    || typeToConvert == typeof(global::Baseten.UpdateAutoscalingSettingsStatusV1?)

                    || typeToConvert == typeof(global::Baseten.HotLoadReplicaV1ReplicaStatus)

                    || typeToConvert == typeof(global::Baseten.HotLoadReplicaV1ReplicaStatus?)

                    || typeToConvert == typeof(global::Baseten.DeploymentConfigOutputFormat)

                    || typeToConvert == typeof(global::Baseten.DeploymentConfigOutputFormat?)

                    || typeToConvert == typeof(global::Baseten.LogLevelV1)

                    || typeToConvert == typeof(global::Baseten.LogLevelV1?)

                    || typeToConvert == typeof(global::Baseten.SortOrderV1)

                    || typeToConvert == typeof(global::Baseten.SortOrderV1?)

                    || typeToConvert == typeof(global::Baseten.DeploymentPatchActionV1)

                    || typeToConvert == typeof(global::Baseten.DeploymentPatchActionV1?)

                    || typeToConvert == typeof(global::Baseten.CreateDeploymentPatchRequestV1PatchOpDiscriminatorType)

                    || typeToConvert == typeof(global::Baseten.CreateDeploymentPatchRequestV1PatchOpDiscriminatorType?)

                    || typeToConvert == typeof(global::Baseten.MetricKindV1)

                    || typeToConvert == typeof(global::Baseten.MetricKindV1?)

                    || typeToConvert == typeof(global::Baseten.MetricModeV1)

                    || typeToConvert == typeof(global::Baseten.MetricModeV1?)

                    || typeToConvert == typeof(global::Baseten.MetricUnitHintV1)

                    || typeToConvert == typeof(global::Baseten.MetricUnitHintV1?)

                    || typeToConvert == typeof(global::Baseten.StartupOutcomeV1)

                    || typeToConvert == typeof(global::Baseten.StartupOutcomeV1?)

                    || typeToConvert == typeof(global::Baseten.StartupPhaseStatusV1)

                    || typeToConvert == typeof(global::Baseten.StartupPhaseStatusV1?)

                    || typeToConvert == typeof(global::Baseten.StartupPhaseV1)

                    || typeToConvert == typeof(global::Baseten.StartupPhaseV1?)

                    || typeToConvert == typeof(global::Baseten.StartupSortFieldV1)

                    || typeToConvert == typeof(global::Baseten.StartupSortFieldV1?)

                    || typeToConvert == typeof(global::Baseten.DeploymentReplicaStatusV1)

                    || typeToConvert == typeof(global::Baseten.DeploymentReplicaStatusV1?)

                    || typeToConvert == typeof(global::Baseten.AutoscalingScheduleV1Cadence)

                    || typeToConvert == typeof(global::Baseten.AutoscalingScheduleV1Cadence?)

                    || typeToConvert == typeof(global::Baseten.EnvironmentAutoscalingSchedulesV1ScheduleDiscriminatorCadence)

                    || typeToConvert == typeof(global::Baseten.EnvironmentAutoscalingSchedulesV1ScheduleDiscriminatorCadence?)

                    || typeToConvert == typeof(global::Baseten.InProgressPromotionStatusV1)

                    || typeToConvert == typeof(global::Baseten.InProgressPromotionStatusV1?)

                    || typeToConvert == typeof(global::Baseten.TrafficRoutingRuleShadowSamplingModeV1)

                    || typeToConvert == typeof(global::Baseten.TrafficRoutingRuleShadowSamplingModeV1?)

                    || typeToConvert == typeof(global::Baseten.CancelPromotionStatusV1)

                    || typeToConvert == typeof(global::Baseten.CancelPromotionStatusV1?)

                    || typeToConvert == typeof(global::Baseten.CheckpointSyncStatus)

                    || typeToConvert == typeof(global::Baseten.CheckpointSyncStatus?)

                    || typeToConvert == typeof(global::Baseten.TrainingBDNMountResponseV1UpdatePolicy)

                    || typeToConvert == typeof(global::Baseten.TrainingBDNMountResponseV1UpdatePolicy?)

                    || typeToConvert == typeof(global::Baseten.AuthMethod)

                    || typeToConvert == typeof(global::Baseten.AuthMethod?)

                    || typeToConvert == typeof(global::Baseten.DockerAuthType)

                    || typeToConvert == typeof(global::Baseten.DockerAuthType?)

                    || typeToConvert == typeof(global::Baseten.LoadCheckpointConfigCheckpointDiscriminatorTyp)

                    || typeToConvert == typeof(global::Baseten.LoadCheckpointConfigCheckpointDiscriminatorTyp?)

                    || typeToConvert == typeof(global::Baseten.LoopsCheckpointConfigTarget)

                    || typeToConvert == typeof(global::Baseten.LoopsCheckpointConfigTarget?)

                    || typeToConvert == typeof(global::Baseten.TrainingBDNMountV1UpdatePolicy)

                    || typeToConvert == typeof(global::Baseten.TrainingBDNMountV1UpdatePolicy?)

                    || typeToConvert == typeof(global::Baseten.V1InteractiveSessionTrigger)

                    || typeToConvert == typeof(global::Baseten.V1InteractiveSessionTrigger?)

                    || typeToConvert == typeof(global::Baseten.LoopsUseCaseV1)

                    || typeToConvert == typeof(global::Baseten.LoopsUseCaseV1?)

                    || typeToConvert == typeof(global::Baseten.LoopsRunStatusNameV1)

                    || typeToConvert == typeof(global::Baseten.LoopsRunStatusNameV1?)

                    || typeToConvert == typeof(global::Baseten.LoopsLoRAConfigV1ExpertLayout)

                    || typeToConvert == typeof(global::Baseten.LoopsLoRAConfigV1ExpertLayout?)

                    || typeToConvert == typeof(global::Baseten.TrainerCheckpointTarget)

                    || typeToConvert == typeof(global::Baseten.TrainerCheckpointTarget?)

                    || typeToConvert == typeof(global::Baseten.LoopsPlacementScopeV1)

                    || typeToConvert == typeof(global::Baseten.LoopsPlacementScopeV1?)

                    || typeToConvert == typeof(global::Baseten.LoopsCheckpointSourceResponseV1SourceDiscriminatorKind)

                    || typeToConvert == typeof(global::Baseten.LoopsCheckpointSourceResponseV1SourceDiscriminatorKind?)

                    || typeToConvert == typeof(global::Baseten.Name)

                    || typeToConvert == typeof(global::Baseten.Name?)

                    || typeToConvert == typeof(global::Baseten.TrainingCheckpointTtlDefaultModeV1)

                    || typeToConvert == typeof(global::Baseten.TrainingCheckpointTtlDefaultModeV1?)

                    || typeToConvert == typeof(global::Baseten.APIKeyCategory)

                    || typeToConvert == typeof(global::Baseten.APIKeyCategory?)

                    || typeToConvert == typeof(global::Baseten.LimitTypeV1)

                    || typeToConvert == typeof(global::Baseten.LimitTypeV1?)

                    || typeToConvert == typeof(global::Baseten.ModelAPIServiceTierV1)

                    || typeToConvert == typeof(global::Baseten.ModelAPIServiceTierV1?)

                    || typeToConvert == typeof(global::Baseten.RateLimitUnitV1)

                    || typeToConvert == typeof(global::Baseten.RateLimitUnitV1?)

                    || typeToConvert == typeof(global::Baseten.BucketWidth)

                    || typeToConvert == typeof(global::Baseten.BucketWidth?)

                    || typeToConvert == typeof(global::Baseten.UsageDimensionV1)

                    || typeToConvert == typeof(global::Baseten.UsageDimensionV1?)

                    || typeToConvert == typeof(global::Baseten.LibraryListingModality)

                    || typeToConvert == typeof(global::Baseten.LibraryListingModality?)

                    || typeToConvert == typeof(global::Baseten.ModelApiCostDimensionV1)

                    || typeToConvert == typeof(global::Baseten.ModelApiCostDimensionV1?)

                    || typeToConvert == typeof(global::Baseten.ResourceKind)

                    || typeToConvert == typeof(global::Baseten.ResourceKind?)

                    || typeToConvert == typeof(global::Baseten.ToolCallUsageDimensionV1)

                    || typeToConvert == typeof(global::Baseten.ToolCallUsageDimensionV1?)

                    || typeToConvert == typeof(global::Baseten.AccessGrantedViaV1)

                    || typeToConvert == typeof(global::Baseten.AccessGrantedViaV1?)

                    || typeToConvert == typeof(global::Baseten.AccessResourceTypeV1)

                    || typeToConvert == typeof(global::Baseten.AccessResourceTypeV1?)

                    || typeToConvert == typeof(global::Baseten.AccessSubjectTypeV1)

                    || typeToConvert == typeof(global::Baseten.AccessSubjectTypeV1?)

                    || typeToConvert == typeof(global::Baseten.ServiceAccountPresetTypeV1)

                    || typeToConvert == typeof(global::Baseten.ServiceAccountPresetTypeV1?)

                    || typeToConvert == typeof(global::Baseten.PredefinedIdentityProviderKindV1)

                    || typeToConvert == typeof(global::Baseten.PredefinedIdentityProviderKindV1?)

                    || typeToConvert == typeof(global::Baseten.IdentityProviderJwksTypeV1)

                    || typeToConvert == typeof(global::Baseten.IdentityProviderJwksTypeV1?)

                    || typeToConvert == typeof(global::Baseten.IdentityProviderTypeV1)

                    || typeToConvert == typeof(global::Baseten.IdentityProviderTypeV1?)

                    || typeToConvert == typeof(global::Baseten.AccessRoleKindV1)

                    || typeToConvert == typeof(global::Baseten.AccessRoleKindV1?)

                    || typeToConvert == typeof(global::Baseten.AccessCheckDisallowedReasonV1)

                    || typeToConvert == typeof(global::Baseten.AccessCheckDisallowedReasonV1?)

                    || typeToConvert == typeof(global::Baseten.GridRouteAliasKindV1)

                    || typeToConvert == typeof(global::Baseten.GridRouteAliasKindV1?)

                    || typeToConvert == typeof(global::Baseten.GridRouteClassifierV1SupportedTradeoff)

                    || typeToConvert == typeof(global::Baseten.GridRouteClassifierV1SupportedTradeoff?)

                    || typeToConvert == typeof(global::Baseten.GridRouteFallbackRuleV1TargetDiscriminatorType)

                    || typeToConvert == typeof(global::Baseten.GridRouteFallbackRuleV1TargetDiscriminatorType?)

                    || typeToConvert == typeof(global::Baseten.GridRouteFallbackRuleV1ConditionDiscriminatorType)

                    || typeToConvert == typeof(global::Baseten.GridRouteFallbackRuleV1ConditionDiscriminatorType?)

                    || typeToConvert == typeof(global::Baseten.GridRouteMetadataV1ApiFormat)

                    || typeToConvert == typeof(global::Baseten.GridRouteMetadataV1ApiFormat?)

                    || typeToConvert == typeof(global::Baseten.GridRouteTargetIntelligentV1Tradeoff)

                    || typeToConvert == typeof(global::Baseten.GridRouteTargetIntelligentV1Tradeoff?)

                    || typeToConvert == typeof(global::Baseten.GridRouteV1TargetDiscriminatorType)

                    || typeToConvert == typeof(global::Baseten.GridRouteV1TargetDiscriminatorType?)

                    || typeToConvert == typeof(global::Baseten.UpsertGridRouteFallbackRuleV1TargetDiscriminatorType)

                    || typeToConvert == typeof(global::Baseten.UpsertGridRouteFallbackRuleV1TargetDiscriminatorType?)

                    || typeToConvert == typeof(global::Baseten.UpsertGridRouteFallbackRuleV1ConditionDiscriminatorType)

                    || typeToConvert == typeof(global::Baseten.UpsertGridRouteFallbackRuleV1ConditionDiscriminatorType?)

                    || typeToConvert == typeof(global::Baseten.UpsertGridRouteTargetIntelligentV1Tradeoff)

                    || typeToConvert == typeof(global::Baseten.UpsertGridRouteTargetIntelligentV1Tradeoff?)

                    || typeToConvert == typeof(global::Baseten.CreateGridRouteRequestV1TargetDiscriminatorType)

                    || typeToConvert == typeof(global::Baseten.CreateGridRouteRequestV1TargetDiscriminatorType?)

                    || typeToConvert == typeof(global::Baseten.GridProviderV1)

                    || typeToConvert == typeof(global::Baseten.GridProviderV1?)

                    || typeToConvert == typeof(global::Baseten.GridRouteUsageHarnessV1)

                    || typeToConvert == typeof(global::Baseten.GridRouteUsageHarnessV1?)

                    || typeToConvert == typeof(global::Baseten.GridRouteUsageDimensionV1)

                    || typeToConvert == typeof(global::Baseten.GridRouteUsageDimensionV1?)

                    || typeToConvert == typeof(global::Baseten.GridSettingSourceV1)

                    || typeToConvert == typeof(global::Baseten.GridSettingSourceV1?)

                    || typeToConvert == typeof(global::Baseten.GridSpendBlockedByV1)

                    || typeToConvert == typeof(global::Baseten.GridSpendBlockedByV1?)

                    || typeToConvert == typeof(global::Baseten.GridConnectionConfigAnthropicV1AuthDiscriminatorMethod)

                    || typeToConvert == typeof(global::Baseten.GridConnectionConfigAnthropicV1AuthDiscriminatorMethod?)

                    || typeToConvert == typeof(global::Baseten.GridConnectionConfigBedrockV1AuthDiscriminatorMethod)

                    || typeToConvert == typeof(global::Baseten.GridConnectionConfigBedrockV1AuthDiscriminatorMethod?)

                    || typeToConvert == typeof(global::Baseten.GridConnectionConfigOpenAIV1AuthDiscriminatorMethod)

                    || typeToConvert == typeof(global::Baseten.GridConnectionConfigOpenAIV1AuthDiscriminatorMethod?)

                    || typeToConvert == typeof(global::Baseten.GridConnectionV1ConfigDiscriminatorProvider)

                    || typeToConvert == typeof(global::Baseten.GridConnectionV1ConfigDiscriminatorProvider?)

                    || typeToConvert == typeof(global::Baseten.UpsertGridConnectionConfigAnthropicV1AuthDiscriminatorMethod)

                    || typeToConvert == typeof(global::Baseten.UpsertGridConnectionConfigAnthropicV1AuthDiscriminatorMethod?)

                    || typeToConvert == typeof(global::Baseten.UpsertGridConnectionConfigBedrockV1AuthDiscriminatorMethod)

                    || typeToConvert == typeof(global::Baseten.UpsertGridConnectionConfigBedrockV1AuthDiscriminatorMethod?)

                    || typeToConvert == typeof(global::Baseten.UpsertGridConnectionConfigOpenAIV1AuthDiscriminatorMethod)

                    || typeToConvert == typeof(global::Baseten.UpsertGridConnectionConfigOpenAIV1AuthDiscriminatorMethod?)

                    || typeToConvert == typeof(global::Baseten.CreateGridConnectionRequestV1ConfigDiscriminatorProvider)

                    || typeToConvert == typeof(global::Baseten.CreateGridConnectionRequestV1ConfigDiscriminatorProvider?)

                    || typeToConvert == typeof(global::Baseten.UpdateGridConnectionRequestV1ConfigDiscriminatorProvider)

                    || typeToConvert == typeof(global::Baseten.UpdateGridConnectionRequestV1ConfigDiscriminatorProvider?)

                    || typeToConvert == typeof(global::Baseten.GatewayEndpointProviderV1)

                    || typeToConvert == typeof(global::Baseten.GatewayEndpointProviderV1?)

                    || typeToConvert == typeof(global::Baseten.SharedEndpointRegionV1)

                    || typeToConvert == typeof(global::Baseten.SharedEndpointRegionV1?)

                    || typeToConvert == typeof(global::Baseten.LimitEnforcementV1)

                    || typeToConvert == typeof(global::Baseten.LimitEnforcementV1?)

                    || typeToConvert == typeof(global::Baseten.UsageLimitUnitV1)

                    || typeToConvert == typeof(global::Baseten.UsageLimitUnitV1?)

                    || typeToConvert == typeof(global::Baseten.SandboxMetricModeV1)

                    || typeToConvert == typeof(global::Baseten.SandboxMetricModeV1?)

                    || typeToConvert == typeof(global::Baseten.SandboxMetricNameV1)

                    || typeToConvert == typeof(global::Baseten.SandboxMetricNameV1?)

                    || typeToConvert == typeof(global::Baseten.SandboxMetricDescriptorV1UnitHint)

                    || typeToConvert == typeof(global::Baseten.SandboxMetricDescriptorV1UnitHint?)

                    || typeToConvert == typeof(global::Baseten.SandboxMetricDescriptorV1Kind)

                    || typeToConvert == typeof(global::Baseten.SandboxMetricDescriptorV1Kind?)

                    || typeToConvert == typeof(global::Baseten.SandboxRegionV1InfoGeneration)

                    || typeToConvert == typeof(global::Baseten.SandboxRegionV1InfoGeneration?)

                    || typeToConvert == typeof(global::Baseten.SandboxExpirationPolicyV1DiscriminatorType)

                    || typeToConvert == typeof(global::Baseten.SandboxExpirationPolicyV1DiscriminatorType?)

                    || typeToConvert == typeof(global::Baseten.SandboxTTLIdleExpirationPolicyV1Action)

                    || typeToConvert == typeof(global::Baseten.SandboxTTLIdleExpirationPolicyV1Action?)

                    || typeToConvert == typeof(global::Baseten.SandboxTTLIdleExpirationPolicyV1Type)

                    || typeToConvert == typeof(global::Baseten.SandboxTTLIdleExpirationPolicyV1Type?)

                    || typeToConvert == typeof(global::Baseten.SandboxTTLMaxAgeExpirationPolicyV1Action)

                    || typeToConvert == typeof(global::Baseten.SandboxTTLMaxAgeExpirationPolicyV1Action?)

                    || typeToConvert == typeof(global::Baseten.SandboxTTLMaxAgeExpirationPolicyV1Type)

                    || typeToConvert == typeof(global::Baseten.SandboxTTLMaxAgeExpirationPolicyV1Type?)

                    || typeToConvert == typeof(global::Baseten.SandboxDateExpirationPolicyV1Action)

                    || typeToConvert == typeof(global::Baseten.SandboxDateExpirationPolicyV1Action?)

                    || typeToConvert == typeof(global::Baseten.SandboxDateExpirationPolicyV1Type)

                    || typeToConvert == typeof(global::Baseten.SandboxDateExpirationPolicyV1Type?)

                    || typeToConvert == typeof(global::Baseten.SandboxPortV1Protocol)

                    || typeToConvert == typeof(global::Baseten.SandboxPortV1Protocol?)

                    || typeToConvert == typeof(global::Baseten.SandboxFirewallConfigV1Ruleset)

                    || typeToConvert == typeof(global::Baseten.SandboxFirewallConfigV1Ruleset?)

                    || typeToConvert == typeof(global::Baseten.SandboxSnapshotStatusV1)

                    || typeToConvert == typeof(global::Baseten.SandboxSnapshotStatusV1?)

                    || typeToConvert == typeof(global::Baseten.SandboxScheduleTypeV1)

                    || typeToConvert == typeof(global::Baseten.SandboxScheduleTypeV1?)

                    || typeToConvert == typeof(global::Baseten.SandboxScheduleExecutionStatusV1)

                    || typeToConvert == typeof(global::Baseten.SandboxScheduleExecutionStatusV1?)

                    || typeToConvert == typeof(global::Baseten.SandboxStatusV1)

                    || typeToConvert == typeof(global::Baseten.SandboxStatusV1?)

                    || typeToConvert == typeof(global::Baseten.SandboxImageStatusV1)

                    || typeToConvert == typeof(global::Baseten.SandboxImageStatusV1?)

                    || typeToConvert == typeof(global::Baseten.SandboxPreviewStatusV1)

                    || typeToConvert == typeof(global::Baseten.SandboxPreviewStatusV1?)

                    || typeToConvert == typeof(global::Baseten.SandboxVolumeStatusV1)

                    || typeToConvert == typeof(global::Baseten.SandboxVolumeStatusV1?)

                    || typeToConvert == typeof(global::Baseten.DriveStatusV1)

                    || typeToConvert == typeof(global::Baseten.DriveStatusV1?);
            }

            public override global::System.Text.Json.Serialization.JsonConverter CreateConverter(
                global::System.Type typeToConvert,
                global::System.Text.Json.JsonSerializerOptions options)
            {
                if (typeToConvert == typeof(global::Baseten.TelemetryExportMetricsTemporalityV1))
                {
                    return new global::Baseten.JsonConverters.TelemetryExportMetricsTemporalityV1JsonConverter();
                }

                if (typeToConvert == typeof(global::Baseten.TelemetryExportMetricsTemporalityV1?))
                {
                    return new global::Baseten.JsonConverters.TelemetryExportMetricsTemporalityV1NullableJsonConverter();
                }

                if (typeToConvert == typeof(global::Baseten.TelemetryExportProtocolV1))
                {
                    return new global::Baseten.JsonConverters.TelemetryExportProtocolV1JsonConverter();
                }

                if (typeToConvert == typeof(global::Baseten.TelemetryExportProtocolV1?))
                {
                    return new global::Baseten.JsonConverters.TelemetryExportProtocolV1NullableJsonConverter();
                }

                if (typeToConvert == typeof(global::Baseten.TelemetryExportTypeV1))
                {
                    return new global::Baseten.JsonConverters.TelemetryExportTypeV1JsonConverter();
                }

                if (typeToConvert == typeof(global::Baseten.TelemetryExportTypeV1?))
                {
                    return new global::Baseten.JsonConverters.TelemetryExportTypeV1NullableJsonConverter();
                }

                if (typeToConvert == typeof(global::Baseten.VolumeHostingV1))
                {
                    return new global::Baseten.JsonConverters.VolumeHostingV1JsonConverter();
                }

                if (typeToConvert == typeof(global::Baseten.VolumeHostingV1?))
                {
                    return new global::Baseten.JsonConverters.VolumeHostingV1NullableJsonConverter();
                }

                if (typeToConvert == typeof(global::Baseten.VolumeTokenScopeV1))
                {
                    return new global::Baseten.JsonConverters.VolumeTokenScopeV1JsonConverter();
                }

                if (typeToConvert == typeof(global::Baseten.VolumeTokenScopeV1?))
                {
                    return new global::Baseten.JsonConverters.VolumeTokenScopeV1NullableJsonConverter();
                }

                if (typeToConvert == typeof(global::Baseten.VolumeSyncStatusV1))
                {
                    return new global::Baseten.JsonConverters.VolumeSyncStatusV1JsonConverter();
                }

                if (typeToConvert == typeof(global::Baseten.VolumeSyncStatusV1?))
                {
                    return new global::Baseten.JsonConverters.VolumeSyncStatusV1NullableJsonConverter();
                }

                if (typeToConvert == typeof(global::Baseten.VolumeSyncV1SourceDiscriminatorType))
                {
                    return new global::Baseten.JsonConverters.VolumeSyncV1SourceDiscriminatorTypeJsonConverter();
                }

                if (typeToConvert == typeof(global::Baseten.VolumeSyncV1SourceDiscriminatorType?))
                {
                    return new global::Baseten.JsonConverters.VolumeSyncV1SourceDiscriminatorTypeNullableJsonConverter();
                }

                if (typeToConvert == typeof(global::Baseten.CreateVolumeSyncRequestV1SourceDiscriminatorType))
                {
                    return new global::Baseten.JsonConverters.CreateVolumeSyncRequestV1SourceDiscriminatorTypeJsonConverter();
                }

                if (typeToConvert == typeof(global::Baseten.CreateVolumeSyncRequestV1SourceDiscriminatorType?))
                {
                    return new global::Baseten.JsonConverters.CreateVolumeSyncRequestV1SourceDiscriminatorTypeNullableJsonConverter();
                }

                if (typeToConvert == typeof(global::Baseten.TokenScopeV1))
                {
                    return new global::Baseten.JsonConverters.TokenScopeV1JsonConverter();
                }

                if (typeToConvert == typeof(global::Baseten.TokenScopeV1?))
                {
                    return new global::Baseten.JsonConverters.TokenScopeV1NullableJsonConverter();
                }

                if (typeToConvert == typeof(global::Baseten.TeamEffectiveRoleV1))
                {
                    return new global::Baseten.JsonConverters.TeamEffectiveRoleV1JsonConverter();
                }

                if (typeToConvert == typeof(global::Baseten.TeamEffectiveRoleV1?))
                {
                    return new global::Baseten.JsonConverters.TeamEffectiveRoleV1NullableJsonConverter();
                }

                if (typeToConvert == typeof(global::Baseten.TeamRoleV1))
                {
                    return new global::Baseten.JsonConverters.TeamRoleV1JsonConverter();
                }

                if (typeToConvert == typeof(global::Baseten.TeamRoleV1?))
                {
                    return new global::Baseten.JsonConverters.TeamRoleV1NullableJsonConverter();
                }

                if (typeToConvert == typeof(global::Baseten.AutoscalingScheduleUpsertV1Cadence))
                {
                    return new global::Baseten.JsonConverters.AutoscalingScheduleUpsertV1CadenceJsonConverter();
                }

                if (typeToConvert == typeof(global::Baseten.AutoscalingScheduleUpsertV1Cadence?))
                {
                    return new global::Baseten.JsonConverters.AutoscalingScheduleUpsertV1CadenceNullableJsonConverter();
                }

                if (typeToConvert == typeof(global::Baseten.AutoscalingScheduleWeekdayV1))
                {
                    return new global::Baseten.JsonConverters.AutoscalingScheduleWeekdayV1JsonConverter();
                }

                if (typeToConvert == typeof(global::Baseten.AutoscalingScheduleWeekdayV1?))
                {
                    return new global::Baseten.JsonConverters.AutoscalingScheduleWeekdayV1NullableJsonConverter();
                }

                if (typeToConvert == typeof(global::Baseten.PromotionCleanupStrategyV1))
                {
                    return new global::Baseten.JsonConverters.PromotionCleanupStrategyV1JsonConverter();
                }

                if (typeToConvert == typeof(global::Baseten.PromotionCleanupStrategyV1?))
                {
                    return new global::Baseten.JsonConverters.PromotionCleanupStrategyV1NullableJsonConverter();
                }

                if (typeToConvert == typeof(global::Baseten.RequestBackpressurePolicyV1))
                {
                    return new global::Baseten.JsonConverters.RequestBackpressurePolicyV1JsonConverter();
                }

                if (typeToConvert == typeof(global::Baseten.RequestBackpressurePolicyV1?))
                {
                    return new global::Baseten.JsonConverters.RequestBackpressurePolicyV1NullableJsonConverter();
                }

                if (typeToConvert == typeof(global::Baseten.RollingDeployStrategyV1))
                {
                    return new global::Baseten.JsonConverters.RollingDeployStrategyV1JsonConverter();
                }

                if (typeToConvert == typeof(global::Baseten.RollingDeployStrategyV1?))
                {
                    return new global::Baseten.JsonConverters.RollingDeployStrategyV1NullableJsonConverter();
                }

                if (typeToConvert == typeof(global::Baseten.UpdateAutoscalingScheduleSettingsV1ScheduleDiscriminatorCadence))
                {
                    return new global::Baseten.JsonConverters.UpdateAutoscalingScheduleSettingsV1ScheduleDiscriminatorCadenceJsonConverter();
                }

                if (typeToConvert == typeof(global::Baseten.UpdateAutoscalingScheduleSettingsV1ScheduleDiscriminatorCadence?))
                {
                    return new global::Baseten.JsonConverters.UpdateAutoscalingScheduleSettingsV1ScheduleDiscriminatorCadenceNullableJsonConverter();
                }

                if (typeToConvert == typeof(global::Baseten.AuditLogActorTypeV1))
                {
                    return new global::Baseten.JsonConverters.AuditLogActorTypeV1JsonConverter();
                }

                if (typeToConvert == typeof(global::Baseten.AuditLogActorTypeV1?))
                {
                    return new global::Baseten.JsonConverters.AuditLogActorTypeV1NullableJsonConverter();
                }

                if (typeToConvert == typeof(global::Baseten.AuditLogApiKeyRevocationReasonV1))
                {
                    return new global::Baseten.JsonConverters.AuditLogApiKeyRevocationReasonV1JsonConverter();
                }

                if (typeToConvert == typeof(global::Baseten.AuditLogApiKeyRevocationReasonV1?))
                {
                    return new global::Baseten.JsonConverters.AuditLogApiKeyRevocationReasonV1NullableJsonConverter();
                }

                if (typeToConvert == typeof(global::Baseten.AuditLogApiKeyTypeV1))
                {
                    return new global::Baseten.JsonConverters.AuditLogApiKeyTypeV1JsonConverter();
                }

                if (typeToConvert == typeof(global::Baseten.AuditLogApiKeyTypeV1?))
                {
                    return new global::Baseten.JsonConverters.AuditLogApiKeyTypeV1NullableJsonConverter();
                }

                if (typeToConvert == typeof(global::Baseten.AuditLogCheckpointDeletionReasonV1))
                {
                    return new global::Baseten.JsonConverters.AuditLogCheckpointDeletionReasonV1JsonConverter();
                }

                if (typeToConvert == typeof(global::Baseten.AuditLogCheckpointDeletionReasonV1?))
                {
                    return new global::Baseten.JsonConverters.AuditLogCheckpointDeletionReasonV1NullableJsonConverter();
                }

                if (typeToConvert == typeof(global::Baseten.AuditLogCheckpointTtlDefaultModeV1))
                {
                    return new global::Baseten.JsonConverters.AuditLogCheckpointTtlDefaultModeV1JsonConverter();
                }

                if (typeToConvert == typeof(global::Baseten.AuditLogCheckpointTtlDefaultModeV1?))
                {
                    return new global::Baseten.JsonConverters.AuditLogCheckpointTtlDefaultModeV1NullableJsonConverter();
                }

                if (typeToConvert == typeof(global::Baseten.AuditLogEntryV1EventDataDiscriminatorEventType))
                {
                    return new global::Baseten.JsonConverters.AuditLogEntryV1EventDataDiscriminatorEventTypeJsonConverter();
                }

                if (typeToConvert == typeof(global::Baseten.AuditLogEntryV1EventDataDiscriminatorEventType?))
                {
                    return new global::Baseten.JsonConverters.AuditLogEntryV1EventDataDiscriminatorEventTypeNullableJsonConverter();
                }

                if (typeToConvert == typeof(global::Baseten.AuditLogEventAutoscalingScheduleActionV1))
                {
                    return new global::Baseten.JsonConverters.AuditLogEventAutoscalingScheduleActionV1JsonConverter();
                }

                if (typeToConvert == typeof(global::Baseten.AuditLogEventAutoscalingScheduleActionV1?))
                {
                    return new global::Baseten.JsonConverters.AuditLogEventAutoscalingScheduleActionV1NullableJsonConverter();
                }

                if (typeToConvert == typeof(global::Baseten.AuditLogEventTelemetryExportCreatedV1ExportType))
                {
                    return new global::Baseten.JsonConverters.AuditLogEventTelemetryExportCreatedV1ExportTypeJsonConverter();
                }

                if (typeToConvert == typeof(global::Baseten.AuditLogEventTelemetryExportCreatedV1ExportType?))
                {
                    return new global::Baseten.JsonConverters.AuditLogEventTelemetryExportCreatedV1ExportTypeNullableJsonConverter();
                }

                if (typeToConvert == typeof(global::Baseten.AuditLogEventTelemetryExportDeletedV1ExportType))
                {
                    return new global::Baseten.JsonConverters.AuditLogEventTelemetryExportDeletedV1ExportTypeJsonConverter();
                }

                if (typeToConvert == typeof(global::Baseten.AuditLogEventTelemetryExportDeletedV1ExportType?))
                {
                    return new global::Baseten.JsonConverters.AuditLogEventTelemetryExportDeletedV1ExportTypeNullableJsonConverter();
                }

                if (typeToConvert == typeof(global::Baseten.AuditLogEventTelemetryExportUpdatedV1ExportType))
                {
                    return new global::Baseten.JsonConverters.AuditLogEventTelemetryExportUpdatedV1ExportTypeJsonConverter();
                }

                if (typeToConvert == typeof(global::Baseten.AuditLogEventTelemetryExportUpdatedV1ExportType?))
                {
                    return new global::Baseten.JsonConverters.AuditLogEventTelemetryExportUpdatedV1ExportTypeNullableJsonConverter();
                }

                if (typeToConvert == typeof(global::Baseten.AuditLogEventTypeV1))
                {
                    return new global::Baseten.JsonConverters.AuditLogEventTypeV1JsonConverter();
                }

                if (typeToConvert == typeof(global::Baseten.AuditLogEventTypeV1?))
                {
                    return new global::Baseten.JsonConverters.AuditLogEventTypeV1NullableJsonConverter();
                }

                if (typeToConvert == typeof(global::Baseten.AuditLogLoopsDeactivationReasonV1))
                {
                    return new global::Baseten.JsonConverters.AuditLogLoopsDeactivationReasonV1JsonConverter();
                }

                if (typeToConvert == typeof(global::Baseten.AuditLogLoopsDeactivationReasonV1?))
                {
                    return new global::Baseten.JsonConverters.AuditLogLoopsDeactivationReasonV1NullableJsonConverter();
                }

                if (typeToConvert == typeof(global::Baseten.AuditLogLoopsScopeV1))
                {
                    return new global::Baseten.JsonConverters.AuditLogLoopsScopeV1JsonConverter();
                }

                if (typeToConvert == typeof(global::Baseten.AuditLogLoopsScopeV1?))
                {
                    return new global::Baseten.JsonConverters.AuditLogLoopsScopeV1NullableJsonConverter();
                }

                if (typeToConvert == typeof(global::Baseten.AuditLogPromotionControlActionV1))
                {
                    return new global::Baseten.JsonConverters.AuditLogPromotionControlActionV1JsonConverter();
                }

                if (typeToConvert == typeof(global::Baseten.AuditLogPromotionControlActionV1?))
                {
                    return new global::Baseten.JsonConverters.AuditLogPromotionControlActionV1NullableJsonConverter();
                }

                if (typeToConvert == typeof(global::Baseten.AuditLogSourceV1))
                {
                    return new global::Baseten.JsonConverters.AuditLogSourceV1JsonConverter();
                }

                if (typeToConvert == typeof(global::Baseten.AuditLogSourceV1?))
                {
                    return new global::Baseten.JsonConverters.AuditLogSourceV1NullableJsonConverter();
                }

                if (typeToConvert == typeof(global::Baseten.AuditLogTrainingLifecycleReasonV1))
                {
                    return new global::Baseten.JsonConverters.AuditLogTrainingLifecycleReasonV1JsonConverter();
                }

                if (typeToConvert == typeof(global::Baseten.AuditLogTrainingLifecycleReasonV1?))
                {
                    return new global::Baseten.JsonConverters.AuditLogTrainingLifecycleReasonV1NullableJsonConverter();
                }

                if (typeToConvert == typeof(global::Baseten.AvailabilityModelV1))
                {
                    return new global::Baseten.JsonConverters.AvailabilityModelV1JsonConverter();
                }

                if (typeToConvert == typeof(global::Baseten.AvailabilityModelV1?))
                {
                    return new global::Baseten.JsonConverters.AvailabilityModelV1NullableJsonConverter();
                }

                if (typeToConvert == typeof(global::Baseten.V1InteractiveSessionAuthProvider))
                {
                    return new global::Baseten.JsonConverters.V1InteractiveSessionAuthProviderJsonConverter();
                }

                if (typeToConvert == typeof(global::Baseten.V1InteractiveSessionAuthProvider?))
                {
                    return new global::Baseten.JsonConverters.V1InteractiveSessionAuthProviderNullableJsonConverter();
                }

                if (typeToConvert == typeof(global::Baseten.V1InteractiveSessionProvider))
                {
                    return new global::Baseten.JsonConverters.V1InteractiveSessionProviderJsonConverter();
                }

                if (typeToConvert == typeof(global::Baseten.V1InteractiveSessionProvider?))
                {
                    return new global::Baseten.JsonConverters.V1InteractiveSessionProviderNullableJsonConverter();
                }

                if (typeToConvert == typeof(global::Baseten.AuditLogEventTypeGroupV1))
                {
                    return new global::Baseten.JsonConverters.AuditLogEventTypeGroupV1JsonConverter();
                }

                if (typeToConvert == typeof(global::Baseten.AuditLogEventTypeGroupV1?))
                {
                    return new global::Baseten.JsonConverters.AuditLogEventTypeGroupV1NullableJsonConverter();
                }

                if (typeToConvert == typeof(global::Baseten.AuditLogSortDirectionV1))
                {
                    return new global::Baseten.JsonConverters.AuditLogSortDirectionV1JsonConverter();
                }

                if (typeToConvert == typeof(global::Baseten.AuditLogSortDirectionV1?))
                {
                    return new global::Baseten.JsonConverters.AuditLogSortDirectionV1NullableJsonConverter();
                }

                if (typeToConvert == typeof(global::Baseten.CreateModelRequestV1SourceDiscriminatorKind))
                {
                    return new global::Baseten.JsonConverters.CreateModelRequestV1SourceDiscriminatorKindJsonConverter();
                }

                if (typeToConvert == typeof(global::Baseten.CreateModelRequestV1SourceDiscriminatorKind?))
                {
                    return new global::Baseten.JsonConverters.CreateModelRequestV1SourceDiscriminatorKindNullableJsonConverter();
                }

                if (typeToConvert == typeof(global::Baseten.DeploymentStatusV1))
                {
                    return new global::Baseten.JsonConverters.DeploymentStatusV1JsonConverter();
                }

                if (typeToConvert == typeof(global::Baseten.DeploymentStatusV1?))
                {
                    return new global::Baseten.JsonConverters.DeploymentStatusV1NullableJsonConverter();
                }

                if (typeToConvert == typeof(global::Baseten.CreateModelDeploymentRequestV1SourceDiscriminatorKind))
                {
                    return new global::Baseten.JsonConverters.CreateModelDeploymentRequestV1SourceDiscriminatorKindJsonConverter();
                }

                if (typeToConvert == typeof(global::Baseten.CreateModelDeploymentRequestV1SourceDiscriminatorKind?))
                {
                    return new global::Baseten.JsonConverters.CreateModelDeploymentRequestV1SourceDiscriminatorKindNullableJsonConverter();
                }

                if (typeToConvert == typeof(global::Baseten.UpdateAutoscalingSettingsStatusV1))
                {
                    return new global::Baseten.JsonConverters.UpdateAutoscalingSettingsStatusV1JsonConverter();
                }

                if (typeToConvert == typeof(global::Baseten.UpdateAutoscalingSettingsStatusV1?))
                {
                    return new global::Baseten.JsonConverters.UpdateAutoscalingSettingsStatusV1NullableJsonConverter();
                }

                if (typeToConvert == typeof(global::Baseten.HotLoadReplicaV1ReplicaStatus))
                {
                    return new global::Baseten.JsonConverters.HotLoadReplicaV1ReplicaStatusJsonConverter();
                }

                if (typeToConvert == typeof(global::Baseten.HotLoadReplicaV1ReplicaStatus?))
                {
                    return new global::Baseten.JsonConverters.HotLoadReplicaV1ReplicaStatusNullableJsonConverter();
                }

                if (typeToConvert == typeof(global::Baseten.DeploymentConfigOutputFormat))
                {
                    return new global::Baseten.JsonConverters.DeploymentConfigOutputFormatJsonConverter();
                }

                if (typeToConvert == typeof(global::Baseten.DeploymentConfigOutputFormat?))
                {
                    return new global::Baseten.JsonConverters.DeploymentConfigOutputFormatNullableJsonConverter();
                }

                if (typeToConvert == typeof(global::Baseten.LogLevelV1))
                {
                    return new global::Baseten.JsonConverters.LogLevelV1JsonConverter();
                }

                if (typeToConvert == typeof(global::Baseten.LogLevelV1?))
                {
                    return new global::Baseten.JsonConverters.LogLevelV1NullableJsonConverter();
                }

                if (typeToConvert == typeof(global::Baseten.SortOrderV1))
                {
                    return new global::Baseten.JsonConverters.SortOrderV1JsonConverter();
                }

                if (typeToConvert == typeof(global::Baseten.SortOrderV1?))
                {
                    return new global::Baseten.JsonConverters.SortOrderV1NullableJsonConverter();
                }

                if (typeToConvert == typeof(global::Baseten.DeploymentPatchActionV1))
                {
                    return new global::Baseten.JsonConverters.DeploymentPatchActionV1JsonConverter();
                }

                if (typeToConvert == typeof(global::Baseten.DeploymentPatchActionV1?))
                {
                    return new global::Baseten.JsonConverters.DeploymentPatchActionV1NullableJsonConverter();
                }

                if (typeToConvert == typeof(global::Baseten.CreateDeploymentPatchRequestV1PatchOpDiscriminatorType))
                {
                    return new global::Baseten.JsonConverters.CreateDeploymentPatchRequestV1PatchOpDiscriminatorTypeJsonConverter();
                }

                if (typeToConvert == typeof(global::Baseten.CreateDeploymentPatchRequestV1PatchOpDiscriminatorType?))
                {
                    return new global::Baseten.JsonConverters.CreateDeploymentPatchRequestV1PatchOpDiscriminatorTypeNullableJsonConverter();
                }

                if (typeToConvert == typeof(global::Baseten.MetricKindV1))
                {
                    return new global::Baseten.JsonConverters.MetricKindV1JsonConverter();
                }

                if (typeToConvert == typeof(global::Baseten.MetricKindV1?))
                {
                    return new global::Baseten.JsonConverters.MetricKindV1NullableJsonConverter();
                }

                if (typeToConvert == typeof(global::Baseten.MetricModeV1))
                {
                    return new global::Baseten.JsonConverters.MetricModeV1JsonConverter();
                }

                if (typeToConvert == typeof(global::Baseten.MetricModeV1?))
                {
                    return new global::Baseten.JsonConverters.MetricModeV1NullableJsonConverter();
                }

                if (typeToConvert == typeof(global::Baseten.MetricUnitHintV1))
                {
                    return new global::Baseten.JsonConverters.MetricUnitHintV1JsonConverter();
                }

                if (typeToConvert == typeof(global::Baseten.MetricUnitHintV1?))
                {
                    return new global::Baseten.JsonConverters.MetricUnitHintV1NullableJsonConverter();
                }

                if (typeToConvert == typeof(global::Baseten.StartupOutcomeV1))
                {
                    return new global::Baseten.JsonConverters.StartupOutcomeV1JsonConverter();
                }

                if (typeToConvert == typeof(global::Baseten.StartupOutcomeV1?))
                {
                    return new global::Baseten.JsonConverters.StartupOutcomeV1NullableJsonConverter();
                }

                if (typeToConvert == typeof(global::Baseten.StartupPhaseStatusV1))
                {
                    return new global::Baseten.JsonConverters.StartupPhaseStatusV1JsonConverter();
                }

                if (typeToConvert == typeof(global::Baseten.StartupPhaseStatusV1?))
                {
                    return new global::Baseten.JsonConverters.StartupPhaseStatusV1NullableJsonConverter();
                }

                if (typeToConvert == typeof(global::Baseten.StartupPhaseV1))
                {
                    return new global::Baseten.JsonConverters.StartupPhaseV1JsonConverter();
                }

                if (typeToConvert == typeof(global::Baseten.StartupPhaseV1?))
                {
                    return new global::Baseten.JsonConverters.StartupPhaseV1NullableJsonConverter();
                }

                if (typeToConvert == typeof(global::Baseten.StartupSortFieldV1))
                {
                    return new global::Baseten.JsonConverters.StartupSortFieldV1JsonConverter();
                }

                if (typeToConvert == typeof(global::Baseten.StartupSortFieldV1?))
                {
                    return new global::Baseten.JsonConverters.StartupSortFieldV1NullableJsonConverter();
                }

                if (typeToConvert == typeof(global::Baseten.DeploymentReplicaStatusV1))
                {
                    return new global::Baseten.JsonConverters.DeploymentReplicaStatusV1JsonConverter();
                }

                if (typeToConvert == typeof(global::Baseten.DeploymentReplicaStatusV1?))
                {
                    return new global::Baseten.JsonConverters.DeploymentReplicaStatusV1NullableJsonConverter();
                }

                if (typeToConvert == typeof(global::Baseten.AutoscalingScheduleV1Cadence))
                {
                    return new global::Baseten.JsonConverters.AutoscalingScheduleV1CadenceJsonConverter();
                }

                if (typeToConvert == typeof(global::Baseten.AutoscalingScheduleV1Cadence?))
                {
                    return new global::Baseten.JsonConverters.AutoscalingScheduleV1CadenceNullableJsonConverter();
                }

                if (typeToConvert == typeof(global::Baseten.EnvironmentAutoscalingSchedulesV1ScheduleDiscriminatorCadence))
                {
                    return new global::Baseten.JsonConverters.EnvironmentAutoscalingSchedulesV1ScheduleDiscriminatorCadenceJsonConverter();
                }

                if (typeToConvert == typeof(global::Baseten.EnvironmentAutoscalingSchedulesV1ScheduleDiscriminatorCadence?))
                {
                    return new global::Baseten.JsonConverters.EnvironmentAutoscalingSchedulesV1ScheduleDiscriminatorCadenceNullableJsonConverter();
                }

                if (typeToConvert == typeof(global::Baseten.InProgressPromotionStatusV1))
                {
                    return new global::Baseten.JsonConverters.InProgressPromotionStatusV1JsonConverter();
                }

                if (typeToConvert == typeof(global::Baseten.InProgressPromotionStatusV1?))
                {
                    return new global::Baseten.JsonConverters.InProgressPromotionStatusV1NullableJsonConverter();
                }

                if (typeToConvert == typeof(global::Baseten.TrafficRoutingRuleShadowSamplingModeV1))
                {
                    return new global::Baseten.JsonConverters.TrafficRoutingRuleShadowSamplingModeV1JsonConverter();
                }

                if (typeToConvert == typeof(global::Baseten.TrafficRoutingRuleShadowSamplingModeV1?))
                {
                    return new global::Baseten.JsonConverters.TrafficRoutingRuleShadowSamplingModeV1NullableJsonConverter();
                }

                if (typeToConvert == typeof(global::Baseten.CancelPromotionStatusV1))
                {
                    return new global::Baseten.JsonConverters.CancelPromotionStatusV1JsonConverter();
                }

                if (typeToConvert == typeof(global::Baseten.CancelPromotionStatusV1?))
                {
                    return new global::Baseten.JsonConverters.CancelPromotionStatusV1NullableJsonConverter();
                }

                if (typeToConvert == typeof(global::Baseten.CheckpointSyncStatus))
                {
                    return new global::Baseten.JsonConverters.CheckpointSyncStatusJsonConverter();
                }

                if (typeToConvert == typeof(global::Baseten.CheckpointSyncStatus?))
                {
                    return new global::Baseten.JsonConverters.CheckpointSyncStatusNullableJsonConverter();
                }

                if (typeToConvert == typeof(global::Baseten.TrainingBDNMountResponseV1UpdatePolicy))
                {
                    return new global::Baseten.JsonConverters.TrainingBDNMountResponseV1UpdatePolicyJsonConverter();
                }

                if (typeToConvert == typeof(global::Baseten.TrainingBDNMountResponseV1UpdatePolicy?))
                {
                    return new global::Baseten.JsonConverters.TrainingBDNMountResponseV1UpdatePolicyNullableJsonConverter();
                }

                if (typeToConvert == typeof(global::Baseten.AuthMethod))
                {
                    return new global::Baseten.JsonConverters.AuthMethodJsonConverter();
                }

                if (typeToConvert == typeof(global::Baseten.AuthMethod?))
                {
                    return new global::Baseten.JsonConverters.AuthMethodNullableJsonConverter();
                }

                if (typeToConvert == typeof(global::Baseten.DockerAuthType))
                {
                    return new global::Baseten.JsonConverters.DockerAuthTypeJsonConverter();
                }

                if (typeToConvert == typeof(global::Baseten.DockerAuthType?))
                {
                    return new global::Baseten.JsonConverters.DockerAuthTypeNullableJsonConverter();
                }

                if (typeToConvert == typeof(global::Baseten.LoadCheckpointConfigCheckpointDiscriminatorTyp))
                {
                    return new global::Baseten.JsonConverters.LoadCheckpointConfigCheckpointDiscriminatorTypJsonConverter();
                }

                if (typeToConvert == typeof(global::Baseten.LoadCheckpointConfigCheckpointDiscriminatorTyp?))
                {
                    return new global::Baseten.JsonConverters.LoadCheckpointConfigCheckpointDiscriminatorTypNullableJsonConverter();
                }

                if (typeToConvert == typeof(global::Baseten.LoopsCheckpointConfigTarget))
                {
                    return new global::Baseten.JsonConverters.LoopsCheckpointConfigTargetJsonConverter();
                }

                if (typeToConvert == typeof(global::Baseten.LoopsCheckpointConfigTarget?))
                {
                    return new global::Baseten.JsonConverters.LoopsCheckpointConfigTargetNullableJsonConverter();
                }

                if (typeToConvert == typeof(global::Baseten.TrainingBDNMountV1UpdatePolicy))
                {
                    return new global::Baseten.JsonConverters.TrainingBDNMountV1UpdatePolicyJsonConverter();
                }

                if (typeToConvert == typeof(global::Baseten.TrainingBDNMountV1UpdatePolicy?))
                {
                    return new global::Baseten.JsonConverters.TrainingBDNMountV1UpdatePolicyNullableJsonConverter();
                }

                if (typeToConvert == typeof(global::Baseten.V1InteractiveSessionTrigger))
                {
                    return new global::Baseten.JsonConverters.V1InteractiveSessionTriggerJsonConverter();
                }

                if (typeToConvert == typeof(global::Baseten.V1InteractiveSessionTrigger?))
                {
                    return new global::Baseten.JsonConverters.V1InteractiveSessionTriggerNullableJsonConverter();
                }

                if (typeToConvert == typeof(global::Baseten.LoopsUseCaseV1))
                {
                    return new global::Baseten.JsonConverters.LoopsUseCaseV1JsonConverter();
                }

                if (typeToConvert == typeof(global::Baseten.LoopsUseCaseV1?))
                {
                    return new global::Baseten.JsonConverters.LoopsUseCaseV1NullableJsonConverter();
                }

                if (typeToConvert == typeof(global::Baseten.LoopsRunStatusNameV1))
                {
                    return new global::Baseten.JsonConverters.LoopsRunStatusNameV1JsonConverter();
                }

                if (typeToConvert == typeof(global::Baseten.LoopsRunStatusNameV1?))
                {
                    return new global::Baseten.JsonConverters.LoopsRunStatusNameV1NullableJsonConverter();
                }

                if (typeToConvert == typeof(global::Baseten.LoopsLoRAConfigV1ExpertLayout))
                {
                    return new global::Baseten.JsonConverters.LoopsLoRAConfigV1ExpertLayoutJsonConverter();
                }

                if (typeToConvert == typeof(global::Baseten.LoopsLoRAConfigV1ExpertLayout?))
                {
                    return new global::Baseten.JsonConverters.LoopsLoRAConfigV1ExpertLayoutNullableJsonConverter();
                }

                if (typeToConvert == typeof(global::Baseten.TrainerCheckpointTarget))
                {
                    return new global::Baseten.JsonConverters.TrainerCheckpointTargetJsonConverter();
                }

                if (typeToConvert == typeof(global::Baseten.TrainerCheckpointTarget?))
                {
                    return new global::Baseten.JsonConverters.TrainerCheckpointTargetNullableJsonConverter();
                }

                if (typeToConvert == typeof(global::Baseten.LoopsPlacementScopeV1))
                {
                    return new global::Baseten.JsonConverters.LoopsPlacementScopeV1JsonConverter();
                }

                if (typeToConvert == typeof(global::Baseten.LoopsPlacementScopeV1?))
                {
                    return new global::Baseten.JsonConverters.LoopsPlacementScopeV1NullableJsonConverter();
                }

                if (typeToConvert == typeof(global::Baseten.LoopsCheckpointSourceResponseV1SourceDiscriminatorKind))
                {
                    return new global::Baseten.JsonConverters.LoopsCheckpointSourceResponseV1SourceDiscriminatorKindJsonConverter();
                }

                if (typeToConvert == typeof(global::Baseten.LoopsCheckpointSourceResponseV1SourceDiscriminatorKind?))
                {
                    return new global::Baseten.JsonConverters.LoopsCheckpointSourceResponseV1SourceDiscriminatorKindNullableJsonConverter();
                }

                if (typeToConvert == typeof(global::Baseten.Name))
                {
                    return new global::Baseten.JsonConverters.NameJsonConverter();
                }

                if (typeToConvert == typeof(global::Baseten.Name?))
                {
                    return new global::Baseten.JsonConverters.NameNullableJsonConverter();
                }

                if (typeToConvert == typeof(global::Baseten.TrainingCheckpointTtlDefaultModeV1))
                {
                    return new global::Baseten.JsonConverters.TrainingCheckpointTtlDefaultModeV1JsonConverter();
                }

                if (typeToConvert == typeof(global::Baseten.TrainingCheckpointTtlDefaultModeV1?))
                {
                    return new global::Baseten.JsonConverters.TrainingCheckpointTtlDefaultModeV1NullableJsonConverter();
                }

                if (typeToConvert == typeof(global::Baseten.APIKeyCategory))
                {
                    return new global::Baseten.JsonConverters.APIKeyCategoryJsonConverter();
                }

                if (typeToConvert == typeof(global::Baseten.APIKeyCategory?))
                {
                    return new global::Baseten.JsonConverters.APIKeyCategoryNullableJsonConverter();
                }

                if (typeToConvert == typeof(global::Baseten.LimitTypeV1))
                {
                    return new global::Baseten.JsonConverters.LimitTypeV1JsonConverter();
                }

                if (typeToConvert == typeof(global::Baseten.LimitTypeV1?))
                {
                    return new global::Baseten.JsonConverters.LimitTypeV1NullableJsonConverter();
                }

                if (typeToConvert == typeof(global::Baseten.ModelAPIServiceTierV1))
                {
                    return new global::Baseten.JsonConverters.ModelAPIServiceTierV1JsonConverter();
                }

                if (typeToConvert == typeof(global::Baseten.ModelAPIServiceTierV1?))
                {
                    return new global::Baseten.JsonConverters.ModelAPIServiceTierV1NullableJsonConverter();
                }

                if (typeToConvert == typeof(global::Baseten.RateLimitUnitV1))
                {
                    return new global::Baseten.JsonConverters.RateLimitUnitV1JsonConverter();
                }

                if (typeToConvert == typeof(global::Baseten.RateLimitUnitV1?))
                {
                    return new global::Baseten.JsonConverters.RateLimitUnitV1NullableJsonConverter();
                }

                if (typeToConvert == typeof(global::Baseten.BucketWidth))
                {
                    return new global::Baseten.JsonConverters.BucketWidthJsonConverter();
                }

                if (typeToConvert == typeof(global::Baseten.BucketWidth?))
                {
                    return new global::Baseten.JsonConverters.BucketWidthNullableJsonConverter();
                }

                if (typeToConvert == typeof(global::Baseten.UsageDimensionV1))
                {
                    return new global::Baseten.JsonConverters.UsageDimensionV1JsonConverter();
                }

                if (typeToConvert == typeof(global::Baseten.UsageDimensionV1?))
                {
                    return new global::Baseten.JsonConverters.UsageDimensionV1NullableJsonConverter();
                }

                if (typeToConvert == typeof(global::Baseten.LibraryListingModality))
                {
                    return new global::Baseten.JsonConverters.LibraryListingModalityJsonConverter();
                }

                if (typeToConvert == typeof(global::Baseten.LibraryListingModality?))
                {
                    return new global::Baseten.JsonConverters.LibraryListingModalityNullableJsonConverter();
                }

                if (typeToConvert == typeof(global::Baseten.ModelApiCostDimensionV1))
                {
                    return new global::Baseten.JsonConverters.ModelApiCostDimensionV1JsonConverter();
                }

                if (typeToConvert == typeof(global::Baseten.ModelApiCostDimensionV1?))
                {
                    return new global::Baseten.JsonConverters.ModelApiCostDimensionV1NullableJsonConverter();
                }

                if (typeToConvert == typeof(global::Baseten.ResourceKind))
                {
                    return new global::Baseten.JsonConverters.ResourceKindJsonConverter();
                }

                if (typeToConvert == typeof(global::Baseten.ResourceKind?))
                {
                    return new global::Baseten.JsonConverters.ResourceKindNullableJsonConverter();
                }

                if (typeToConvert == typeof(global::Baseten.ToolCallUsageDimensionV1))
                {
                    return new global::Baseten.JsonConverters.ToolCallUsageDimensionV1JsonConverter();
                }

                if (typeToConvert == typeof(global::Baseten.ToolCallUsageDimensionV1?))
                {
                    return new global::Baseten.JsonConverters.ToolCallUsageDimensionV1NullableJsonConverter();
                }

                if (typeToConvert == typeof(global::Baseten.AccessGrantedViaV1))
                {
                    return new global::Baseten.JsonConverters.AccessGrantedViaV1JsonConverter();
                }

                if (typeToConvert == typeof(global::Baseten.AccessGrantedViaV1?))
                {
                    return new global::Baseten.JsonConverters.AccessGrantedViaV1NullableJsonConverter();
                }

                if (typeToConvert == typeof(global::Baseten.AccessResourceTypeV1))
                {
                    return new global::Baseten.JsonConverters.AccessResourceTypeV1JsonConverter();
                }

                if (typeToConvert == typeof(global::Baseten.AccessResourceTypeV1?))
                {
                    return new global::Baseten.JsonConverters.AccessResourceTypeV1NullableJsonConverter();
                }

                if (typeToConvert == typeof(global::Baseten.AccessSubjectTypeV1))
                {
                    return new global::Baseten.JsonConverters.AccessSubjectTypeV1JsonConverter();
                }

                if (typeToConvert == typeof(global::Baseten.AccessSubjectTypeV1?))
                {
                    return new global::Baseten.JsonConverters.AccessSubjectTypeV1NullableJsonConverter();
                }

                if (typeToConvert == typeof(global::Baseten.ServiceAccountPresetTypeV1))
                {
                    return new global::Baseten.JsonConverters.ServiceAccountPresetTypeV1JsonConverter();
                }

                if (typeToConvert == typeof(global::Baseten.ServiceAccountPresetTypeV1?))
                {
                    return new global::Baseten.JsonConverters.ServiceAccountPresetTypeV1NullableJsonConverter();
                }

                if (typeToConvert == typeof(global::Baseten.PredefinedIdentityProviderKindV1))
                {
                    return new global::Baseten.JsonConverters.PredefinedIdentityProviderKindV1JsonConverter();
                }

                if (typeToConvert == typeof(global::Baseten.PredefinedIdentityProviderKindV1?))
                {
                    return new global::Baseten.JsonConverters.PredefinedIdentityProviderKindV1NullableJsonConverter();
                }

                if (typeToConvert == typeof(global::Baseten.IdentityProviderJwksTypeV1))
                {
                    return new global::Baseten.JsonConverters.IdentityProviderJwksTypeV1JsonConverter();
                }

                if (typeToConvert == typeof(global::Baseten.IdentityProviderJwksTypeV1?))
                {
                    return new global::Baseten.JsonConverters.IdentityProviderJwksTypeV1NullableJsonConverter();
                }

                if (typeToConvert == typeof(global::Baseten.IdentityProviderTypeV1))
                {
                    return new global::Baseten.JsonConverters.IdentityProviderTypeV1JsonConverter();
                }

                if (typeToConvert == typeof(global::Baseten.IdentityProviderTypeV1?))
                {
                    return new global::Baseten.JsonConverters.IdentityProviderTypeV1NullableJsonConverter();
                }

                if (typeToConvert == typeof(global::Baseten.AccessRoleKindV1))
                {
                    return new global::Baseten.JsonConverters.AccessRoleKindV1JsonConverter();
                }

                if (typeToConvert == typeof(global::Baseten.AccessRoleKindV1?))
                {
                    return new global::Baseten.JsonConverters.AccessRoleKindV1NullableJsonConverter();
                }

                if (typeToConvert == typeof(global::Baseten.AccessCheckDisallowedReasonV1))
                {
                    return new global::Baseten.JsonConverters.AccessCheckDisallowedReasonV1JsonConverter();
                }

                if (typeToConvert == typeof(global::Baseten.AccessCheckDisallowedReasonV1?))
                {
                    return new global::Baseten.JsonConverters.AccessCheckDisallowedReasonV1NullableJsonConverter();
                }

                if (typeToConvert == typeof(global::Baseten.GridRouteAliasKindV1))
                {
                    return new global::Baseten.JsonConverters.GridRouteAliasKindV1JsonConverter();
                }

                if (typeToConvert == typeof(global::Baseten.GridRouteAliasKindV1?))
                {
                    return new global::Baseten.JsonConverters.GridRouteAliasKindV1NullableJsonConverter();
                }

                if (typeToConvert == typeof(global::Baseten.GridRouteClassifierV1SupportedTradeoff))
                {
                    return new global::Baseten.JsonConverters.GridRouteClassifierV1SupportedTradeoffJsonConverter();
                }

                if (typeToConvert == typeof(global::Baseten.GridRouteClassifierV1SupportedTradeoff?))
                {
                    return new global::Baseten.JsonConverters.GridRouteClassifierV1SupportedTradeoffNullableJsonConverter();
                }

                if (typeToConvert == typeof(global::Baseten.GridRouteFallbackRuleV1TargetDiscriminatorType))
                {
                    return new global::Baseten.JsonConverters.GridRouteFallbackRuleV1TargetDiscriminatorTypeJsonConverter();
                }

                if (typeToConvert == typeof(global::Baseten.GridRouteFallbackRuleV1TargetDiscriminatorType?))
                {
                    return new global::Baseten.JsonConverters.GridRouteFallbackRuleV1TargetDiscriminatorTypeNullableJsonConverter();
                }

                if (typeToConvert == typeof(global::Baseten.GridRouteFallbackRuleV1ConditionDiscriminatorType))
                {
                    return new global::Baseten.JsonConverters.GridRouteFallbackRuleV1ConditionDiscriminatorTypeJsonConverter();
                }

                if (typeToConvert == typeof(global::Baseten.GridRouteFallbackRuleV1ConditionDiscriminatorType?))
                {
                    return new global::Baseten.JsonConverters.GridRouteFallbackRuleV1ConditionDiscriminatorTypeNullableJsonConverter();
                }

                if (typeToConvert == typeof(global::Baseten.GridRouteMetadataV1ApiFormat))
                {
                    return new global::Baseten.JsonConverters.GridRouteMetadataV1ApiFormatJsonConverter();
                }

                if (typeToConvert == typeof(global::Baseten.GridRouteMetadataV1ApiFormat?))
                {
                    return new global::Baseten.JsonConverters.GridRouteMetadataV1ApiFormatNullableJsonConverter();
                }

                if (typeToConvert == typeof(global::Baseten.GridRouteTargetIntelligentV1Tradeoff))
                {
                    return new global::Baseten.JsonConverters.GridRouteTargetIntelligentV1TradeoffJsonConverter();
                }

                if (typeToConvert == typeof(global::Baseten.GridRouteTargetIntelligentV1Tradeoff?))
                {
                    return new global::Baseten.JsonConverters.GridRouteTargetIntelligentV1TradeoffNullableJsonConverter();
                }

                if (typeToConvert == typeof(global::Baseten.GridRouteV1TargetDiscriminatorType))
                {
                    return new global::Baseten.JsonConverters.GridRouteV1TargetDiscriminatorTypeJsonConverter();
                }

                if (typeToConvert == typeof(global::Baseten.GridRouteV1TargetDiscriminatorType?))
                {
                    return new global::Baseten.JsonConverters.GridRouteV1TargetDiscriminatorTypeNullableJsonConverter();
                }

                if (typeToConvert == typeof(global::Baseten.UpsertGridRouteFallbackRuleV1TargetDiscriminatorType))
                {
                    return new global::Baseten.JsonConverters.UpsertGridRouteFallbackRuleV1TargetDiscriminatorTypeJsonConverter();
                }

                if (typeToConvert == typeof(global::Baseten.UpsertGridRouteFallbackRuleV1TargetDiscriminatorType?))
                {
                    return new global::Baseten.JsonConverters.UpsertGridRouteFallbackRuleV1TargetDiscriminatorTypeNullableJsonConverter();
                }

                if (typeToConvert == typeof(global::Baseten.UpsertGridRouteFallbackRuleV1ConditionDiscriminatorType))
                {
                    return new global::Baseten.JsonConverters.UpsertGridRouteFallbackRuleV1ConditionDiscriminatorTypeJsonConverter();
                }

                if (typeToConvert == typeof(global::Baseten.UpsertGridRouteFallbackRuleV1ConditionDiscriminatorType?))
                {
                    return new global::Baseten.JsonConverters.UpsertGridRouteFallbackRuleV1ConditionDiscriminatorTypeNullableJsonConverter();
                }

                if (typeToConvert == typeof(global::Baseten.UpsertGridRouteTargetIntelligentV1Tradeoff))
                {
                    return new global::Baseten.JsonConverters.UpsertGridRouteTargetIntelligentV1TradeoffJsonConverter();
                }

                if (typeToConvert == typeof(global::Baseten.UpsertGridRouteTargetIntelligentV1Tradeoff?))
                {
                    return new global::Baseten.JsonConverters.UpsertGridRouteTargetIntelligentV1TradeoffNullableJsonConverter();
                }

                if (typeToConvert == typeof(global::Baseten.CreateGridRouteRequestV1TargetDiscriminatorType))
                {
                    return new global::Baseten.JsonConverters.CreateGridRouteRequestV1TargetDiscriminatorTypeJsonConverter();
                }

                if (typeToConvert == typeof(global::Baseten.CreateGridRouteRequestV1TargetDiscriminatorType?))
                {
                    return new global::Baseten.JsonConverters.CreateGridRouteRequestV1TargetDiscriminatorTypeNullableJsonConverter();
                }

                if (typeToConvert == typeof(global::Baseten.GridProviderV1))
                {
                    return new global::Baseten.JsonConverters.GridProviderV1JsonConverter();
                }

                if (typeToConvert == typeof(global::Baseten.GridProviderV1?))
                {
                    return new global::Baseten.JsonConverters.GridProviderV1NullableJsonConverter();
                }

                if (typeToConvert == typeof(global::Baseten.GridRouteUsageHarnessV1))
                {
                    return new global::Baseten.JsonConverters.GridRouteUsageHarnessV1JsonConverter();
                }

                if (typeToConvert == typeof(global::Baseten.GridRouteUsageHarnessV1?))
                {
                    return new global::Baseten.JsonConverters.GridRouteUsageHarnessV1NullableJsonConverter();
                }

                if (typeToConvert == typeof(global::Baseten.GridRouteUsageDimensionV1))
                {
                    return new global::Baseten.JsonConverters.GridRouteUsageDimensionV1JsonConverter();
                }

                if (typeToConvert == typeof(global::Baseten.GridRouteUsageDimensionV1?))
                {
                    return new global::Baseten.JsonConverters.GridRouteUsageDimensionV1NullableJsonConverter();
                }

                if (typeToConvert == typeof(global::Baseten.GridSettingSourceV1))
                {
                    return new global::Baseten.JsonConverters.GridSettingSourceV1JsonConverter();
                }

                if (typeToConvert == typeof(global::Baseten.GridSettingSourceV1?))
                {
                    return new global::Baseten.JsonConverters.GridSettingSourceV1NullableJsonConverter();
                }

                if (typeToConvert == typeof(global::Baseten.GridSpendBlockedByV1))
                {
                    return new global::Baseten.JsonConverters.GridSpendBlockedByV1JsonConverter();
                }

                if (typeToConvert == typeof(global::Baseten.GridSpendBlockedByV1?))
                {
                    return new global::Baseten.JsonConverters.GridSpendBlockedByV1NullableJsonConverter();
                }

                if (typeToConvert == typeof(global::Baseten.GridConnectionConfigAnthropicV1AuthDiscriminatorMethod))
                {
                    return new global::Baseten.JsonConverters.GridConnectionConfigAnthropicV1AuthDiscriminatorMethodJsonConverter();
                }

                if (typeToConvert == typeof(global::Baseten.GridConnectionConfigAnthropicV1AuthDiscriminatorMethod?))
                {
                    return new global::Baseten.JsonConverters.GridConnectionConfigAnthropicV1AuthDiscriminatorMethodNullableJsonConverter();
                }

                if (typeToConvert == typeof(global::Baseten.GridConnectionConfigBedrockV1AuthDiscriminatorMethod))
                {
                    return new global::Baseten.JsonConverters.GridConnectionConfigBedrockV1AuthDiscriminatorMethodJsonConverter();
                }

                if (typeToConvert == typeof(global::Baseten.GridConnectionConfigBedrockV1AuthDiscriminatorMethod?))
                {
                    return new global::Baseten.JsonConverters.GridConnectionConfigBedrockV1AuthDiscriminatorMethodNullableJsonConverter();
                }

                if (typeToConvert == typeof(global::Baseten.GridConnectionConfigOpenAIV1AuthDiscriminatorMethod))
                {
                    return new global::Baseten.JsonConverters.GridConnectionConfigOpenAIV1AuthDiscriminatorMethodJsonConverter();
                }

                if (typeToConvert == typeof(global::Baseten.GridConnectionConfigOpenAIV1AuthDiscriminatorMethod?))
                {
                    return new global::Baseten.JsonConverters.GridConnectionConfigOpenAIV1AuthDiscriminatorMethodNullableJsonConverter();
                }

                if (typeToConvert == typeof(global::Baseten.GridConnectionV1ConfigDiscriminatorProvider))
                {
                    return new global::Baseten.JsonConverters.GridConnectionV1ConfigDiscriminatorProviderJsonConverter();
                }

                if (typeToConvert == typeof(global::Baseten.GridConnectionV1ConfigDiscriminatorProvider?))
                {
                    return new global::Baseten.JsonConverters.GridConnectionV1ConfigDiscriminatorProviderNullableJsonConverter();
                }

                if (typeToConvert == typeof(global::Baseten.UpsertGridConnectionConfigAnthropicV1AuthDiscriminatorMethod))
                {
                    return new global::Baseten.JsonConverters.UpsertGridConnectionConfigAnthropicV1AuthDiscriminatorMethodJsonConverter();
                }

                if (typeToConvert == typeof(global::Baseten.UpsertGridConnectionConfigAnthropicV1AuthDiscriminatorMethod?))
                {
                    return new global::Baseten.JsonConverters.UpsertGridConnectionConfigAnthropicV1AuthDiscriminatorMethodNullableJsonConverter();
                }

                if (typeToConvert == typeof(global::Baseten.UpsertGridConnectionConfigBedrockV1AuthDiscriminatorMethod))
                {
                    return new global::Baseten.JsonConverters.UpsertGridConnectionConfigBedrockV1AuthDiscriminatorMethodJsonConverter();
                }

                if (typeToConvert == typeof(global::Baseten.UpsertGridConnectionConfigBedrockV1AuthDiscriminatorMethod?))
                {
                    return new global::Baseten.JsonConverters.UpsertGridConnectionConfigBedrockV1AuthDiscriminatorMethodNullableJsonConverter();
                }

                if (typeToConvert == typeof(global::Baseten.UpsertGridConnectionConfigOpenAIV1AuthDiscriminatorMethod))
                {
                    return new global::Baseten.JsonConverters.UpsertGridConnectionConfigOpenAIV1AuthDiscriminatorMethodJsonConverter();
                }

                if (typeToConvert == typeof(global::Baseten.UpsertGridConnectionConfigOpenAIV1AuthDiscriminatorMethod?))
                {
                    return new global::Baseten.JsonConverters.UpsertGridConnectionConfigOpenAIV1AuthDiscriminatorMethodNullableJsonConverter();
                }

                if (typeToConvert == typeof(global::Baseten.CreateGridConnectionRequestV1ConfigDiscriminatorProvider))
                {
                    return new global::Baseten.JsonConverters.CreateGridConnectionRequestV1ConfigDiscriminatorProviderJsonConverter();
                }

                if (typeToConvert == typeof(global::Baseten.CreateGridConnectionRequestV1ConfigDiscriminatorProvider?))
                {
                    return new global::Baseten.JsonConverters.CreateGridConnectionRequestV1ConfigDiscriminatorProviderNullableJsonConverter();
                }

                if (typeToConvert == typeof(global::Baseten.UpdateGridConnectionRequestV1ConfigDiscriminatorProvider))
                {
                    return new global::Baseten.JsonConverters.UpdateGridConnectionRequestV1ConfigDiscriminatorProviderJsonConverter();
                }

                if (typeToConvert == typeof(global::Baseten.UpdateGridConnectionRequestV1ConfigDiscriminatorProvider?))
                {
                    return new global::Baseten.JsonConverters.UpdateGridConnectionRequestV1ConfigDiscriminatorProviderNullableJsonConverter();
                }

                if (typeToConvert == typeof(global::Baseten.GatewayEndpointProviderV1))
                {
                    return new global::Baseten.JsonConverters.GatewayEndpointProviderV1JsonConverter();
                }

                if (typeToConvert == typeof(global::Baseten.GatewayEndpointProviderV1?))
                {
                    return new global::Baseten.JsonConverters.GatewayEndpointProviderV1NullableJsonConverter();
                }

                if (typeToConvert == typeof(global::Baseten.SharedEndpointRegionV1))
                {
                    return new global::Baseten.JsonConverters.SharedEndpointRegionV1JsonConverter();
                }

                if (typeToConvert == typeof(global::Baseten.SharedEndpointRegionV1?))
                {
                    return new global::Baseten.JsonConverters.SharedEndpointRegionV1NullableJsonConverter();
                }

                if (typeToConvert == typeof(global::Baseten.LimitEnforcementV1))
                {
                    return new global::Baseten.JsonConverters.LimitEnforcementV1JsonConverter();
                }

                if (typeToConvert == typeof(global::Baseten.LimitEnforcementV1?))
                {
                    return new global::Baseten.JsonConverters.LimitEnforcementV1NullableJsonConverter();
                }

                if (typeToConvert == typeof(global::Baseten.UsageLimitUnitV1))
                {
                    return new global::Baseten.JsonConverters.UsageLimitUnitV1JsonConverter();
                }

                if (typeToConvert == typeof(global::Baseten.UsageLimitUnitV1?))
                {
                    return new global::Baseten.JsonConverters.UsageLimitUnitV1NullableJsonConverter();
                }

                if (typeToConvert == typeof(global::Baseten.SandboxMetricModeV1))
                {
                    return new global::Baseten.JsonConverters.SandboxMetricModeV1JsonConverter();
                }

                if (typeToConvert == typeof(global::Baseten.SandboxMetricModeV1?))
                {
                    return new global::Baseten.JsonConverters.SandboxMetricModeV1NullableJsonConverter();
                }

                if (typeToConvert == typeof(global::Baseten.SandboxMetricNameV1))
                {
                    return new global::Baseten.JsonConverters.SandboxMetricNameV1JsonConverter();
                }

                if (typeToConvert == typeof(global::Baseten.SandboxMetricNameV1?))
                {
                    return new global::Baseten.JsonConverters.SandboxMetricNameV1NullableJsonConverter();
                }

                if (typeToConvert == typeof(global::Baseten.SandboxMetricDescriptorV1UnitHint))
                {
                    return new global::Baseten.JsonConverters.SandboxMetricDescriptorV1UnitHintJsonConverter();
                }

                if (typeToConvert == typeof(global::Baseten.SandboxMetricDescriptorV1UnitHint?))
                {
                    return new global::Baseten.JsonConverters.SandboxMetricDescriptorV1UnitHintNullableJsonConverter();
                }

                if (typeToConvert == typeof(global::Baseten.SandboxMetricDescriptorV1Kind))
                {
                    return new global::Baseten.JsonConverters.SandboxMetricDescriptorV1KindJsonConverter();
                }

                if (typeToConvert == typeof(global::Baseten.SandboxMetricDescriptorV1Kind?))
                {
                    return new global::Baseten.JsonConverters.SandboxMetricDescriptorV1KindNullableJsonConverter();
                }

                if (typeToConvert == typeof(global::Baseten.SandboxRegionV1InfoGeneration))
                {
                    return new global::Baseten.JsonConverters.SandboxRegionV1InfoGenerationJsonConverter();
                }

                if (typeToConvert == typeof(global::Baseten.SandboxRegionV1InfoGeneration?))
                {
                    return new global::Baseten.JsonConverters.SandboxRegionV1InfoGenerationNullableJsonConverter();
                }

                if (typeToConvert == typeof(global::Baseten.SandboxExpirationPolicyV1DiscriminatorType))
                {
                    return new global::Baseten.JsonConverters.SandboxExpirationPolicyV1DiscriminatorTypeJsonConverter();
                }

                if (typeToConvert == typeof(global::Baseten.SandboxExpirationPolicyV1DiscriminatorType?))
                {
                    return new global::Baseten.JsonConverters.SandboxExpirationPolicyV1DiscriminatorTypeNullableJsonConverter();
                }

                if (typeToConvert == typeof(global::Baseten.SandboxTTLIdleExpirationPolicyV1Action))
                {
                    return new global::Baseten.JsonConverters.SandboxTTLIdleExpirationPolicyV1ActionJsonConverter();
                }

                if (typeToConvert == typeof(global::Baseten.SandboxTTLIdleExpirationPolicyV1Action?))
                {
                    return new global::Baseten.JsonConverters.SandboxTTLIdleExpirationPolicyV1ActionNullableJsonConverter();
                }

                if (typeToConvert == typeof(global::Baseten.SandboxTTLIdleExpirationPolicyV1Type))
                {
                    return new global::Baseten.JsonConverters.SandboxTTLIdleExpirationPolicyV1TypeJsonConverter();
                }

                if (typeToConvert == typeof(global::Baseten.SandboxTTLIdleExpirationPolicyV1Type?))
                {
                    return new global::Baseten.JsonConverters.SandboxTTLIdleExpirationPolicyV1TypeNullableJsonConverter();
                }

                if (typeToConvert == typeof(global::Baseten.SandboxTTLMaxAgeExpirationPolicyV1Action))
                {
                    return new global::Baseten.JsonConverters.SandboxTTLMaxAgeExpirationPolicyV1ActionJsonConverter();
                }

                if (typeToConvert == typeof(global::Baseten.SandboxTTLMaxAgeExpirationPolicyV1Action?))
                {
                    return new global::Baseten.JsonConverters.SandboxTTLMaxAgeExpirationPolicyV1ActionNullableJsonConverter();
                }

                if (typeToConvert == typeof(global::Baseten.SandboxTTLMaxAgeExpirationPolicyV1Type))
                {
                    return new global::Baseten.JsonConverters.SandboxTTLMaxAgeExpirationPolicyV1TypeJsonConverter();
                }

                if (typeToConvert == typeof(global::Baseten.SandboxTTLMaxAgeExpirationPolicyV1Type?))
                {
                    return new global::Baseten.JsonConverters.SandboxTTLMaxAgeExpirationPolicyV1TypeNullableJsonConverter();
                }

                if (typeToConvert == typeof(global::Baseten.SandboxDateExpirationPolicyV1Action))
                {
                    return new global::Baseten.JsonConverters.SandboxDateExpirationPolicyV1ActionJsonConverter();
                }

                if (typeToConvert == typeof(global::Baseten.SandboxDateExpirationPolicyV1Action?))
                {
                    return new global::Baseten.JsonConverters.SandboxDateExpirationPolicyV1ActionNullableJsonConverter();
                }

                if (typeToConvert == typeof(global::Baseten.SandboxDateExpirationPolicyV1Type))
                {
                    return new global::Baseten.JsonConverters.SandboxDateExpirationPolicyV1TypeJsonConverter();
                }

                if (typeToConvert == typeof(global::Baseten.SandboxDateExpirationPolicyV1Type?))
                {
                    return new global::Baseten.JsonConverters.SandboxDateExpirationPolicyV1TypeNullableJsonConverter();
                }

                if (typeToConvert == typeof(global::Baseten.SandboxPortV1Protocol))
                {
                    return new global::Baseten.JsonConverters.SandboxPortV1ProtocolJsonConverter();
                }

                if (typeToConvert == typeof(global::Baseten.SandboxPortV1Protocol?))
                {
                    return new global::Baseten.JsonConverters.SandboxPortV1ProtocolNullableJsonConverter();
                }

                if (typeToConvert == typeof(global::Baseten.SandboxFirewallConfigV1Ruleset))
                {
                    return new global::Baseten.JsonConverters.SandboxFirewallConfigV1RulesetJsonConverter();
                }

                if (typeToConvert == typeof(global::Baseten.SandboxFirewallConfigV1Ruleset?))
                {
                    return new global::Baseten.JsonConverters.SandboxFirewallConfigV1RulesetNullableJsonConverter();
                }

                if (typeToConvert == typeof(global::Baseten.SandboxSnapshotStatusV1))
                {
                    return new global::Baseten.JsonConverters.SandboxSnapshotStatusV1JsonConverter();
                }

                if (typeToConvert == typeof(global::Baseten.SandboxSnapshotStatusV1?))
                {
                    return new global::Baseten.JsonConverters.SandboxSnapshotStatusV1NullableJsonConverter();
                }

                if (typeToConvert == typeof(global::Baseten.SandboxScheduleTypeV1))
                {
                    return new global::Baseten.JsonConverters.SandboxScheduleTypeV1JsonConverter();
                }

                if (typeToConvert == typeof(global::Baseten.SandboxScheduleTypeV1?))
                {
                    return new global::Baseten.JsonConverters.SandboxScheduleTypeV1NullableJsonConverter();
                }

                if (typeToConvert == typeof(global::Baseten.SandboxScheduleExecutionStatusV1))
                {
                    return new global::Baseten.JsonConverters.SandboxScheduleExecutionStatusV1JsonConverter();
                }

                if (typeToConvert == typeof(global::Baseten.SandboxScheduleExecutionStatusV1?))
                {
                    return new global::Baseten.JsonConverters.SandboxScheduleExecutionStatusV1NullableJsonConverter();
                }

                if (typeToConvert == typeof(global::Baseten.SandboxStatusV1))
                {
                    return new global::Baseten.JsonConverters.SandboxStatusV1JsonConverter();
                }

                if (typeToConvert == typeof(global::Baseten.SandboxStatusV1?))
                {
                    return new global::Baseten.JsonConverters.SandboxStatusV1NullableJsonConverter();
                }

                if (typeToConvert == typeof(global::Baseten.SandboxImageStatusV1))
                {
                    return new global::Baseten.JsonConverters.SandboxImageStatusV1JsonConverter();
                }

                if (typeToConvert == typeof(global::Baseten.SandboxImageStatusV1?))
                {
                    return new global::Baseten.JsonConverters.SandboxImageStatusV1NullableJsonConverter();
                }

                if (typeToConvert == typeof(global::Baseten.SandboxPreviewStatusV1))
                {
                    return new global::Baseten.JsonConverters.SandboxPreviewStatusV1JsonConverter();
                }

                if (typeToConvert == typeof(global::Baseten.SandboxPreviewStatusV1?))
                {
                    return new global::Baseten.JsonConverters.SandboxPreviewStatusV1NullableJsonConverter();
                }

                if (typeToConvert == typeof(global::Baseten.SandboxVolumeStatusV1))
                {
                    return new global::Baseten.JsonConverters.SandboxVolumeStatusV1JsonConverter();
                }

                if (typeToConvert == typeof(global::Baseten.SandboxVolumeStatusV1?))
                {
                    return new global::Baseten.JsonConverters.SandboxVolumeStatusV1NullableJsonConverter();
                }

                if (typeToConvert == typeof(global::Baseten.DriveStatusV1))
                {
                    return new global::Baseten.JsonConverters.DriveStatusV1JsonConverter();
                }

                if (typeToConvert == typeof(global::Baseten.DriveStatusV1?))
                {
                    return new global::Baseten.JsonConverters.DriveStatusV1NullableJsonConverter();
                }
                throw new global::System.NotSupportedException($"No generated enum converter is registered for '{typeToConvert}'.");
            }
        }

        private sealed class LazyChunkResolver : global::System.Text.Json.Serialization.Metadata.IJsonTypeInfoResolver
        {
            private readonly object _gate = new();
            private readonly global::System.Text.Json.Serialization.Metadata.IJsonTypeInfoResolver?[] _resolvers = new global::System.Text.Json.Serialization.Metadata.IJsonTypeInfoResolver?[4];

            public global::System.Text.Json.Serialization.Metadata.JsonTypeInfo? GetTypeInfo(
                global::System.Type type,
                global::System.Text.Json.JsonSerializerOptions options)
            {
                for (var index = 0; index < _resolvers.Length; index++)
                {
                    var typeInfo = GetResolver(index).GetTypeInfo(type, options);
                    if (typeInfo is not null)
                    {
                        return typeInfo;
                    }
                }

                return null;
            }

            private global::System.Text.Json.Serialization.Metadata.IJsonTypeInfoResolver GetResolver(int index)
            {
                var resolver = global::System.Threading.Volatile.Read(ref _resolvers[index]);
                if (resolver is not null)
                {
                    return resolver;
                }

                lock (_gate)
                {
                    return _resolvers[index] ??= CreateResolver(index);
                }
            }

            private static global::System.Text.Json.Serialization.Metadata.IJsonTypeInfoResolver CreateResolver(int index)
            {
                return index switch
                {
                    0 => new SourceGenerationContextChunk0(new global::System.Text.Json.JsonSerializerOptions()),

                    1 => new SourceGenerationContextChunk1(new global::System.Text.Json.JsonSerializerOptions()),

                    2 => new SourceGenerationContextChunk2(new global::System.Text.Json.JsonSerializerOptions()),

                    3 => new SourceGenerationContextChunk3(new global::System.Text.Json.JsonSerializerOptions()),
                    _ => throw new global::System.ArgumentOutOfRangeException(nameof(index)),
                };
            }
        }
    }
}