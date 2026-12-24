
#nullable enable

namespace Baseten
{
    /// <summary>
    /// A Baseten secret. Note that we do not support retrieving secret values.
    /// </summary>
    public sealed partial class SecretV1
    {
        /// <summary>
        /// Stable identifier for the secret. Unchanged across rotation.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("id")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required string Id { get; set; }

        /// <summary>
        /// Time the secret was created in ISO 8601 format
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("created_at")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::System.DateTime CreatedAt { get; set; }

        /// <summary>
        /// Name of the secret
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("name")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required string Name { get; set; }

        /// <summary>
        /// Name of the team the secret belongs to
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("team_name")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required string TeamName { get; set; }

        /// <summary>
        /// Whether a workload that imports this secret is building or running with it now, including workloads you can't read. Absent until secret usage is available for your organization.<br/>
        /// Default Value: openapi-json-null-sentinel-value-2BF93600-0FE4-4250-987A-E5DDB203E464
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("active")]
        public bool? Active { get; set; }

        /// <summary>
        /// Last time a workload that imports this secret built or ran with it, in ISO 8601 format, including workloads you can't read. The current time while one is building or running. Null when no workload that still imports it has built or run with it. Absent until secret usage is available for your organization.<br/>
        /// Default Value: openapi-json-null-sentinel-value-2BF93600-0FE4-4250-987A-E5DDB203E464
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("last_active_at")]
        public global::System.DateTime? LastActiveAt { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="SecretV1" /> class.
        /// </summary>
        /// <param name="id">
        /// Stable identifier for the secret. Unchanged across rotation.
        /// </param>
        /// <param name="createdAt">
        /// Time the secret was created in ISO 8601 format
        /// </param>
        /// <param name="name">
        /// Name of the secret
        /// </param>
        /// <param name="teamName">
        /// Name of the team the secret belongs to
        /// </param>
        /// <param name="active">
        /// Whether a workload that imports this secret is building or running with it now, including workloads you can't read. Absent until secret usage is available for your organization.<br/>
        /// Default Value: openapi-json-null-sentinel-value-2BF93600-0FE4-4250-987A-E5DDB203E464
        /// </param>
        /// <param name="lastActiveAt">
        /// Last time a workload that imports this secret built or ran with it, in ISO 8601 format, including workloads you can't read. The current time while one is building or running. Null when no workload that still imports it has built or run with it. Absent until secret usage is available for your organization.<br/>
        /// Default Value: openapi-json-null-sentinel-value-2BF93600-0FE4-4250-987A-E5DDB203E464
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public SecretV1(
            string id,
            global::System.DateTime createdAt,
            string name,
            string teamName,
            bool? active,
            global::System.DateTime? lastActiveAt)
        {
            this.Id = id ?? throw new global::System.ArgumentNullException(nameof(id));
            this.CreatedAt = createdAt;
            this.Name = name ?? throw new global::System.ArgumentNullException(nameof(name));
            this.TeamName = teamName ?? throw new global::System.ArgumentNullException(nameof(teamName));
            this.Active = active;
            this.LastActiveAt = lastActiveAt;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="SecretV1" /> class.
        /// </summary>
        public SecretV1()
        {
        }

    }
}