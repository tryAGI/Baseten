
#nullable enable

namespace Baseten
{
    /// <summary>
    /// Up to 3 additional HTTP headers sent with each export request. Do not include secrets. Baseten stores these values in plaintext and returns them to callers who can edit the export configuration.
    /// </summary>
    public sealed partial class CreateTelemetryExportConfigRequestV1AdditionalHeaders
    {

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

    }
}