
#nullable enable

namespace Baseten
{
    /// <summary>
    /// Metrics scraping settings of a BIS-LLM deployment, whose metrics endpoint Baseten manages.
    /// </summary>
    public sealed partial class LLMMetricsEndpointRequestV1
    {
        /// <summary>
        /// If true, stops exporting metrics scraped from this deployment's pods. Platform metrics, its metrics in Baseten, and its autoscaling are unaffected.<br/>
        /// Default Value: false
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("disable_scraping")]
        public bool? DisableScraping { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="LLMMetricsEndpointRequestV1" /> class.
        /// </summary>
        /// <param name="disableScraping">
        /// If true, stops exporting metrics scraped from this deployment's pods. Platform metrics, its metrics in Baseten, and its autoscaling are unaffected.<br/>
        /// Default Value: false
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public LLMMetricsEndpointRequestV1(
            bool? disableScraping)
        {
            this.DisableScraping = disableScraping;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="LLMMetricsEndpointRequestV1" /> class.
        /// </summary>
        public LLMMetricsEndpointRequestV1()
        {
        }

    }
}