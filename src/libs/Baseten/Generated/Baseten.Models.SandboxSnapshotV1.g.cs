
#nullable enable

namespace Baseten
{
    /// <summary>
    /// A snapshot of a sandbox's memory and filesystem. It belongs to the team and outlives the sandbox it was taken from.<br/>
    /// Example: {"id":"6f1c2b9e-4d0a-4c47-9a53-2f7e1d8b3c10","name":"before-migration","sandbox_name":"baseten-api-review-0916","sandbox_deleted":false,"status":"READY","region":"us-pdx-1","image":"baseten/base-image:latest","memory":4096,"created_at":"2026-09-16T22:02:11Z","created_by":"sandbox-automation"}
    /// </summary>
    public sealed partial class SandboxSnapshotV1
    {
        /// <summary>
        /// Identifier of the snapshot, unique in the team. The snapshot routes address it by this id.<br/>
        /// Example: 6f1c2b9e-4d0a-4c47-9a53-2f7e1d8b3c10
        /// </summary>
        /// <example>6f1c2b9e-4d0a-4c47-9a53-2f7e1d8b3c10</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("id")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required string Id { get; set; }

        /// <summary>
        /// Name of the snapshot, unique among the snapshots of its sandbox.<br/>
        /// Example: before-migration
        /// </summary>
        /// <example>before-migration</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("name")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required string Name { get; set; }

        /// <summary>
        /// Name of the sandbox the snapshot was taken from.<br/>
        /// Example: baseten-api-review-0916
        /// </summary>
        /// <example>baseten-api-review-0916</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("sandbox_name")]
        public string? SandboxName { get; set; }

        /// <summary>
        /// Whether the sandbox the snapshot was taken from has since been deleted. The snapshot can still be forked.<br/>
        /// Example: false
        /// </summary>
        /// <example>false</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("sandbox_deleted")]
        public bool? SandboxDeleted { get; set; }

        /// <summary>
        /// State of the snapshot. Only a READY snapshot can be forked.<br/>
        /// Example: READY
        /// </summary>
        /// <example>READY</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("status")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::Baseten.JsonConverters.SandboxSnapshotStatusV1JsonConverter))]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::Baseten.SandboxSnapshotStatusV1 Status { get; set; }

        /// <summary>
        /// Region the snapshot is stored in. Sandboxes forked from it run there.<br/>
        /// Example: us-pdx-1
        /// </summary>
        /// <example>us-pdx-1</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("region")]
        public string? Region { get; set; }

        /// <summary>
        /// Image the snapshot's sandbox ran.<br/>
        /// Example: baseten/base-image:latest
        /// </summary>
        /// <example>baseten/base-image:latest</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("image")]
        public string? Image { get; set; }

        /// <summary>
        /// Memory of the snapshot's sandbox, in MiB.<br/>
        /// Example: 4096
        /// </summary>
        /// <example>4096</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("memory")]
        public int? Memory { get; set; }

        /// <summary>
        /// When the snapshot was taken.<br/>
        /// Example: 2026-09-16T22:02:11Z
        /// </summary>
        /// <example>2026-09-16T22:02:11Z</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("created_at")]
        public global::System.DateTime? CreatedAt { get; set; }

        /// <summary>
        /// Who took the snapshot.<br/>
        /// Example: sandbox-automation
        /// </summary>
        /// <example>sandbox-automation</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("created_by")]
        public string? CreatedBy { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="SandboxSnapshotV1" /> class.
        /// </summary>
        /// <param name="id">
        /// Identifier of the snapshot, unique in the team. The snapshot routes address it by this id.<br/>
        /// Example: 6f1c2b9e-4d0a-4c47-9a53-2f7e1d8b3c10
        /// </param>
        /// <param name="name">
        /// Name of the snapshot, unique among the snapshots of its sandbox.<br/>
        /// Example: before-migration
        /// </param>
        /// <param name="status">
        /// State of the snapshot. Only a READY snapshot can be forked.<br/>
        /// Example: READY
        /// </param>
        /// <param name="sandboxName">
        /// Name of the sandbox the snapshot was taken from.<br/>
        /// Example: baseten-api-review-0916
        /// </param>
        /// <param name="sandboxDeleted">
        /// Whether the sandbox the snapshot was taken from has since been deleted. The snapshot can still be forked.<br/>
        /// Example: false
        /// </param>
        /// <param name="region">
        /// Region the snapshot is stored in. Sandboxes forked from it run there.<br/>
        /// Example: us-pdx-1
        /// </param>
        /// <param name="image">
        /// Image the snapshot's sandbox ran.<br/>
        /// Example: baseten/base-image:latest
        /// </param>
        /// <param name="memory">
        /// Memory of the snapshot's sandbox, in MiB.<br/>
        /// Example: 4096
        /// </param>
        /// <param name="createdAt">
        /// When the snapshot was taken.<br/>
        /// Example: 2026-09-16T22:02:11Z
        /// </param>
        /// <param name="createdBy">
        /// Who took the snapshot.<br/>
        /// Example: sandbox-automation
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public SandboxSnapshotV1(
            string id,
            string name,
            global::Baseten.SandboxSnapshotStatusV1 status,
            string? sandboxName,
            bool? sandboxDeleted,
            string? region,
            string? image,
            int? memory,
            global::System.DateTime? createdAt,
            string? createdBy)
        {
            this.Id = id ?? throw new global::System.ArgumentNullException(nameof(id));
            this.Name = name ?? throw new global::System.ArgumentNullException(nameof(name));
            this.SandboxName = sandboxName;
            this.SandboxDeleted = sandboxDeleted;
            this.Status = status;
            this.Region = region;
            this.Image = image;
            this.Memory = memory;
            this.CreatedAt = createdAt;
            this.CreatedBy = createdBy;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="SandboxSnapshotV1" /> class.
        /// </summary>
        public SandboxSnapshotV1()
        {
        }

    }
}