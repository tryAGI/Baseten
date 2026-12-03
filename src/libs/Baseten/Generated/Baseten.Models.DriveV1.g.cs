
#nullable enable

namespace Baseten
{
    /// <summary>
    /// Drive.
    /// </summary>
    public sealed partial class DriveV1
    {
        /// <summary>
        /// Drive name, used in drive_name path parameters.<br/>
        /// Included only in responses<br/>
        /// Example: shared-data
        /// </summary>
        /// <default>default!</default>
        /// <example>shared-data</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("name")]
        public string Name { get; set; } = default!;

        /// <summary>
        /// Region of the drive.<br/>
        /// Example: us-pdx-1
        /// </summary>
        /// <example>us-pdx-1</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("region")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required string Region { get; set; }

        /// <summary>
        /// Drive status, always uppercase.<br/>
        /// Example: DEPLOYED
        /// </summary>
        /// <example>DEPLOYED</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("status")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::Baseten.JsonConverters.DriveStatusV1JsonConverter))]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::Baseten.DriveStatusV1 Status { get; set; }

        /// <summary>
        /// Labels.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("labels")]
        public global::System.Collections.Generic.Dictionary<string, string>? Labels { get; set; }

        /// <summary>
        /// Included only in responses<br/>
        /// Example: 2026-10-12T12:00:00Z
        /// </summary>
        /// <example>2026-10-12T12:00:00Z</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("created_at")]
        public global::System.DateTime? CreatedAt { get; set; }

        /// <summary>
        /// Included only in responses<br/>
        /// Example: 2026-10-12T12:00:00Z
        /// </summary>
        /// <example>2026-10-12T12:00:00Z</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("updated_at")]
        public global::System.DateTime? UpdatedAt { get; set; }

        /// <summary>
        /// User or service account that created the drive.<br/>
        /// Included only in responses<br/>
        /// Example: sandbox-automation
        /// </summary>
        /// <example>sandbox-automation</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("created_by")]
        public string? CreatedBy { get; set; }

        /// <summary>
        /// User or service account that last updated the drive.<br/>
        /// Included only in responses<br/>
        /// Example: sandbox-automation
        /// </summary>
        /// <example>sandbox-automation</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("updated_by")]
        public string? UpdatedBy { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="DriveV1" /> class.
        /// </summary>
        /// <param name="region">
        /// Region of the drive.<br/>
        /// Example: us-pdx-1
        /// </param>
        /// <param name="status">
        /// Drive status, always uppercase.<br/>
        /// Example: DEPLOYED
        /// </param>
        /// <param name="labels">
        /// Labels.
        /// </param>
        /// <param name="createdAt">
        /// Included only in responses<br/>
        /// Example: 2026-10-12T12:00:00Z
        /// </param>
        /// <param name="updatedAt">
        /// Included only in responses<br/>
        /// Example: 2026-10-12T12:00:00Z
        /// </param>
        /// <param name="createdBy">
        /// User or service account that created the drive.<br/>
        /// Included only in responses<br/>
        /// Example: sandbox-automation
        /// </param>
        /// <param name="updatedBy">
        /// User or service account that last updated the drive.<br/>
        /// Included only in responses<br/>
        /// Example: sandbox-automation
        /// </param>
        /// <param name="name">
        /// Drive name, used in drive_name path parameters.<br/>
        /// Included only in responses<br/>
        /// Example: shared-data
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public DriveV1(
            string region,
            global::Baseten.DriveStatusV1 status,
            global::System.Collections.Generic.Dictionary<string, string>? labels,
            global::System.DateTime? createdAt,
            global::System.DateTime? updatedAt,
            string? createdBy,
            string? updatedBy,
            string name = default!)
        {
            this.Name = name;
            this.Region = region ?? throw new global::System.ArgumentNullException(nameof(region));
            this.Status = status;
            this.Labels = labels;
            this.CreatedAt = createdAt;
            this.UpdatedAt = updatedAt;
            this.CreatedBy = createdBy;
            this.UpdatedBy = updatedBy;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="DriveV1" /> class.
        /// </summary>
        public DriveV1()
        {
        }

    }
}