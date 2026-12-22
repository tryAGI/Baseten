
#nullable enable

namespace Baseten
{
    /// <summary>
    /// Telemetry export configurations available to the organization.
    /// </summary>
    public sealed partial class TelemetryExportConfigsV1
    {
        /// <summary>
        /// Telemetry export configurations
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("configs")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::System.Collections.Generic.IList<global::Baseten.TelemetryExportConfigV1> Configs { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="TelemetryExportConfigsV1" /> class.
        /// </summary>
        /// <param name="configs">
        /// Telemetry export configurations
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public TelemetryExportConfigsV1(
            global::System.Collections.Generic.IList<global::Baseten.TelemetryExportConfigV1> configs)
        {
            this.Configs = configs ?? throw new global::System.ArgumentNullException(nameof(configs));
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="TelemetryExportConfigsV1" /> class.
        /// </summary>
        public TelemetryExportConfigsV1()
        {
        }

    }
}