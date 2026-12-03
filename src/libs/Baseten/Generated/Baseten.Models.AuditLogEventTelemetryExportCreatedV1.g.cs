
#nullable enable

namespace Baseten
{
    /// <summary>
    /// A telemetry export configuration was created.
    /// </summary>
    public sealed partial class AuditLogEventTelemetryExportCreatedV1
    {
        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("telemetry_export_configuration_id")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required string TelemetryExportConfigurationId { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("export_type")]
        public global::Baseten.AuditLogEventTelemetryExportCreatedV1ExportType? ExportType { get; set; }

        /// <summary>
        ///
        /// </summary>
        /// <default>"TELEMETRY_EXPORT_CREATED"</default>
        [global::System.Text.Json.Serialization.JsonPropertyName("event_type")]
        public string EventType { get; set; } = "TELEMETRY_EXPORT_CREATED";

        /// <summary>
        /// Whether this save asked to enroll the organization's existing deployments in metrics export. Enrollment runs in the background after the save.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("enroll_existing_deployments")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required bool EnrollExistingDeployments { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="AuditLogEventTelemetryExportCreatedV1" /> class.
        /// </summary>
        /// <param name="telemetryExportConfigurationId"></param>
        /// <param name="enrollExistingDeployments">
        /// Whether this save asked to enroll the organization's existing deployments in metrics export. Enrollment runs in the background after the save.
        /// </param>
        /// <param name="exportType"></param>
        /// <param name="eventType"></param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public AuditLogEventTelemetryExportCreatedV1(
            string telemetryExportConfigurationId,
            bool enrollExistingDeployments,
            global::Baseten.AuditLogEventTelemetryExportCreatedV1ExportType? exportType,
            string eventType = "TELEMETRY_EXPORT_CREATED")
        {
            this.TelemetryExportConfigurationId = telemetryExportConfigurationId ?? throw new global::System.ArgumentNullException(nameof(telemetryExportConfigurationId));
            this.ExportType = exportType;
            this.EventType = eventType;
            this.EnrollExistingDeployments = enrollExistingDeployments;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="AuditLogEventTelemetryExportCreatedV1" /> class.
        /// </summary>
        public AuditLogEventTelemetryExportCreatedV1()
        {
        }

    }
}