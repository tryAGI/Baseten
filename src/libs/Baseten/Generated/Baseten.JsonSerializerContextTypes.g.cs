
#nullable enable

#pragma warning disable CS0618 // Type or member is obsolete

namespace Baseten
{
    /// <summary>
    ///
    /// </summary>
    public sealed partial class JsonSerializerContextTypes
    {
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.Dictionary<string, string>? StringStringDictionary { get; set; }

        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.Dictionary<string, object>? StringObjectDictionary { get; set; }

        /// <summary>
        /// Runtime object lists used by dynamic JSON payloads such as tool arguments.
        /// </summary>
        public global::System.Collections.Generic.List<object>? ObjectList { get; set; }

        /// <summary>
        /// String arrays used by dynamic JSON option values.
        /// </summary>
        public string[]? StringArray { get; set; }

        /// <summary>
        ///
        /// </summary>
        public global::System.Text.Json.JsonElement? JsonElement { get; set; }

        /// <summary>
        ///
        /// </summary>
        public global::Baseten.TelemetryExportConfigV1? Type0 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public string? Type1 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Baseten.TelemetryExportTypeV1? Type2 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Baseten.TelemetryExportProtocolV1? Type3 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Baseten.TelemetryExportMetricsTemporalityV1? Type4 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public object? Type5 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.Dictionary<string, string>? Type6 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public bool? Type7 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public int? Type8 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.DateTime? Type9 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Baseten.TelemetryExportConfigsV1? Type10 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Baseten.TelemetryExportConfigV1>? Type11 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Baseten.CreateTelemetryExportConfigRequestV1? Type12 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Baseten.TelemetryExportConfigTombstoneV1? Type13 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Baseten.UpdateTelemetryExportConfigRequestV1? Type14 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Baseten.PaginationResponseV1? Type15 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Baseten.VolumeTagV1? Type16 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Baseten.VolumeV1? Type17 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Baseten.VolumeVersionSummaryV1? Type18 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Baseten.VolumeTagV1>? Type19 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public long? Type20 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Baseten.ListVolumesResponseV1? Type21 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Baseten.VolumeV1>? Type22 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Baseten.VolumeHostingV1? Type23 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Baseten.ListVolumesRequestV1? Type24 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Baseten.VolumeTokenScopeV1? Type25 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Baseten.CreateVolumeTokenRequestV1? Type26 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Baseten.VolumeTokenScopeV1>? Type27 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<string>? Type28 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Baseten.CreateVolumeTokenResponseV1? Type29 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Baseten.ListVolumeNamespacesResponseV1? Type30 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Baseten.ListVolumeNamespacesRequestV1? Type31 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Baseten.VolumeSyncAuthenticationAWSAssumeRoleV1? Type32 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Baseten.VolumeSyncAuthenticationAWSOIDCV1? Type33 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Baseten.VolumeSyncAuthenticationGCPOIDCV1? Type34 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Baseten.VolumeSyncAuthenticationHuggingFaceOIDCV1? Type35 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Baseten.VolumeSyncDestinationV1? Type36 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Baseten.VolumeSyncErrorV1? Type37 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Baseten.VolumeSyncSourceAzureV1? Type38 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Baseten.VolumeSyncSourceBasetenTrainingV1? Type39 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Baseten.VolumeSyncSourceCoreWeaveV1? Type40 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Baseten.VolumeSyncSourceGCSV1? Type41 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Baseten.VolumeSyncSourceHuggingFaceV1? Type42 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Baseten.VolumeSyncSourceR2V1? Type43 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Baseten.VolumeSyncSourceS3V1? Type44 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Baseten.VolumeSyncStatusV1? Type45 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Baseten.VolumeSyncV1? Type46 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Baseten.Source? Type47 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Baseten.VolumeSyncV1SourceDiscriminator? Type48 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Baseten.VolumeSyncV1SourceDiscriminatorType? Type49 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Baseten.VolumeSyncsV1? Type50 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Baseten.VolumeSyncV1>? Type51 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Baseten.VolumeSyncsRequestV1? Type52 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Baseten.CreateVolumeSyncRequestV1? Type53 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Baseten.Source3? Type54 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Baseten.CreateVolumeSyncRequestV1SourceDiscriminator? Type55 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Baseten.CreateVolumeSyncRequestV1SourceDiscriminatorType? Type56 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Baseten.DeleteVolumeRequestV1? Type57 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Baseten.DeleteVolumeResponseV1? Type58 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Baseten.VolumeHostingRequestV1? Type59 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Baseten.PatchVolumeRequestV1? Type60 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Baseten.PatchVolumeResponseV1? Type61 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Baseten.VolumeVersionV1? Type62 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Baseten.ListVolumeVersionsResponseV1? Type63 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Baseten.VolumeVersionV1>? Type64 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Baseten.ListVolumeVersionsRequestV1? Type65 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Baseten.DeleteVolumeVersionRequestV1? Type66 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Baseten.DeleteVolumeVersionResponseV1? Type67 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Baseten.VolumeVersionDetailV1? Type68 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Baseten.RestoreVolumeVersionRequestV1? Type69 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Baseten.RestoreVolumeVersionResponseV1? Type70 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Baseten.SetVolumeTagRequestV1? Type71 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Baseten.SetVolumeTagResponseV1? Type72 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Baseten.DeleteVolumeTagRequestV1? Type73 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Baseten.DeleteVolumeTagResponseV1? Type74 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Baseten.TokenScopeV1? Type75 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Baseten.CreateTokenRequestV1? Type76 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Baseten.TokenScopeV1>? Type77 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Baseten.TokenV1? Type78 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Baseten.SecretV1? Type79 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Baseten.SecretsV1? Type80 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Baseten.SecretV1>? Type81 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Baseten.UpsertSecretRequestV1? Type82 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Baseten.SecretTombstoneV1? Type83 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Baseten.SecretDeploymentUsageV1? Type84 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Baseten.SecretDeploymentV1? Type85 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Baseten.SecretUsagesV1? Type86 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Baseten.SecretDeploymentUsageV1>? Type87 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Baseten.SecretUsagesRequestV1? Type88 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Baseten.EnvironmentGroupManageAccessV1? Type89 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Baseten.EnvironmentGroupUserV1>? Type90 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Baseten.EnvironmentGroupUserV1? Type91 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Baseten.EnvironmentGroupV1? Type92 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Baseten.EnvironmentGroupsV1? Type93 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Baseten.EnvironmentGroupV1>? Type94 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Baseten.UpdateEnvironmentGroupManageAccessV1? Type95 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Baseten.UpdateEnvironmentGroupRequestV1? Type96 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Baseten.TeamV1? Type97 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Baseten.TeamsV1? Type98 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Baseten.TeamV1>? Type99 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Baseten.TeamsRequestV1? Type100 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Baseten.CreateTeamRequestV1? Type101 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Baseten.TeamTombstoneV1? Type102 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Baseten.UpdateTeamRequestV1? Type103 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Baseten.TeamEffectiveRoleV1? Type104 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Baseten.TeamRoleV1? Type105 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Baseten.TeamUserAccessRoleV1? Type106 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Baseten.TeamUserV1? Type107 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Baseten.TeamUserAccessRoleV1>? Type108 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Baseten.TeamUsersV1? Type109 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Baseten.TeamUserV1>? Type110 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Baseten.TeamUsersRequestV1? Type111 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Baseten.CreateTeamUserRequestV1? Type112 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Baseten.TeamUserTombstoneV1? Type113 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Baseten.UpdateTeamUserRequestV1? Type114 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Baseten.RegionV1? Type115 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Baseten.RegionsV1? Type116 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Baseten.RegionV1>? Type117 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Baseten.InstanceTypeV1? Type118 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Baseten.InstanceTypesV1? Type119 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Baseten.InstanceTypeV1>? Type120 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Baseten.LoopsUserConfigV1? Type121 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Baseten.GetLoopsUserConfigResponseV1? Type122 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Baseten.PatchLoopsUserConfigRequestV1? Type123 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Baseten.PatchLoopsUserConfigResponseV1? Type124 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Baseten.InstanceTypeWithPriceV1? Type125 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public double? Type126 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Baseten.InstanceTypePricesV1? Type127 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Baseten.InstanceTypeWithPriceV1>? Type128 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Baseten.AutoscalingScheduleSettingsRequestV1? Type129 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Baseten.AutoscalingScheduleUpsertV1? Type130 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Baseten.AutoscalingScheduleUpsertV1Cadence? Type131 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Baseten.AutoscalingScheduleWeekdayV1>? Type132 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Baseten.AutoscalingScheduleWeekdayV1? Type133 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Baseten.DeploymentArchivePayloadV1? Type134 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Baseten.UpdateAutoscalingSettingsV1? Type135 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Baseten.UpdateRequestBackpressureSettingsV1? Type136 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Baseten.UpdateAutoscalingScheduleSettingsV1? Type137 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Baseten.UpdatePromotionSettingsV1? Type138 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Baseten.OneTimeAutoscalingScheduleUpsertV1? Type139 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Baseten.PromotionCleanupStrategyV1? Type140 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Baseten.RequestBackpressurePolicyV1? Type141 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Baseten.RollingDeployStrategyV1? Type142 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Baseten.SchedulesItem2>? Type143 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Baseten.SchedulesItem2? Type144 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Baseten.UpdateAutoscalingScheduleSettingsV1ScheduleDiscriminator? Type145 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Baseten.UpdateAutoscalingScheduleSettingsV1ScheduleDiscriminatorCadence? Type146 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Baseten.UpdateRollingDeployConfigV1? Type147 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Baseten.PrepareModelUploadRequestV1? Type148 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Baseten.AWSCredentialsV1? Type149 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Baseten.PrepareModelUploadResponseV1? Type150 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Baseten.AuditFieldChangeV1? Type151 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Baseten.AuditLogActorTypeV1? Type152 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Baseten.AuditLogActorV1? Type153 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Baseten.AuditLogApiKeyRevocationReasonV1? Type154 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Baseten.AuditLogApiKeyTypeV1? Type155 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Baseten.AuditLogEntryV1? Type156 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Baseten.AuditLogEventTypeV1? Type157 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Baseten.EventData? Type158 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Baseten.AuditLogEventModelDeployedV1? Type159 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Baseten.AuditLogEventModelDeploymentActivatedV1? Type160 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Baseten.AuditLogEventModelDeploymentDeactivatedV1? Type161 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Baseten.AuditLogEventModelDeploymentRetriedV1? Type162 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Baseten.AuditLogEventModelDeploymentPromotedV1? Type163 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Baseten.AuditLogEventModelDeploymentAutoscalingSettingsChangedV1? Type164 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Baseten.AuditLogEventModelDeploymentRequestBackpressureSettingsChangedV1? Type165 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Baseten.AuditLogEventModelDeploymentInstanceTypeChangedV1? Type166 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Baseten.AuditLogEventModelDeploymentDeletedV1? Type167 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Baseten.AuditLogEventModelDeletedV1? Type168 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Baseten.AuditLogEventModelRenamedV1? Type169 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Baseten.AuditLogEventChainDeployedV1? Type170 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Baseten.AuditLogEventChainDeploymentActivatedV1? Type171 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Baseten.AuditLogEventChainDeploymentDeactivatedV1? Type172 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Baseten.AuditLogEventChainDeploymentPromotedV1? Type173 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Baseten.AuditLogEventChainletAutoscalingSettingsChangedV1? Type174 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Baseten.AuditLogEventChainletInstanceTypeChangedV1? Type175 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Baseten.AuditLogEventChainDeploymentDeletedV1? Type176 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Baseten.AuditLogEventChainDeletedV1? Type177 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Baseten.AuditLogEventChainEnvironmentCreatedV1? Type178 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Baseten.AuditLogEventChainEnvironmentUpdatedV1? Type179 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Baseten.AuditLogEventSecretUpdatedV1? Type180 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Baseten.AuditLogEventSecretDeletedV1? Type181 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Baseten.AuditLogEventApiKeyCreatedV1? Type182 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Baseten.AuditLogEventApiKeyDeletedV1? Type183 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Baseten.AuditLogEventApiKeyLifetimeLimitsUpdatedV1? Type184 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Baseten.AuditLogEventOrganizationApiKeySettingsUpdatedV1? Type185 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Baseten.AuditLogEventOrganizationIpAllowlistUpdatedV1? Type186 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Baseten.AuditLogEventTeamIpAllowlistUpdatedV1? Type187 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Baseten.AuditLogEventGatewayEndpointCreatedV1? Type188 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Baseten.AuditLogEventGatewayEndpointUpdatedV1? Type189 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Baseten.AuditLogEventGatewayEndpointDeletedV1? Type190 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Baseten.AuditLogEventProviderConnectionCreatedV1? Type191 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Baseten.AuditLogEventProviderConnectionUpdatedV1? Type192 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Baseten.AuditLogEventProviderConnectionDeletedV1? Type193 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Baseten.AuditLogEventGridMachineUserCreatedV1? Type194 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Baseten.AuditLogEventGridMachineUserUpdatedV1? Type195 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Baseten.AuditLogEventGridMachineUserDeletedV1? Type196 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Baseten.AuditLogEventGridGuardrailCreatedV1? Type197 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Baseten.AuditLogEventGridGuardrailUpdatedV1? Type198 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Baseten.AuditLogEventGridGuardrailDeletedV1? Type199 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Baseten.AuditLogEventUserInvitedV1? Type200 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Baseten.AuditLogEventUserJoinedOrganizationV1? Type201 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Baseten.AuditLogEventWebhookSigningSecretCreatedV1? Type202 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Baseten.AuditLogEventWebhookSigningSecretRotatedV1? Type203 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Baseten.AuditLogEventWebhookSigningSecretDeletedV1? Type204 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Baseten.AuditLogEventUserRoleUpdatedV1? Type205 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Baseten.AuditLogEventUserTeamRoleUpdatedV1? Type206 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Baseten.AuditLogEventUserRemovedFromTeamV1? Type207 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Baseten.AuditLogEventUserRemovedV1? Type208 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Baseten.AuditLogEventInvitedUserRoleUpdatedV1? Type209 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Baseten.AuditLogEventInvitedUserTeamRoleUpdatedV1? Type210 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Baseten.AuditLogEventInvitedUserRemovedFromTeamV1? Type211 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Baseten.AuditLogEventInvitedUserRemovedV1? Type212 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Baseten.AuditLogEventTeamCreatedV1? Type213 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Baseten.AuditLogEventTeamUpdatedV1? Type214 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Baseten.AuditLogEventTeamDeletedV1? Type215 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Baseten.AuditLogEventDirectoryGroupRoleUpdatedV1? Type216 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Baseten.AuditLogEventRequireGroupBasedAdminsEnabledV1? Type217 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Baseten.AuditLogEventEnvironmentCreatedV1? Type218 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Baseten.AuditLogEventEnvironmentUpdatedV1? Type219 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Baseten.AuditLogEventEnvironmentDeletedV1? Type220 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Baseten.AuditLogEventReplicaTerminatedV1? Type221 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Baseten.AuditLogEventModelPromotionControlActionV1? Type222 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Baseten.AuditLogEventSshCertificateSignedV1? Type223 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Baseten.AuditLogEventVolumeDeletedV1? Type224 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Baseten.AuditLogEventVolumeVersionDeletedV1? Type225 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Baseten.AuditLogEventVolumeVersionRestoredV1? Type226 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Baseten.AuditLogEventVolumeTagSetV1? Type227 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Baseten.AuditLogEventVolumeTagDeletedV1? Type228 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Baseten.AuditLogEventVolumeUpdatedV1? Type229 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Baseten.AuditLogEventVolumeSyncCreatedV1? Type230 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Baseten.AuditLogEventVolumeSyncCanceledV1? Type231 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Baseten.AuditLogEventTrainingProjectCreatedV1? Type232 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Baseten.AuditLogEventTrainingProjectDeletedV1? Type233 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Baseten.AuditLogEventTrainingJobCreatedV1? Type234 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Baseten.AuditLogEventTrainingJobStoppedV1? Type235 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Baseten.AuditLogEventTrainingJobDeletedV1? Type236 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Baseten.AuditLogEventTrainingJobCheckpointTtlUpdatedV1? Type237 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Baseten.AuditLogEventLoopsCheckpointTtlUpdatedV1? Type238 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Baseten.AuditLogEventOrganizationCheckpointTtlPolicyUpdatedV1? Type239 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Baseten.AuditLogEventTelemetryExportCreatedV1? Type240 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Baseten.AuditLogEventTelemetryExportUpdatedV1? Type241 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Baseten.AuditLogEventTelemetryExportDeletedV1? Type242 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Baseten.AuditLogEventServiceAccountCreatedV1? Type243 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Baseten.AuditLogEventServiceAccountUpdatedV1? Type244 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Baseten.AuditLogEventServiceAccountDeletedV1? Type245 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Baseten.AuditLogEventIdentityProviderCreatedV1? Type246 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Baseten.AuditLogEventIdentityProviderUpdatedV1? Type247 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Baseten.AuditLogEventIdentityProviderDeletedV1? Type248 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Baseten.AuditLogEventTrustRuleCreatedV1? Type249 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Baseten.AuditLogEventTrustRuleUpdatedV1? Type250 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Baseten.AuditLogEventTrustRuleDeletedV1? Type251 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Baseten.AuditLogEventCustomRoleCreatedV1? Type252 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Baseten.AuditLogEventCustomRoleUpdatedV1? Type253 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Baseten.AuditLogEventCustomRoleDeletedV1? Type254 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Baseten.AuditLogEventRoleAssignmentCreatedV1? Type255 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Baseten.AuditLogEventRoleAssignmentDeletedV1? Type256 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Baseten.AuditLogEventOrganizationAccessSettingsUpdatedV1? Type257 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Baseten.AuditLogEventOrganizationDefaultRolesUpdatedV1? Type258 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Baseten.AuditLogEntryV1EventDataDiscriminator? Type259 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Baseten.AuditLogEntryV1EventDataDiscriminatorEventType? Type260 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Baseten.AuditLogSourceV1? Type261 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Baseten.AuditLogEventAutoscalingScheduleActionV1? Type262 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Baseten.AuditLogEventAutoscalingScheduleChangeV1? Type263 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Baseten.AuditLogEventAutoscalingScheduleSettingsV1? Type264 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Baseten.AuditLogEventAutoscalingScheduleOperationsV1? Type265 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Baseten.AuditLogEventAutoscalingScheduleUpsertV1>? Type266 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Baseten.AuditLogEventAutoscalingScheduleUpsertV1? Type267 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Baseten.AuditLogEventAutoscalingSettingsUpdateV1? Type268 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Baseten.AuditLogEventAutoscalingSettingsV1? Type269 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Baseten.AuditLogEventCustomIdentityProviderConfigV1? Type270 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.Dictionary<string, global::Baseten.AuditFieldChangeV1>? Type271 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Baseten.AuditLogEventDefaultRoleV1? Type272 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Baseten.AuditLogEventEnvironmentSettingsV1? Type273 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Baseten.AuditLogEventAutoscalingScheduleChangeV1>? Type274 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Baseten.AuditLogEventPredefinedIdentityProviderConfigV1? Type275 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Baseten.AuditLogEventDefaultRoleV1>? Type276 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Baseten.AuditLogEventInvitedUserTeamAssignmentV1? Type277 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Baseten.AuditLogEventPromotionSettingsOverrideV1? Type278 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Baseten.AuditLogEventRequestBackpressureSettingsUpdateV1? Type279 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Baseten.AuditLogPromotionControlActionV1? Type280 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Baseten.AuditLogEventRoleAssignmentResourceSetV1>? Type281 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Baseten.AuditLogEventRoleAssignmentResourceSetV1? Type282 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Baseten.AuditLogEventRoleAssignmentResourceV1>? Type283 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Baseten.AuditLogEventRoleAssignmentResourceV1? Type284 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Baseten.AuditLogEventServiceAccountPresetPermissionsV1? Type285 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Baseten.AuditLogEventTelemetryExportCreatedV1ExportType? Type286 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Baseten.AuditLogEventTelemetryExportDeletedV1ExportType? Type287 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Baseten.AuditLogEventTelemetryExportUpdatedV1ExportType? Type288 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Baseten.AuditLogTrainingLifecycleReasonV1? Type289 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Baseten.AuditLogEventInvitedUserTeamAssignmentV1>? Type290 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Baseten.ListAuditLogsResponseV1? Type291 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Baseten.AuditLogEntryV1>? Type292 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Baseten.AuditLogEventTypeGroupV1? Type293 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Baseten.AuditLogSortDirectionV1? Type294 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Baseten.ListAuditLogsRequestV1? Type295 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Baseten.AuditLogEventTypeGroupV1>? Type296 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Baseten.AuditLogSourceV1>? Type297 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Baseten.ModelV1? Type298 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Baseten.ModelsV1? Type299 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Baseten.ModelV1>? Type300 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Baseten.ModelsRequestV1? Type301 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Baseten.LibraryListingSourceV1? Type302 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Baseten.ModelArchiveSourceV1? Type303 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Baseten.CreateModelRequestV1? Type304 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Baseten.Source2? Type305 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Baseten.CreateModelRequestV1SourceDiscriminator? Type306 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Baseten.CreateModelRequestV1SourceDiscriminatorKind? Type307 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Baseten.AutoscalingSettingsV1? Type308 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Baseten.DeploymentStatusV1? Type309 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Baseten.DeploymentV1? Type310 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Baseten.RequestBackpressureSettingsV1? Type311 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Baseten.CreatedModelDeploymentV1? Type312 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Baseten.ModelTombstoneV1? Type313 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Baseten.UpdateModelRequestV1? Type314 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Baseten.DeploymentsV1? Type315 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Baseten.DeploymentV1>? Type316 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Baseten.DeploymentsRequestV1? Type317 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Baseten.DeploymentArchiveSourceV1? Type318 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Baseten.CreateModelDeploymentRequestV1? Type319 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Baseten.CreateModelDeploymentRequestV1SourceDiscriminator? Type320 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Baseten.CreateModelDeploymentRequestV1SourceDiscriminatorKind? Type321 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Baseten.DeploymentTombstoneV1? Type322 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Baseten.UpdateDeploymentRequestV1? Type323 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Baseten.UpdateAutoscalingSettingsStatusV1? Type324 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Baseten.UpdateAutoscalingSettingsResponseV1? Type325 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Baseten.PromotionEnvironmentSettingsUpdateV1? Type326 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Baseten.PromoteRequestV1? Type327 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Baseten.ActivateResponseV1? Type328 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Baseten.DeactivateResponseV1? Type329 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Baseten.RetryDeploymentResponseV1? Type330 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Baseten.HotLoadLoadingStateV1? Type331 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Baseten.HotLoadReplicaV1? Type332 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Baseten.HotLoadReplicaV1ReplicaStatus? Type333 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Baseten.HotLoadStatusV1? Type334 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Baseten.HotLoadReplicaV1>? Type335 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Baseten.HotLoadIncrementalSnapshotMetadataV1? Type336 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Baseten.HotLoadRequestV1? Type337 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Baseten.HotLoadResponseV1? Type338 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Baseten.DownloadDeploymentResponseV1? Type339 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Baseten.DeploymentConfigResponseV1? Type340 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Baseten.DeploymentConfigOutputFormat? Type341 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Baseten.GetDeploymentConfigRequestV1? Type342 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Baseten.LogLevelV1? Type343 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Baseten.LogV1? Type344 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Baseten.GetLogsResponseV1? Type345 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Baseten.LogV1>? Type346 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Baseten.SortOrderV1? Type347 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Baseten.GetDeploymentLogsRequestV1? Type348 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Baseten.DeploymentPatchActionV1? Type349 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Baseten.DeploymentPatchOpConfigV1? Type350 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Baseten.DeploymentPatchOpEnvVarV1? Type351 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Baseten.DeploymentPatchOpExternalDataV1? Type352 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Baseten.DeploymentPatchOpModelCodeV1? Type353 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Baseten.DeploymentPatchOpPackageV1? Type354 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Baseten.DeploymentPatchOpPythonRequirementV1? Type355 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Baseten.DeploymentPatchPointV1? Type356 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Baseten.CreateDeploymentPatchRequestV1? Type357 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Baseten.PatchOpsItem>? Type358 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Baseten.PatchOpsItem? Type359 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Baseten.CreateDeploymentPatchRequestV1PatchOpDiscriminator? Type360 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Baseten.CreateDeploymentPatchRequestV1PatchOpDiscriminatorType? Type361 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Baseten.DeploymentPatchPointWithHashV1? Type362 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Baseten.CreateDeploymentPatchResponseV1? Type363 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Baseten.GetDeploymentPatchesStateResponseV1? Type364 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Baseten.SyncDeploymentPatchesRequestV1? Type365 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Baseten.SyncDeploymentPatchesResponseV1? Type366 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Baseten.MetricDescriptorV1? Type367 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Baseten.MetricUnitHintV1? Type368 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Baseten.MetricKindV1? Type369 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::System.Collections.Generic.Dictionary<string, string>>? Type370 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Baseten.MetricModeV1? Type371 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Baseten.MetricValueSetV1? Type372 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::System.Collections.Generic.IList<double?>>? Type373 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<double?>? Type374 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Baseten.GetMetricsResponseV1? Type375 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Baseten.MetricDescriptorV1>? Type376 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Baseten.MetricValueSetV1>? Type377 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Baseten.GetDeploymentMetricsRequestV1? Type378 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Baseten.StartupAttemptV1? Type379 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Baseten.StartupOutcomeV1? Type380 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Baseten.StartupPhaseSummaryV1>? Type381 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Baseten.StartupPhaseSummaryV1? Type382 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Baseten.StartupPhaseStatusV1? Type383 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Baseten.StartupPhaseV1? Type384 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Baseten.StartupAttemptsV1? Type385 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Baseten.StartupAttemptV1>? Type386 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Baseten.StartupSortFieldV1? Type387 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Baseten.GetStartupAttemptsRequestV1? Type388 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Baseten.StartupOutcomeV1>? Type389 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Baseten.StartupPercentilesV1? Type390 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Baseten.StartupPhasePercentilesV1? Type391 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Baseten.StartupSummaryV1? Type392 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Baseten.StartupPhasePercentilesV1>? Type393 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Baseten.GetStartupSummaryRequestV1? Type394 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Baseten.DeploymentReplicaStatusV1? Type395 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Baseten.DeploymentReplicaV1? Type396 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Baseten.DeploymentReplicasV1? Type397 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Baseten.DeploymentReplicaV1>? Type398 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Baseten.DeploymentReplicasRequestV1? Type399 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Baseten.DeploymentReplicaStatusV1>? Type400 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Baseten.TerminateReplicaResponseV1? Type401 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Baseten.SignSSHCertificateRequestV1? Type402 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Baseten.SignSSHCertificateResponseV1? Type403 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Baseten.AutoscalingScheduleSettingsV1? Type404 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Baseten.AutoscalingScheduleStateV1? Type405 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Baseten.AutoscalingScheduleV1? Type406 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Baseten.AutoscalingScheduleV1Cadence? Type407 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Baseten.EnvironmentAutoscalingSchedulesV1? Type408 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Baseten.SchedulesItem>? Type409 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Baseten.SchedulesItem? Type410 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Baseten.OneTimeAutoscalingScheduleV1? Type411 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Baseten.EnvironmentAutoscalingSchedulesV1ScheduleDiscriminator? Type412 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Baseten.EnvironmentAutoscalingSchedulesV1ScheduleDiscriminatorCadence? Type413 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Baseten.EnvironmentTrafficRoutingV1? Type414 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Baseten.TrafficRoutingRuleV1>? Type415 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Baseten.TrafficRoutingRuleV1? Type416 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Baseten.EnvironmentV1? Type417 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Baseten.InProgressPromotionV1? Type418 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Baseten.ModelPromotionSettingsV1? Type419 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Baseten.InProgressPromotionStatusV1? Type420 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Baseten.RollingDeployConfigV1? Type421 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Baseten.TrafficRoutingRuleShadowSamplingModeV1? Type422 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Baseten.TrafficRoutingTargetV1>? Type423 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Baseten.TrafficRoutingTargetV1? Type424 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Baseten.EnvironmentsV1? Type425 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Baseten.EnvironmentV1>? Type426 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Baseten.UpdateModelPromotionSettingsV1? Type427 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Baseten.CreateEnvironmentRequestV1? Type428 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Baseten.EnvironmentTombstoneV1? Type429 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Baseten.TrafficRoutingRuleUpsertV1? Type430 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Baseten.TrafficRoutingTargetUpsertV1>? Type431 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Baseten.TrafficRoutingTargetUpsertV1? Type432 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Baseten.UpdateTrafficRoutingSettingsV1? Type433 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Baseten.TrafficRoutingRuleUpsertV1>? Type434 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Baseten.UpdateEnvironmentRequestV1? Type435 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Baseten.UpdateEnvironmentResponseV1? Type436 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Baseten.GetEnvironmentLogsRequestV1? Type437 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Baseten.GetEnvironmentMetricsRequestV1? Type438 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Baseten.PromoteToEnvironmentRequestV1? Type439 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Baseten.CancelPromotionStatusV1? Type440 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Baseten.CancelPromotionResponseV1? Type441 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Baseten.SignalPromotionResponseV1? Type442 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Baseten.ChainV1? Type443 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Baseten.ChainsV1? Type444 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Baseten.ChainV1>? Type445 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Baseten.ChainTombstoneV1? Type446 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Baseten.ChainDeploymentV1? Type447 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Baseten.ChainletV1>? Type448 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Baseten.ChainletV1? Type449 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Baseten.ChainDeploymentsV1? Type450 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Baseten.ChainDeploymentV1>? Type451 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Baseten.ChainDeploymentTombstoneV1? Type452 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Baseten.ChainletEnvironmentSettingsRequestV1? Type453 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Baseten.CreateChainEnvironmentRequestV1? Type454 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Baseten.ChainletEnvironmentSettingsRequestV1>? Type455 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Baseten.ChainletEnvironmentSettingsV1? Type456 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Baseten.PromotionSettingsV1? Type457 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Baseten.ChainEnvironmentV1? Type458 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Baseten.ChainletEnvironmentSettingsV1>? Type459 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Baseten.UpdateChainEnvironmentRequestV1? Type460 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Baseten.UpdateChainEnvironmentResponseV1? Type461 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Baseten.PromoteToChainEnvironmentRequestV1? Type462 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Baseten.ChainletEnvironmentAutoscalingSettingsUpdateV1? Type463 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Baseten.UpdateChainletEnvironmentAutoscalingSettingsRequestV1? Type464 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Baseten.ChainletEnvironmentAutoscalingSettingsUpdateV1>? Type465 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Baseten.ChainletEnvironmentInstanceTypeUpdateV1? Type466 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Baseten.UpdateChainletEnvironmentInstanceTypeRequestV1? Type467 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Baseten.ChainletEnvironmentInstanceTypeUpdateV1>? Type468 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Baseten.UpdateChainletEnvironmentInstanceTypeResponseV1? Type469 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Baseten.UpsertTrainingProjectV1? Type470 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Baseten.UpsertTrainingProjectRequestV1? Type471 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Baseten.AvailabilityModelV1? Type472 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Baseten.CheckpointSyncStatus? Type473 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Baseten.TrainingBDNConfigResponseV1? Type474 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Baseten.TrainingBDNMountResponseV1>? Type475 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Baseten.TrainingBDNMountResponseV1? Type476 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Baseten.TrainingBDNMountResponseV1UpdatePolicy? Type477 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Baseten.TrainingJobV1? Type478 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Baseten.TrainingProjectSummaryV1? Type479 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Baseten.UserV1? Type480 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Baseten.TrainingProjectV1? Type481 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Baseten.UpsertTrainingProjectResponseV1? Type482 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Baseten.ListTrainingProjectsResponseV1? Type483 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Baseten.TrainingProjectV1>? Type484 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Baseten.ListTrainingProjectsRequestV1? Type485 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Baseten.ListTrainingJobsResponseV1? Type486 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Baseten.TrainingJobV1>? Type487 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Baseten.ListTrainingJobsRequestV1? Type488 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Baseten.AuthMethod? Type489 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Baseten.AwsAssumeRoleDockerAuthV1? Type490 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Baseten.AwsIamDockerAuthV1? Type491 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Baseten.SecretReferenceV1? Type492 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Baseten.AwsOidcDockerAuthV1? Type493 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Baseten.BasetenLatestCheckpointConfig? Type494 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Baseten.BasetenNamedCheckpointConfig? Type495 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Baseten.CreateJobWeightConfigV1? Type496 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Baseten.TrainingWeightAuthV1? Type497 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Baseten.CreateTrainingJobAcceleratorV1? Type498 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Baseten.CreateTrainingJobCacheConfig? Type499 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Baseten.CreateTrainingJobCheckpointingConfig? Type500 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Baseten.CreateTrainingJobComputeV1? Type501 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Baseten.CreateTrainingJobFabricV1? Type502 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Baseten.CreateTrainingJobImageV1? Type503 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Baseten.DockerAuthV1? Type504 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Baseten.CreateTrainingJobOIDCConfigV1? Type505 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Baseten.CreateTrainingJobRuntimeV1? Type506 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Baseten.AnyOf<string, global::Baseten.SecretReferenceV1>? Type507 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Baseten.CreateTrainingJobS3Artifact>? Type508 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Baseten.CreateTrainingJobS3Artifact? Type509 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Baseten.LoadCheckpointConfig? Type510 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Baseten.CreateTrainingJobV1? Type511 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Baseten.TrainingBDNConfigV1? Type512 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Baseten.TrussUserEnv? Type513 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Baseten.InteractiveSessionConfigV1? Type514 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Baseten.CreateJobWeightConfigV1>? Type515 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Baseten.DockerAuthType? Type516 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Baseten.GcpServiceAccountJsonDockerAuthV1? Type517 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Baseten.GcpOidcDockerAuthV1? Type518 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Baseten.RegistrySecretDockerAuthV1? Type519 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Baseten.GitInfo? Type520 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Baseten.V1InteractiveSessionTrigger? Type521 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Baseten.V1InteractiveSessionProvider? Type522 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Baseten.V1InteractiveSessionAuthProvider? Type523 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Baseten.CheckpointsItem>? Type524 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Baseten.CheckpointsItem? Type525 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Baseten.LoopsCheckpointConfig? Type526 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Baseten.LoadCheckpointConfigCheckpointDiscriminator? Type527 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Baseten.LoadCheckpointConfigCheckpointDiscriminatorTyp? Type528 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Baseten.LoopsCheckpointConfigTarget? Type529 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Baseten.TrainingBDNMountV1>? Type530 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Baseten.TrainingBDNMountV1? Type531 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Baseten.TrainingBDNMountV1UpdatePolicy? Type532 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Baseten.CreateTrainingJobRequestV1? Type533 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Baseten.CreateTrainingJobResponseV1? Type534 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Baseten.TrainingJobTombstoneV1? Type535 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Baseten.GetTrainingJobResponseV1? Type536 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Baseten.UpdateTrainingJobRequestV1? Type537 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Baseten.UpdateTrainingJobResponseV1? Type538 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Baseten.DownloadTrainingJobResponseV1? Type539 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Baseten.RecreateTrainingJobResponseV1? Type540 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Baseten.GetTrainingJobLogsRequestV1? Type541 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Baseten.StorageMetricsV1? Type542 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Baseten.TrainingJobMetricV1>? Type543 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Baseten.TrainingJobMetricV1? Type544 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Baseten.TrainingJobMetricsV1? Type545 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.Dictionary<string, global::System.Collections.Generic.IList<global::Baseten.TrainingJobMetricV1>>? Type546 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Baseten.TrainingJobNodeMetricsV1? Type547 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Baseten.GetTrainingJobMetricsResponseV1? Type548 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Baseten.TrainingJobNodeMetricsV1>? Type549 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Baseten.GetTrainingJobMetricsRequestV1? Type550 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Baseten.StopTrainingJobRequestV1? Type551 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Baseten.StopTrainingJobResponseV1? Type552 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Baseten.TrainingJobCheckpointV1? Type553 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Baseten.GetTrainingJobCheckpointsResponseV1? Type554 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Baseten.TrainingJobCheckpointV1>? Type555 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Baseten.TrainingJobCheckpointTombstoneV1? Type556 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Baseten.SetTrainingJobCheckpointTtlRequestV1? Type557 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Baseten.CheckpointFile? Type558 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Baseten.GetTrainingJobCheckpointFilesResponseV1? Type559 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Baseten.CheckpointFile>? Type560 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Baseten.GetTrainingJobCheckpointFilesRequestV1? Type561 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Baseten.AuthCodeV1? Type562 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Baseten.GetAuthCodesResponseV1? Type563 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Baseten.AuthCodeV1>? Type564 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Baseten.PatchInteractiveSessionRequestV1? Type565 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Baseten.InteractiveSessionV1? Type566 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Baseten.PatchInteractiveSessionResponseV1? Type567 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Baseten.FileSummary? Type568 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Baseten.GetCacheSummaryResponseV1? Type569 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Baseten.FileSummary>? Type570 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Baseten.TrainingProjectTombstoneV1? Type571 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Baseten.GetTrainingProjectResponseV1? Type572 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Baseten.OrderByV1? Type573 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Baseten.SearchTrainingJobsRequestV1? Type574 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Baseten.OrderByV1>? Type575 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Baseten.SearchTrainingJobsResponseV1? Type576 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Baseten.EnablementDetailsV1? Type577 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Baseten.LoopsServerlessPricingV1? Type578 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Baseten.AnyOf<double?, string>? Type579 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Baseten.SupportedModelV1? Type580 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Baseten.GetLoopsCapabilitiesResponseV1? Type581 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Baseten.SupportedModelV1>? Type582 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Baseten.LoopsUseCaseV1? Type583 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Baseten.GetLoopsCapabilitiesQueryParamsV1? Type584 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Baseten.LoopsSessionV1? Type585 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Baseten.CreateLoopsSessionResponseV1? Type586 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Baseten.GetLoopsSessionResponseV1? Type587 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Baseten.LoopsRunStatusNameV1? Type588 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Baseten.LoopsRunStatusV1? Type589 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Baseten.LoopsRunV1? Type590 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Baseten.LoopsSamplerV1? Type591 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Baseten.LoopsSamplerStatusV1? Type592 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Baseten.ListLoopsRunsResponseV1? Type593 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Baseten.LoopsRunV1>? Type594 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Baseten.ListLoopsRunsQueryParamsV1? Type595 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Baseten.CreateLoopsRunRequestV1? Type596 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Baseten.CreateLoopsRunResponseV1? Type597 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Baseten.DeactivateLoopsRunResponseV1? Type598 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Baseten.LoopsCheckpointV1? Type599 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Baseten.LoopsLoRAConfigV1? Type600 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Baseten.TrainerCheckpointTarget? Type601 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Baseten.LoopsLoRAConfigV1ExpertLayout? Type602 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Baseten.DeleteLoopsRunResponseV1? Type603 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Baseten.LoopsCheckpointV1>? Type604 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Baseten.GetLoopsRunResponseV1? Type605 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Baseten.LoopsPlacementScopeV1? Type606 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Baseten.CreateLoopsTrainerRequestV1? Type607 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Baseten.ListLoopsSamplersResponseV1? Type608 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Baseten.LoopsSamplerV1>? Type609 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Baseten.ListLoopsSamplersRequestV1? Type610 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Baseten.CreateLoopsSamplerRequestV1? Type611 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Baseten.CreateLoopsSamplerResponseV1? Type612 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Baseten.DeactivateLoopsSamplerResponseV1? Type613 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Baseten.GetLoopsSamplerResponseV1? Type614 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Baseten.ListLoopsCheckpointsResponseV1? Type615 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Baseten.ListLoopsCheckpointsQueryParamsV1? Type616 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Baseten.ValidateLoopsCheckpointRequestV1? Type617 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Baseten.ValidateLoopsCheckpointResponseV1? Type618 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Baseten.DeployLoopsCheckpointRequestV1? Type619 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Baseten.DeployLoopsCheckpointResponseV1? Type620 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Baseten.LoopsCheckpointTombstoneV1? Type621 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Baseten.LoopsCheckpointFilesResponseV1? Type622 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Baseten.GetLoopsCheckpointFilesRequestV1? Type623 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Baseten.LoopsCheckpointS3SourceV1? Type624 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Baseten.LoopsCheckpointVolumeSourceV1? Type625 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Baseten.LoopsCheckpointSourceResponseV1? Type626 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Baseten.Source4? Type627 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Baseten.LoopsCheckpointSourceResponseV1SourceDiscriminator? Type628 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Baseten.LoopsCheckpointSourceResponseV1SourceDiscriminatorKind? Type629 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Baseten.SetLoopsCheckpointTtlRequestV1? Type630 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Baseten.LoopsDeploymentStatusV1? Type631 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Baseten.Name? Type632 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Baseten.LoopsDeploymentV1? Type633 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Baseten.ListLoopsDeploymentsResponseV1? Type634 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Baseten.LoopsDeploymentV1>? Type635 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Baseten.ListLoopsDeploymentsRequestV1? Type636 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Baseten.DeactivateLoopsDeploymentResponseV1? Type637 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Baseten.GetLoopsDeploymentResponseV1? Type638 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Baseten.LoopsDebugArchiveFilesResponseV1? Type639 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Baseten.GetLoopsDebugArchiveFilesRequestV1? Type640 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Baseten.GetLoopsDeploymentMetricsRequestV1? Type641 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Baseten.InferenceVolumeByStatusDatapointV1? Type642 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Baseten.LoopsDeploymentMetricsV1? Type643 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Baseten.ResponseTimeDatapointV1>? Type644 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Baseten.ResponseTimeDatapointV1? Type645 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Baseten.InferenceVolumeByStatusDatapointV1>? Type646 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Baseten.LoopsDeploymentNodeMetricsV1>? Type647 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Baseten.LoopsDeploymentNodeMetricsV1? Type648 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Baseten.GetLoopsDeploymentMetricsResponseV1? Type649 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Baseten.GetLoopsDeploymentLogsRequestV1? Type650 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Baseten.TeamTrainingGpuCapacityItemV1? Type651 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Baseten.TrainingGpuCapacityItemV1? Type652 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Baseten.GetTrainingGpuCapacityResponseV1? Type653 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Baseten.TrainingGpuCapacityItemV1>? Type654 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Baseten.TeamTrainingGpuCapacityItemV1>? Type655 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Baseten.PatchTeamTrainingGpuCapacityRequestV1? Type656 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Baseten.PatchTeamTrainingGpuCapacityResponseV1? Type657 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Baseten.TrainingCheckpointTtlPolicyV1? Type658 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Baseten.SetTrainingCheckpointTtlPolicyRequestV1? Type659 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Baseten.ActiveJobAtSubmitV1? Type660 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Baseten.CapacityAtSubmitV1? Type661 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Baseten.PendingJobAheadAtSubmitV1? Type662 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Baseten.QueueEventV1? Type663 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Baseten.GetTrainingJobQueueContextResponseV1? Type664 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Baseten.ActiveJobAtSubmitV1>? Type665 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Baseten.PendingJobAheadAtSubmitV1>? Type666 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Baseten.QueueEventV1>? Type667 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Baseten.GetBlobCredentialsResponseV1? Type668 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Baseten.APIKeyCategory? Type669 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Baseten.CreateAPIKeyRequestV1? Type670 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Baseten.APIKeyV1? Type671 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Baseten.APIKeyInfoV1? Type672 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Baseten.APIKeyOwnerV1? Type673 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Baseten.APIKeysV1? Type674 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Baseten.APIKeyInfoV1>? Type675 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Baseten.APIKeysRequestV1? Type676 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Baseten.APIKeyTombstoneV1? Type677 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Baseten.LimitTypeV1? Type678 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Baseten.ModelAPIOrgDetailsV1? Type679 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Baseten.ModelAPIRateLimitV1? Type680 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Baseten.RateLimitUnitV1? Type681 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Baseten.ModelAPIServiceTierV1? Type682 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Baseten.ModelAPITeamDetailsV1? Type683 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Baseten.ModelAPIRateLimitV1>? Type684 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Baseten.ModelAPIV1? Type685 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Baseten.ModelAPITeamDetailsV1>? Type686 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Baseten.ModelAPIsResponseV1? Type687 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Baseten.ModelAPIV1>? Type688 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Baseten.ModelAPIsRequestV1? Type689 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Baseten.ModelApisUsageBucketV1? Type690 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Baseten.ModelApisUsageResultV1>? Type691 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Baseten.ModelApisUsageResultV1? Type692 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Baseten.ModelApisUsageResponseV1? Type693 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Baseten.ModelApisUsageBucketV1>? Type694 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Baseten.BucketWidth? Type695 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Baseten.UsageDimensionV1? Type696 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Baseten.ModelApisUsageRequestV1? Type697 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Baseten.UsageDimensionV1>? Type698 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Baseten.GetModelAPIMetricsRequestV1? Type699 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Baseten.ModelAPIRequestV1? Type700 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Baseten.EgressRestrictionsV1? Type701 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Baseten.LLMMetricsEndpointRequestV1? Type702 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Baseten.LLMRuntimeV1? Type703 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Baseten.RuntimeOidcV1? Type704 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Baseten.CreateLLMModelRequestV1? Type705 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<object>? Type706 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Baseten.AnyOf<object, global::System.Collections.Generic.IList<string>>? Type707 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Baseten.LLMModelHandleV1? Type708 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Baseten.CreateLLMModelVersionRequestV1? Type709 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Baseten.LibraryListingMetadataV1? Type710 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Baseten.LibraryListingModality>? Type711 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Baseten.LibraryListingModality? Type712 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Baseten.LibraryListingV1? Type713 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Baseten.LibraryListingsV1? Type714 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Baseten.LibraryListingV1>? Type715 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Baseten.CreateLibraryListingRequestV1? Type716 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Baseten.LibraryListingTombstoneV1? Type717 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Baseten.UpdateLibraryListingRequestV1? Type718 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Baseten.BenchmarkSnapshotV1? Type719 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Baseten.LLMBenchmarkMetricsV1? Type720 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Baseten.TTSBenchmarkMetricsV1? Type721 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Baseten.EmbeddingBenchmarkMetricsV1? Type722 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Baseten.LibraryListingVersionV1? Type723 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Baseten.LibraryListingVersionsV1? Type724 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Baseten.LibraryListingVersionV1>? Type725 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Baseten.CreateLibraryListingVersionRequestV1? Type726 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Baseten.LibraryListingVersionTombstoneV1? Type727 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Baseten.UpdateLibraryListingVersionRequestV1? Type728 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Baseten.ModelApisCostBucketV1? Type729 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Baseten.ModelApisCostResultV1>? Type730 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Baseten.ModelApisCostResultV1? Type731 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Baseten.ModelApisCostsResponseV1? Type732 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Baseten.ModelApisCostBucketV1>? Type733 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Baseten.ModelApiCostDimensionV1? Type734 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Baseten.ModelApisCostsRequestV1? Type735 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Baseten.ModelApiCostDimensionV1>? Type736 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Baseten.BillableResourceV1? Type737 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Baseten.ResourceKind? Type738 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Baseten.ChainMetadataV1? Type739 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Baseten.DailyDedicatedUsageV1? Type740 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Baseten.DailyLoopsUsageV1? Type741 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Baseten.LoopsMeterUsageV1? Type742 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Baseten.DailyModelApiUsageV1? Type743 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Baseten.DailyTrainingUsageV1? Type744 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Baseten.DedicatedItemV1? Type745 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Baseten.DailyDedicatedUsageV1>? Type746 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Baseten.DedicatedUsageV1? Type747 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Baseten.DedicatedItemV1>? Type748 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Baseten.LoopsBaseModelItemV1? Type749 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Baseten.DailyLoopsUsageV1>? Type750 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Baseten.LoopsResourceItemV1>? Type751 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Baseten.LoopsResourceItemV1? Type752 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Baseten.LoopsUsageV1? Type753 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Baseten.LoopsBaseModelItemV1>? Type754 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Baseten.ModelApiItemV1? Type755 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Baseten.DailyModelApiUsageV1>? Type756 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Baseten.ModelApisUsageV1? Type757 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Baseten.ModelApiItemV1>? Type758 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Baseten.TrainingItemV1? Type759 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Baseten.DailyTrainingUsageV1>? Type760 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Baseten.TrainingUsageV1? Type761 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Baseten.TrainingItemV1>? Type762 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Baseten.UsageSummaryV1? Type763 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Baseten.UsageSummaryRequestV1? Type764 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Baseten.ToolCallUsageBucketV1? Type765 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Baseten.ToolCallUsageResponseV1? Type766 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Baseten.ToolCallUsageBucketV1>? Type767 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Baseten.ToolCallUsageDimensionV1? Type768 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Baseten.ToolCallUsageRequestV1? Type769 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Baseten.ToolCallUsageDimensionV1>? Type770 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Baseten.UserInfoV1? Type771 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Baseten.UsersResponseV1? Type772 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Baseten.UserInfoV1>? Type773 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Baseten.UsersRequestV1? Type774 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Baseten.AccessAssignmentV1? Type775 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Baseten.AccessGrantedViaV1? Type776 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Baseten.AccessSubjectTypeV1? Type777 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Baseten.AccessResourceSetV1>? Type778 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Baseten.AccessResourceSetV1? Type779 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Baseten.AccessResourceV1>? Type780 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Baseten.AccessResourceV1? Type781 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Baseten.AccessResourceTypeV1? Type782 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Baseten.EffectiveAccessGrantV1? Type783 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Baseten.EffectiveAccessPermissionV1? Type784 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Baseten.EffectiveAccessGrantV1>? Type785 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Baseten.EffectiveAccessV1? Type786 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Baseten.AccessAssignmentV1>? Type787 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Baseten.EffectiveAccessPermissionV1>? Type788 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Baseten.AwsAssumeRoleV1? Type789 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Baseten.OrganizationInfoV1? Type790 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Baseten.UpdateOrganizationRequestV1? Type791 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Baseten.ServiceAccountPresetPermissionsV1? Type792 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Baseten.ServiceAccountPresetTypeV1? Type793 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Baseten.ServiceAccountV1? Type794 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Baseten.ServiceAccountsV1? Type795 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Baseten.ServiceAccountV1>? Type796 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Baseten.ServiceAccountsRequestV1? Type797 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Baseten.ServiceAccountPresetPermissionsRequestV1? Type798 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Baseten.CreateServiceAccountRequestV1? Type799 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Baseten.DeletedServiceAccountV1? Type800 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Baseten.UpdateServiceAccountRequestV1? Type801 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Baseten.PredefinedIdentityProviderKindV1? Type802 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Baseten.PredefinedIdentityProviderV1? Type803 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Baseten.PredefinedIdentityProvidersV1? Type804 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Baseten.PredefinedIdentityProviderV1>? Type805 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Baseten.CustomIdentityProviderConfigV1? Type806 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Baseten.IdentityProviderJwksV1? Type807 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Baseten.IdentityProviderJwksTypeV1? Type808 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Baseten.IdentityProviderV1? Type809 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Baseten.PredefinedIdentityProviderConfigV1? Type810 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Baseten.IdentityProvidersV1? Type811 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Baseten.IdentityProviderV1>? Type812 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Baseten.IdentityProviderTypeV1? Type813 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Baseten.IdentityProvidersRequestV1? Type814 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Baseten.CreateCustomIdentityProviderConfigV1? Type815 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Baseten.RequestIdentityProviderJwksV1? Type816 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Baseten.CreatePredefinedIdentityProviderConfigV1? Type817 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Baseten.CreateIdentityProviderRequestV1? Type818 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Baseten.VerifyCustomIdentityProviderConfigV1? Type819 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Baseten.VerifyPredefinedIdentityProviderConfigV1? Type820 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Baseten.VerifyIdentityProviderRequestV1? Type821 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Baseten.VerificationV1? Type822 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Baseten.DeletedIdentityProviderV1? Type823 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Baseten.UpdateCustomIdentityProviderConfigV1? Type824 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Baseten.UpdateIdentityProviderRequestV1? Type825 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Baseten.AccessTrustRuleV1? Type826 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Baseten.AccessTrustRulesV1? Type827 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Baseten.AccessTrustRuleV1>? Type828 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Baseten.AccessTrustRulesRequestV1? Type829 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Baseten.CreateAccessTrustRuleRequestV1? Type830 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Baseten.VerifyAccessTrustRuleRequestV1? Type831 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Baseten.DeletedAccessTrustRuleV1? Type832 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Baseten.UpdateAccessTrustRuleRequestV1? Type833 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Baseten.AccessPermissionCategoryV1? Type834 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Baseten.AccessResourceTypeV1>? Type835 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Baseten.AccessPermissionV1? Type836 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Baseten.AccessRoleKindV1>? Type837 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Baseten.AccessRoleKindV1? Type838 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Baseten.AccessPermissionsV1? Type839 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Baseten.AccessPermissionCategoryV1>? Type840 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Baseten.AccessPermissionV1>? Type841 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Baseten.AccessRoleV1? Type842 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Baseten.AccessRolesV1? Type843 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Baseten.AccessRoleV1>? Type844 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Baseten.AccessRolesRequestV1? Type845 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Baseten.CreateAccessRoleRequestV1? Type846 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Baseten.AccessRoleDetailV1? Type847 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Baseten.AccessRoleDetailV1>? Type848 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Baseten.AccessRoleTombstoneV1? Type849 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Baseten.DeleteAccessRoleRequestV1? Type850 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Baseten.AccessRoleRequestV1? Type851 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Baseten.UpdateAccessRoleRequestV1? Type852 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Baseten.AccessAssignmentsV1? Type853 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Baseten.AccessAssignmentsRequestV1? Type854 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Baseten.AccessResourceRequestV1? Type855 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Baseten.AccessResourceSetRequestV1? Type856 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Baseten.AccessResourceRequestV1>? Type857 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Baseten.CreateAccessAssignmentRequestV1? Type858 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Baseten.AccessResourceSetRequestV1>? Type859 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Baseten.AccessAssignmentTombstoneV1? Type860 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Baseten.AccessCheckV1? Type861 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Baseten.CheckAccessRequestV1? Type862 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Baseten.AccessCheckV1>? Type863 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Baseten.AccessCheckDisallowedReasonV1? Type864 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Baseten.AccessCheckResultV1? Type865 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Baseten.CheckAccessResponseV1? Type866 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Baseten.AccessCheckResultV1>? Type867 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Baseten.TokenExchangeRequestV1? Type868 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Baseten.TokenExchangeResponseV1? Type869 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Baseten.GatewayEventTokensV1? Type870 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Baseten.GatewayEventV1? Type871 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Baseten.GatewayEventsResponseV1? Type872 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Baseten.GatewayEventV1>? Type873 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Baseten.GatewayEventsRequestV1? Type874 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Baseten.ExploreCostV1? Type875 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Baseten.ExploreCostValuesV1? Type876 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Baseten.ExploreMetadataAPIFormatsV1? Type877 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Baseten.ExploreMetadataV1? Type878 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Baseten.ExploreMetadataResponseV1? Type879 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Baseten.ExploreMetadataV1>? Type880 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Baseten.ExploreMetadataRequestV1? Type881 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Baseten.CreateGridTokenRequestV1? Type882 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Baseten.GridTokenV1? Type883 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Baseten.GridRouteAliasKindV1? Type884 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Baseten.GridRouteAliasV1? Type885 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Baseten.GridRouteClassifierV1? Type886 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Baseten.GridRouteClassifierV1SupportedTradeoff>? Type887 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Baseten.GridRouteClassifierV1SupportedTradeoff? Type888 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Baseten.GridRouteFallbackRuleV1? Type889 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Baseten.TargetsItem>? Type890 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Baseten.TargetsItem? Type891 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Baseten.GridRouteTargetBasetenModelAPIV1? Type892 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Baseten.GridRouteTargetConnectionV1? Type893 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Baseten.GridRouteTargetIntelligentV1? Type894 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Baseten.GridRouteFallbackRuleV1TargetDiscriminator? Type895 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Baseten.GridRouteFallbackRuleV1TargetDiscriminatorType? Type896 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Baseten.ConditionsItem>? Type897 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Baseten.ConditionsItem? Type898 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Baseten.GridRouteUpstreamErrorFallbackConditionV1? Type899 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Baseten.GridRouteFallbackRuleV1ConditionDiscriminator? Type900 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Baseten.GridRouteFallbackRuleV1ConditionDiscriminatorType? Type901 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Baseten.GridRouteFallbacksV1? Type902 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Baseten.GridRouteFallbackRuleV1>? Type903 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Baseten.GridRouteMetadataV1? Type904 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Baseten.GridRouteMetadataV1ApiFormat>? Type905 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Baseten.GridRouteMetadataV1ApiFormat? Type906 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Baseten.GridRouteTargetIntelligentV1Tradeoff? Type907 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Baseten.GridRouteV1? Type908 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Baseten.GridRouteAliasV1>? Type909 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Baseten.Target? Type910 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Baseten.GridRouteV1TargetDiscriminator? Type911 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Baseten.GridRouteV1TargetDiscriminatorType? Type912 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Baseten.GridRoutesResponseV1? Type913 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Baseten.GridRouteV1>? Type914 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Baseten.GridRoutesRequestV1? Type915 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Baseten.UpsertGridRouteFallbackRuleV1? Type916 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Baseten.TargetsItem2>? Type917 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Baseten.TargetsItem2? Type918 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Baseten.UpsertGridRouteTargetBasetenModelAPIV1? Type919 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Baseten.UpsertGridRouteTargetConnectionV1? Type920 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Baseten.UpsertGridRouteTargetIntelligentV1? Type921 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Baseten.UpsertGridRouteFallbackRuleV1TargetDiscriminator? Type922 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Baseten.UpsertGridRouteFallbackRuleV1TargetDiscriminatorType? Type923 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Baseten.ConditionsItem2>? Type924 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Baseten.ConditionsItem2? Type925 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Baseten.UpsertGridRouteUpstreamErrorFallbackConditionV1? Type926 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Baseten.UpsertGridRouteFallbackRuleV1ConditionDiscriminator? Type927 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Baseten.UpsertGridRouteFallbackRuleV1ConditionDiscriminatorType? Type928 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Baseten.UpsertGridRouteFallbacksV1? Type929 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Baseten.UpsertGridRouteFallbackRuleV1>? Type930 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Baseten.UpsertGridRouteTargetIntelligentV1Tradeoff? Type931 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Baseten.CreateGridRouteRequestV1? Type932 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Baseten.Target2? Type933 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Baseten.CreateGridRouteRequestV1TargetDiscriminator? Type934 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Baseten.CreateGridRouteRequestV1TargetDiscriminatorType? Type935 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Baseten.GridProviderV1? Type936 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Baseten.GridRouteUsageBucketV1? Type937 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Baseten.GridRouteUsageResultV1>? Type938 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Baseten.GridRouteUsageResultV1? Type939 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Baseten.GridRouteUsageHarnessV1? Type940 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Baseten.GridRouteUsageResponseV1? Type941 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Baseten.GridRouteUsageBucketV1>? Type942 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Baseten.GridRouteUsageDimensionV1? Type943 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Baseten.GridRouteUsageRequestV1? Type944 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Baseten.GridRouteUsageDimensionV1>? Type945 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Baseten.GridProviderV1>? Type946 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Baseten.GridRouteUsageHarnessV1>? Type947 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Baseten.GridRouteTombstoneV1? Type948 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Baseten.UpdateGridRouteRequestV1? Type949 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Baseten.GridHarnessDefaultsV1? Type950 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Baseten.GridHarnessModelsV1? Type951 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Baseten.GridHarnessModelV1? Type952 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Baseten.GridSettingSourceV1? Type953 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Baseten.GridTeamSpendLimitSettingV1? Type954 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Baseten.GridTeamSettingsV1? Type955 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Baseten.GridTeamSettingsRequestV1? Type956 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Baseten.UpdateGridHarnessDefaultsV1? Type957 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Baseten.UpdateGridHarnessModelsV1? Type958 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Baseten.UpdateGridTeamSpendLimitSettingV1? Type959 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Baseten.UpdateGridTeamSettingsRequestV1? Type960 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Baseten.GridEffectiveSpendLimitV1? Type961 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Baseten.GridSpendBlockedByV1? Type962 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Baseten.GridSpendLimitSettingV1? Type963 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Baseten.GridSpendLimitTeamDefaultV1? Type964 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Baseten.GridTeamUserSettingsV1? Type965 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Baseten.GridTeamUserSettingsListV1? Type966 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Baseten.GridTeamUserSettingsV1>? Type967 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Baseten.GridTeamUserSettingsListRequestV1? Type968 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Baseten.UpdateGridSpendLimitSettingV1? Type969 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Baseten.UpdateGridUserSettingsRequestV1? Type970 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Baseten.GridConnectionBedrockAccessKeysAuthV1? Type971 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Baseten.GridConnectionBedrockApiKeyAuthV1? Type972 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Baseten.GridConnectionConfigAnthropicV1? Type973 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Baseten.GridConnectionConfigAzureV1? Type974 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Baseten.GridConnectionConfigBedrockV1? Type975 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Baseten.Auth? Type976 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Baseten.GridConnectionConfigBedrockV1AuthDiscriminator? Type977 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Baseten.GridConnectionConfigBedrockV1AuthDiscriminatorMethod? Type978 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Baseten.GridConnectionConfigOpenAIV1? Type979 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Baseten.GridConnectionConfigVertexV1? Type980 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Baseten.GridConnectionConfigXAIV1? Type981 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Baseten.GridConnectionV1? Type982 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Baseten.Config? Type983 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Baseten.GridConnectionV1ConfigDiscriminator? Type984 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Baseten.GridConnectionV1ConfigDiscriminatorProvider? Type985 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Baseten.GridConnectionsResponseV1? Type986 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Baseten.GridConnectionV1>? Type987 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Baseten.GridConnectionsRequestV1? Type988 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Baseten.UpsertGridConnectionBedrockAccessKeysAuthV1? Type989 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Baseten.UpsertGridConnectionBedrockApiKeyAuthV1? Type990 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Baseten.UpsertGridConnectionConfigAnthropicV1? Type991 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Baseten.UpsertGridConnectionConfigAzureV1? Type992 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Baseten.UpsertGridConnectionConfigBedrockV1? Type993 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Baseten.Auth2? Type994 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Baseten.UpsertGridConnectionConfigBedrockV1AuthDiscriminator? Type995 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Baseten.UpsertGridConnectionConfigBedrockV1AuthDiscriminatorMethod? Type996 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Baseten.UpsertGridConnectionConfigOpenAIV1? Type997 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Baseten.UpsertGridConnectionConfigVertexV1? Type998 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Baseten.UpsertGridConnectionConfigXAIV1? Type999 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Baseten.CreateGridConnectionRequestV1? Type1000 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Baseten.Config2? Type1001 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Baseten.CreateGridConnectionRequestV1ConfigDiscriminator? Type1002 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Baseten.CreateGridConnectionRequestV1ConfigDiscriminatorProvider? Type1003 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Baseten.GridConnectionTombstoneV1? Type1004 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Baseten.UpdateGridConnectionRequestV1? Type1005 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Baseten.Config3? Type1006 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Baseten.UpdateGridConnectionRequestV1ConfigDiscriminator? Type1007 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Baseten.UpdateGridConnectionRequestV1ConfigDiscriminatorProvider? Type1008 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Baseten.GridRouteClassifiersResponseV1? Type1009 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Baseten.GridRouteClassifierV1>? Type1010 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Baseten.GridRouteClassifiersRequestV1? Type1011 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Baseten.EndpointTargetV1? Type1012 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Baseten.GatewayEndpointProviderV1? Type1013 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Baseten.VertexTargetConfigV1? Type1014 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Baseten.EndpointV1? Type1015 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Baseten.SharedEndpointRegionV1? Type1016 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Baseten.EndpointTargetV1>? Type1017 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Baseten.EndpointsResponseV1? Type1018 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Baseten.EndpointV1>? Type1019 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Baseten.EndpointTargetRequestV1? Type1020 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Baseten.CreateEndpointRequestV1? Type1021 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Baseten.EndpointTargetRequestV1>? Type1022 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Baseten.EndpointTombstoneV1? Type1023 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Baseten.UpdateEndpointRequestV1? Type1024 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Baseten.EffectiveModelConfigV1? Type1025 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Baseten.EffectiveRateLimitV1>? Type1026 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Baseten.EffectiveRateLimitV1? Type1027 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Baseten.EffectiveUsageLimitV1>? Type1028 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Baseten.EffectiveUsageLimitV1? Type1029 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Baseten.UsageLimitUnitV1? Type1030 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Baseten.GroupHierarchyV1? Type1031 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Baseten.LimitEnforcementV1? Type1032 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Baseten.GroupMetadataV1? Type1033 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Baseten.GroupV1? Type1034 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Baseten.ModelConfigV1>? Type1035 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Baseten.ModelConfigV1? Type1036 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Baseten.EffectiveModelConfigV1>? Type1037 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Baseten.RateLimitV1>? Type1038 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Baseten.RateLimitV1? Type1039 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Baseten.UsageLimitV1>? Type1040 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Baseten.UsageLimitV1? Type1041 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Baseten.GroupsResponseV1? Type1042 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Baseten.GroupV1>? Type1043 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Baseten.CreateGroupHierarchyV1? Type1044 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Baseten.CreateGroupRequestV1? Type1045 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Baseten.UpdateGroupMetadataV1? Type1046 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Baseten.UpdateGroupRequestV1? Type1047 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Baseten.GatewayKeyInfoV1? Type1048 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Baseten.KeysForGroupResponseV1? Type1049 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Baseten.GatewayKeyInfoV1>? Type1050 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Baseten.CreateApiKeyForGroupRequestV1? Type1051 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Baseten.CreateApiKeyForGroupResponseV1? Type1052 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Baseten.RegisterAPIKeyRequestV1? Type1053 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Baseten.RegisterAPIKeyResponseV1? Type1054 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Baseten.SandboxLogsV1? Type1055 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Baseten.SandboxLogEntryV1>? Type1056 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Baseten.SandboxLogEntryV1? Type1057 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Baseten.SandboxMetricModeV1? Type1058 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Baseten.SandboxMetricNameV1? Type1059 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Baseten.SandboxMetricsV1? Type1060 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Baseten.SandboxMetricDescriptorV1>? Type1061 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Baseten.SandboxMetricDescriptorV1? Type1062 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Baseten.SandboxMetricValueSetV1>? Type1063 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Baseten.SandboxMetricValueSetV1? Type1064 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Baseten.SandboxMetricDescriptorV1UnitHint? Type1065 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Baseten.SandboxMetricDescriptorV1Kind? Type1066 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Baseten.GetSandboxConfigurationResponseV1? Type1067 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Baseten.SandboxRegionV1>? Type1068 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Baseten.SandboxRegionV1? Type1069 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Baseten.SandboxRegionV1InfoGeneration? Type1070 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Baseten.SandboxImageBuildLogV1? Type1071 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Baseten.SandboxImageBuildLogsResponseV1? Type1072 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Baseten.SandboxImageBuildLogV1>? Type1073 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Baseten.SandboxLifecycleV1? Type1074 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Baseten.SandboxExpirationPolicyV1>? Type1075 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Baseten.SandboxExpirationPolicyV1? Type1076 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Baseten.SandboxTTLIdleExpirationPolicyV1? Type1077 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Baseten.SandboxTTLMaxAgeExpirationPolicyV1? Type1078 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Baseten.SandboxDateExpirationPolicyV1? Type1079 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Baseten.SandboxExpirationPolicyV1Discriminator? Type1080 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Baseten.SandboxExpirationPolicyV1DiscriminatorType? Type1081 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Baseten.SandboxTTLIdleExpirationPolicyV1Action? Type1082 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Baseten.SandboxTTLIdleExpirationPolicyV1Type? Type1083 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Baseten.SandboxTTLMaxAgeExpirationPolicyV1Action? Type1084 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Baseten.SandboxTTLMaxAgeExpirationPolicyV1Type? Type1085 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Baseten.SandboxDateExpirationPolicyV1Action? Type1086 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Baseten.SandboxDateExpirationPolicyV1Type? Type1087 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Baseten.SandboxEnvV1? Type1088 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Baseten.SandboxPortV1>? Type1089 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Baseten.SandboxPortV1? Type1090 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Baseten.SandboxPortV1Protocol? Type1091 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Baseten.SandboxFilesystemV1? Type1092 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Baseten.OneOf<string, int?>? Type1093 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Baseten.SandboxNetworkV1? Type1094 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Baseten.SandboxFirewallConfigV1? Type1095 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Baseten.SandboxProxyConfigV1? Type1096 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Baseten.SandboxFirewallConfigV1Ruleset>? Type1097 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Baseten.SandboxFirewallConfigV1Ruleset? Type1098 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Baseten.SandboxProxyTargetV1>? Type1099 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Baseten.SandboxProxyTargetV1? Type1100 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Baseten.SandboxConfigurationV1? Type1101 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Baseten.SandboxEnvV1>? Type1102 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Baseten.SandboxVolumeAttachmentV1>? Type1103 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Baseten.SandboxVolumeAttachmentV1? Type1104 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Baseten.CreateSandboxRequestV1? Type1105 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Baseten.UpdateSandboxRequestV1? Type1106 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Baseten.SandboxV1? Type1107 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Baseten.SandboxV1Variant2? Type1108 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Baseten.SandboxStatusV1? Type1109 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Baseten.SandboxApiPaginationV1? Type1110 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Baseten.ListSandboxesResponseV1? Type1111 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Baseten.SandboxV1>? Type1112 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Baseten.ListSandboxImagesResponseV1? Type1113 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Baseten.SandboxImageV1>? Type1114 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Baseten.SandboxImageV1? Type1115 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Baseten.ListSandboxImageTagsResponseV1? Type1116 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Baseten.SandboxImageTagV1>? Type1117 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Baseten.SandboxImageTagV1? Type1118 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Baseten.SandboxImageStatusV1? Type1119 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Baseten.PushSandboxImageRequestV1? Type1120 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Baseten.PushSandboxImageResponseV1? Type1121 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Baseten.SandboxLibraryImageVolumeV1? Type1122 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Baseten.SandboxLibraryImageCreationOptionsV1? Type1123 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Baseten.SandboxLibraryImageVolumeV1>? Type1124 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Baseten.SandboxLibraryImageV1? Type1125 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Baseten.ListSandboxLibraryImagesResponseV1? Type1126 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Baseten.SandboxLibraryImageV1>? Type1127 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Baseten.CleanupSandboxImagesResponseV1? Type1128 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Baseten.SandboxPreviewStatusV1? Type1129 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Baseten.SandboxPreviewConfigurationV1? Type1130 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Baseten.CreateSandboxPreviewRequestV1? Type1131 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Baseten.CreateSandboxPreviewRequestV1Variant2? Type1132 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Baseten.UpdateSandboxPreviewRequestV1? Type1133 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Baseten.UpdateSandboxPreviewRequestV1Variant2? Type1134 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Baseten.SandboxPreviewV1? Type1135 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Baseten.SandboxPreviewV1Variant2? Type1136 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Baseten.ListSandboxPreviewsResponseV1? Type1137 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Baseten.SandboxPreviewV1>? Type1138 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Baseten.CreateSandboxPreviewTokenRequestV1? Type1139 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Baseten.SandboxPreviewTokenV1? Type1140 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Baseten.ListSandboxPreviewTokensResponseV1? Type1141 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Baseten.SandboxPreviewTokenV1>? Type1142 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Baseten.SandboxVolumeStatusV1? Type1143 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Baseten.CreateSandboxVolumeRequestV1? Type1144 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Baseten.UpdateSandboxVolumeRequestV1? Type1145 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Baseten.SandboxVolumeV1? Type1146 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Baseten.ListSandboxVolumesResponseV1? Type1147 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Baseten.SandboxVolumeV1>? Type1148 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Baseten.DriveStatusV1? Type1149 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Baseten.CreateDriveRequestV1? Type1150 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Baseten.UpdateDriveRequestV1? Type1151 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Baseten.DriveV1? Type1152 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Baseten.ListDrivesResponseV1? Type1153 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Baseten.DriveV1>? Type1154 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Baseten.SandboxMetricNameV1>? Type1155 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Baseten.SandboxVolumeStatusV1>? Type1156 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Baseten.DriveStatusV1>? Type1157 { get; set; }

        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Baseten.TelemetryExportConfigV1>? ListType0 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Baseten.VolumeTagV1>? ListType1 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Baseten.VolumeV1>? ListType2 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Baseten.VolumeTokenScopeV1>? ListType3 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<string>? ListType4 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Baseten.VolumeSyncV1>? ListType5 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Baseten.VolumeVersionV1>? ListType6 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Baseten.TokenScopeV1>? ListType7 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Baseten.SecretV1>? ListType8 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Baseten.SecretDeploymentUsageV1>? ListType9 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Baseten.EnvironmentGroupUserV1>? ListType10 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Baseten.EnvironmentGroupV1>? ListType11 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Baseten.TeamV1>? ListType12 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Baseten.TeamUserAccessRoleV1>? ListType13 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Baseten.TeamUserV1>? ListType14 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Baseten.RegionV1>? ListType15 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Baseten.InstanceTypeV1>? ListType16 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Baseten.InstanceTypeWithPriceV1>? ListType17 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Baseten.AutoscalingScheduleWeekdayV1>? ListType18 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Baseten.SchedulesItem2>? ListType19 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Baseten.AuditLogEventAutoscalingScheduleUpsertV1>? ListType20 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Baseten.AuditLogEventAutoscalingScheduleChangeV1>? ListType21 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Baseten.AuditLogEventDefaultRoleV1>? ListType22 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Baseten.AuditLogEventRoleAssignmentResourceSetV1>? ListType23 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Baseten.AuditLogEventRoleAssignmentResourceV1>? ListType24 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Baseten.AuditLogEventInvitedUserTeamAssignmentV1>? ListType25 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Baseten.AuditLogEntryV1>? ListType26 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Baseten.AuditLogEventTypeGroupV1>? ListType27 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Baseten.AuditLogSourceV1>? ListType28 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Baseten.ModelV1>? ListType29 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Baseten.DeploymentV1>? ListType30 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Baseten.HotLoadReplicaV1>? ListType31 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Baseten.LogV1>? ListType32 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Baseten.PatchOpsItem>? ListType33 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::System.Collections.Generic.Dictionary<string, string>>? ListType34 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::System.Collections.Generic.List<double?>>? ListType35 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<double?>? ListType36 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Baseten.MetricDescriptorV1>? ListType37 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Baseten.MetricValueSetV1>? ListType38 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Baseten.StartupPhaseSummaryV1>? ListType39 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Baseten.StartupAttemptV1>? ListType40 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Baseten.StartupOutcomeV1>? ListType41 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Baseten.StartupPhasePercentilesV1>? ListType42 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Baseten.DeploymentReplicaV1>? ListType43 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Baseten.DeploymentReplicaStatusV1>? ListType44 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Baseten.SchedulesItem>? ListType45 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Baseten.TrafficRoutingRuleV1>? ListType46 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Baseten.TrafficRoutingTargetV1>? ListType47 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Baseten.EnvironmentV1>? ListType48 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Baseten.TrafficRoutingTargetUpsertV1>? ListType49 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Baseten.TrafficRoutingRuleUpsertV1>? ListType50 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Baseten.ChainV1>? ListType51 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Baseten.ChainletV1>? ListType52 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Baseten.ChainDeploymentV1>? ListType53 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Baseten.ChainletEnvironmentSettingsRequestV1>? ListType54 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Baseten.ChainletEnvironmentSettingsV1>? ListType55 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Baseten.ChainletEnvironmentAutoscalingSettingsUpdateV1>? ListType56 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Baseten.ChainletEnvironmentInstanceTypeUpdateV1>? ListType57 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Baseten.TrainingBDNMountResponseV1>? ListType58 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Baseten.TrainingProjectV1>? ListType59 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Baseten.TrainingJobV1>? ListType60 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Baseten.CreateTrainingJobS3Artifact>? ListType61 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Baseten.CreateJobWeightConfigV1>? ListType62 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Baseten.CheckpointsItem>? ListType63 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Baseten.TrainingBDNMountV1>? ListType64 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Baseten.TrainingJobMetricV1>? ListType65 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.Dictionary<string, global::System.Collections.Generic.List<global::Baseten.TrainingJobMetricV1>>? ListType66 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Baseten.TrainingJobNodeMetricsV1>? ListType67 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Baseten.TrainingJobCheckpointV1>? ListType68 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Baseten.CheckpointFile>? ListType69 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Baseten.AuthCodeV1>? ListType70 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Baseten.FileSummary>? ListType71 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Baseten.OrderByV1>? ListType72 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Baseten.SupportedModelV1>? ListType73 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Baseten.LoopsRunV1>? ListType74 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Baseten.LoopsCheckpointV1>? ListType75 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Baseten.LoopsSamplerV1>? ListType76 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Baseten.LoopsDeploymentV1>? ListType77 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Baseten.ResponseTimeDatapointV1>? ListType78 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Baseten.InferenceVolumeByStatusDatapointV1>? ListType79 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Baseten.LoopsDeploymentNodeMetricsV1>? ListType80 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Baseten.TrainingGpuCapacityItemV1>? ListType81 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Baseten.TeamTrainingGpuCapacityItemV1>? ListType82 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Baseten.ActiveJobAtSubmitV1>? ListType83 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Baseten.PendingJobAheadAtSubmitV1>? ListType84 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Baseten.QueueEventV1>? ListType85 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Baseten.APIKeyInfoV1>? ListType86 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Baseten.ModelAPIRateLimitV1>? ListType87 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Baseten.ModelAPITeamDetailsV1>? ListType88 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Baseten.ModelAPIV1>? ListType89 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Baseten.ModelApisUsageResultV1>? ListType90 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Baseten.ModelApisUsageBucketV1>? ListType91 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Baseten.UsageDimensionV1>? ListType92 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<object>? ListType93 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Baseten.AnyOf<object, global::System.Collections.Generic.List<string>>? ListType94 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Baseten.LibraryListingModality>? ListType95 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Baseten.LibraryListingV1>? ListType96 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Baseten.LibraryListingVersionV1>? ListType97 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Baseten.ModelApisCostResultV1>? ListType98 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Baseten.ModelApisCostBucketV1>? ListType99 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Baseten.ModelApiCostDimensionV1>? ListType100 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Baseten.DailyDedicatedUsageV1>? ListType101 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Baseten.DedicatedItemV1>? ListType102 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Baseten.DailyLoopsUsageV1>? ListType103 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Baseten.LoopsResourceItemV1>? ListType104 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Baseten.LoopsBaseModelItemV1>? ListType105 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Baseten.DailyModelApiUsageV1>? ListType106 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Baseten.ModelApiItemV1>? ListType107 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Baseten.DailyTrainingUsageV1>? ListType108 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Baseten.TrainingItemV1>? ListType109 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Baseten.ToolCallUsageBucketV1>? ListType110 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Baseten.ToolCallUsageDimensionV1>? ListType111 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Baseten.UserInfoV1>? ListType112 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Baseten.AccessResourceSetV1>? ListType113 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Baseten.AccessResourceV1>? ListType114 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Baseten.EffectiveAccessGrantV1>? ListType115 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Baseten.AccessAssignmentV1>? ListType116 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Baseten.EffectiveAccessPermissionV1>? ListType117 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Baseten.ServiceAccountV1>? ListType118 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Baseten.PredefinedIdentityProviderV1>? ListType119 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Baseten.IdentityProviderV1>? ListType120 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Baseten.AccessTrustRuleV1>? ListType121 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Baseten.AccessResourceTypeV1>? ListType122 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Baseten.AccessRoleKindV1>? ListType123 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Baseten.AccessPermissionCategoryV1>? ListType124 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Baseten.AccessPermissionV1>? ListType125 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Baseten.AccessRoleV1>? ListType126 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Baseten.AccessRoleDetailV1>? ListType127 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Baseten.AccessResourceRequestV1>? ListType128 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Baseten.AccessResourceSetRequestV1>? ListType129 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Baseten.AccessCheckV1>? ListType130 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Baseten.AccessCheckResultV1>? ListType131 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Baseten.GatewayEventV1>? ListType132 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Baseten.ExploreMetadataV1>? ListType133 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Baseten.GridRouteClassifierV1SupportedTradeoff>? ListType134 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Baseten.TargetsItem>? ListType135 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Baseten.ConditionsItem>? ListType136 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Baseten.GridRouteFallbackRuleV1>? ListType137 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Baseten.GridRouteMetadataV1ApiFormat>? ListType138 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Baseten.GridRouteAliasV1>? ListType139 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Baseten.GridRouteV1>? ListType140 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Baseten.TargetsItem2>? ListType141 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Baseten.ConditionsItem2>? ListType142 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Baseten.UpsertGridRouteFallbackRuleV1>? ListType143 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Baseten.GridRouteUsageResultV1>? ListType144 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Baseten.GridRouteUsageBucketV1>? ListType145 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Baseten.GridRouteUsageDimensionV1>? ListType146 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Baseten.GridProviderV1>? ListType147 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Baseten.GridRouteUsageHarnessV1>? ListType148 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Baseten.GridTeamUserSettingsV1>? ListType149 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Baseten.GridConnectionV1>? ListType150 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Baseten.GridRouteClassifierV1>? ListType151 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Baseten.EndpointTargetV1>? ListType152 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Baseten.EndpointV1>? ListType153 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Baseten.EndpointTargetRequestV1>? ListType154 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Baseten.EffectiveRateLimitV1>? ListType155 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Baseten.EffectiveUsageLimitV1>? ListType156 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Baseten.ModelConfigV1>? ListType157 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Baseten.EffectiveModelConfigV1>? ListType158 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Baseten.RateLimitV1>? ListType159 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Baseten.UsageLimitV1>? ListType160 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Baseten.GroupV1>? ListType161 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Baseten.GatewayKeyInfoV1>? ListType162 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Baseten.SandboxLogEntryV1>? ListType163 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Baseten.SandboxMetricDescriptorV1>? ListType164 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Baseten.SandboxMetricValueSetV1>? ListType165 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Baseten.SandboxRegionV1>? ListType166 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Baseten.SandboxImageBuildLogV1>? ListType167 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Baseten.SandboxExpirationPolicyV1>? ListType168 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Baseten.SandboxPortV1>? ListType169 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Baseten.SandboxFirewallConfigV1Ruleset>? ListType170 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Baseten.SandboxProxyTargetV1>? ListType171 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Baseten.SandboxEnvV1>? ListType172 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Baseten.SandboxVolumeAttachmentV1>? ListType173 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Baseten.SandboxV1>? ListType174 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Baseten.SandboxImageV1>? ListType175 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Baseten.SandboxImageTagV1>? ListType176 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Baseten.SandboxLibraryImageVolumeV1>? ListType177 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Baseten.SandboxLibraryImageV1>? ListType178 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Baseten.SandboxPreviewV1>? ListType179 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Baseten.SandboxPreviewTokenV1>? ListType180 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Baseten.SandboxVolumeV1>? ListType181 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Baseten.DriveV1>? ListType182 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Baseten.SandboxMetricNameV1>? ListType183 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Baseten.SandboxVolumeStatusV1>? ListType184 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Baseten.DriveStatusV1>? ListType185 { get; set; }
    }
}