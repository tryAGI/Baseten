
#nullable enable

namespace Baseten
{
    /// <summary>
    /// Network fabric requirements for a training job.
    /// </summary>
    public sealed partial class CreateTrainingJobFabricV1
    {
        /// <summary>
        /// Whether the job needs an RDMA network fabric. Requires a GPU.<br/>
        /// Default Value: openapi-json-null-sentinel-value-2BF93600-0FE4-4250-987A-E5DDB203E464
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("use_rdma")]
        public bool? UseRdma { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="CreateTrainingJobFabricV1" /> class.
        /// </summary>
        /// <param name="useRdma">
        /// Whether the job needs an RDMA network fabric. Requires a GPU.<br/>
        /// Default Value: openapi-json-null-sentinel-value-2BF93600-0FE4-4250-987A-E5DDB203E464
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public CreateTrainingJobFabricV1(
            bool? useRdma)
        {
            this.UseRdma = useRdma;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="CreateTrainingJobFabricV1" /> class.
        /// </summary>
        public CreateTrainingJobFabricV1()
        {
        }

    }
}