
#nullable enable

namespace Baseten
{
    /// <summary>
    /// Drive to create. Every field is optional.
    /// </summary>
    public sealed partial class CreateDriveRequestV1
    {
        /// <summary>
        /// Drive name, unique in the team. Generated when omitted.<br/>
        /// Example: shared-data
        /// </summary>
        /// <example>shared-data</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("name")]
        public string? Name { get; set; }

        /// <summary>
        /// Region of the drive, or auto. Defaults to auto, the closest region where drives are available (us-was-1 when the caller's location is unknown).<br/>
        /// Example: us-pdx-1
        /// </summary>
        /// <example>us-pdx-1</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("region")]
        public string? Region { get; set; }

        /// <summary>
        /// Key-value pairs for organizing and filtering resources. Labels can be used to categorize resources by environment, project, team, or any custom taxonomy.<br/>
        /// Example: {"env":"development","project":"api-review","team":"engineering"}
        /// </summary>
        /// <example>{"env":"development","project":"api-review","team":"engineering"}</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("labels")]
        public global::System.Collections.Generic.Dictionary<string, string>? Labels { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="CreateDriveRequestV1" /> class.
        /// </summary>
        /// <param name="name">
        /// Drive name, unique in the team. Generated when omitted.<br/>
        /// Example: shared-data
        /// </param>
        /// <param name="region">
        /// Region of the drive, or auto. Defaults to auto, the closest region where drives are available (us-was-1 when the caller's location is unknown).<br/>
        /// Example: us-pdx-1
        /// </param>
        /// <param name="labels">
        /// Key-value pairs for organizing and filtering resources. Labels can be used to categorize resources by environment, project, team, or any custom taxonomy.<br/>
        /// Example: {"env":"development","project":"api-review","team":"engineering"}
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public CreateDriveRequestV1(
            string? name,
            string? region,
            global::System.Collections.Generic.Dictionary<string, string>? labels)
        {
            this.Name = name;
            this.Region = region;
            this.Labels = labels;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="CreateDriveRequestV1" /> class.
        /// </summary>
        public CreateDriveRequestV1()
        {
        }

    }
}