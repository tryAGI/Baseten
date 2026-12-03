
#nullable enable

namespace Baseten
{
    /// <summary>
    /// Drive fields to change. name and region cannot be changed.
    /// </summary>
    public sealed partial class UpdateDriveRequestV1
    {
        /// <summary>
        /// Labels replacing all current labels, not merged with them.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("labels")]
        public global::System.Collections.Generic.Dictionary<string, string>? Labels { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="UpdateDriveRequestV1" /> class.
        /// </summary>
        /// <param name="labels">
        /// Labels replacing all current labels, not merged with them.
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public UpdateDriveRequestV1(
            global::System.Collections.Generic.Dictionary<string, string>? labels)
        {
            this.Labels = labels;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="UpdateDriveRequestV1" /> class.
        /// </summary>
        public UpdateDriveRequestV1()
        {
        }

    }
}