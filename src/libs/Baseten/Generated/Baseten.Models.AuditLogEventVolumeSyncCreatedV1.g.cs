
#nullable enable

namespace Baseten
{
    /// <summary>
    /// A volume sync was started into a volume.
    /// </summary>
    public sealed partial class AuditLogEventVolumeSyncCreatedV1
    {
        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("volume_ref")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required string VolumeRef { get; set; }

        /// <summary>
        /// Where the volume is stored: BASETEN_CLOUD, SINGLE_TENANT, or SELF_HOSTED. The same volume_ref under two hostings names two different volumes.<br/>
        /// Default Value: BASETEN_CLOUD
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("hosting")]
        public string? Hosting { get; set; }

        /// <summary>
        ///
        /// </summary>
        /// <default>"VOLUME_SYNC_CREATED"</default>
        [global::System.Text.Json.Serialization.JsonPropertyName("event_type")]
        public string EventType { get; set; } = "VOLUME_SYNC_CREATED";

        /// <summary>
        /// ID of the volume sync, as the volume syncs API returns it.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("sync_id")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required string SyncId { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="AuditLogEventVolumeSyncCreatedV1" /> class.
        /// </summary>
        /// <param name="volumeRef"></param>
        /// <param name="syncId">
        /// ID of the volume sync, as the volume syncs API returns it.
        /// </param>
        /// <param name="hosting">
        /// Where the volume is stored: BASETEN_CLOUD, SINGLE_TENANT, or SELF_HOSTED. The same volume_ref under two hostings names two different volumes.<br/>
        /// Default Value: BASETEN_CLOUD
        /// </param>
        /// <param name="eventType"></param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public AuditLogEventVolumeSyncCreatedV1(
            string volumeRef,
            string syncId,
            string? hosting,
            string eventType = "VOLUME_SYNC_CREATED")
        {
            this.VolumeRef = volumeRef ?? throw new global::System.ArgumentNullException(nameof(volumeRef));
            this.Hosting = hosting;
            this.EventType = eventType;
            this.SyncId = syncId ?? throw new global::System.ArgumentNullException(nameof(syncId));
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="AuditLogEventVolumeSyncCreatedV1" /> class.
        /// </summary>
        public AuditLogEventVolumeSyncCreatedV1()
        {
        }

    }
}