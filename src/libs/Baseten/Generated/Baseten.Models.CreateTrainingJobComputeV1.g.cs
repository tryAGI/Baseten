
#nullable enable

namespace Baseten
{
    /// <summary>
    /// Configuration to specify the compute for a training job.
    /// </summary>
    public sealed partial class CreateTrainingJobComputeV1
    {
        /// <summary>
        /// Number of nodes for the training job.<br/>
        /// Default Value: 1
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("node_count")]
        public int? NodeCount { get; set; }

        /// <summary>
        /// Number of cpus for the training job.<br/>
        /// Default Value: 1
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("cpu_count")]
        public int? CpuCount { get; set; }

        /// <summary>
        /// Memory for the training job.<br/>
        /// Default Value: 2Gi
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("memory")]
        public string? Memory { get; set; }

        /// <summary>
        /// GPU specification for the training job<br/>
        /// Default Value: openapi-json-null-sentinel-value-2BF93600-0FE4-4250-987A-E5DDB203E464
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("accelerator")]
        public global::Baseten.CreateTrainingJobAcceleratorV1? Accelerator { get; set; }

        /// <summary>
        /// Capacity guarantee for the job. Defaults to 'standard'. 'standard' runs on capacity that is not preempted. 'spot' runs on interruptible capacity that may be preempted; you are responsible for checkpointing your own progress.<br/>
        /// Default Value: standard
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("availability_model")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::Baseten.JsonConverters.AvailabilityModelV1JsonConverter))]
        public global::Baseten.AvailabilityModelV1? AvailabilityModel { get; set; }

        /// <summary>
        /// Network fabric requirements for the training job. RDMA is available only to organizations with it enabled, on supported Alibaba clusters.<br/>
        /// Default Value: openapi-json-null-sentinel-value-2BF93600-0FE4-4250-987A-E5DDB203E464
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("fabric")]
        public global::Baseten.CreateTrainingJobFabricV1? Fabric { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="CreateTrainingJobComputeV1" /> class.
        /// </summary>
        /// <param name="nodeCount">
        /// Number of nodes for the training job.<br/>
        /// Default Value: 1
        /// </param>
        /// <param name="cpuCount">
        /// Number of cpus for the training job.<br/>
        /// Default Value: 1
        /// </param>
        /// <param name="memory">
        /// Memory for the training job.<br/>
        /// Default Value: 2Gi
        /// </param>
        /// <param name="accelerator">
        /// GPU specification for the training job<br/>
        /// Default Value: openapi-json-null-sentinel-value-2BF93600-0FE4-4250-987A-E5DDB203E464
        /// </param>
        /// <param name="availabilityModel">
        /// Capacity guarantee for the job. Defaults to 'standard'. 'standard' runs on capacity that is not preempted. 'spot' runs on interruptible capacity that may be preempted; you are responsible for checkpointing your own progress.<br/>
        /// Default Value: standard
        /// </param>
        /// <param name="fabric">
        /// Network fabric requirements for the training job. RDMA is available only to organizations with it enabled, on supported Alibaba clusters.<br/>
        /// Default Value: openapi-json-null-sentinel-value-2BF93600-0FE4-4250-987A-E5DDB203E464
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public CreateTrainingJobComputeV1(
            int? nodeCount,
            int? cpuCount,
            string? memory,
            global::Baseten.CreateTrainingJobAcceleratorV1? accelerator,
            global::Baseten.AvailabilityModelV1? availabilityModel,
            global::Baseten.CreateTrainingJobFabricV1? fabric)
        {
            this.NodeCount = nodeCount;
            this.CpuCount = cpuCount;
            this.Memory = memory;
            this.Accelerator = accelerator;
            this.AvailabilityModel = availabilityModel;
            this.Fabric = fabric;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="CreateTrainingJobComputeV1" /> class.
        /// </summary>
        public CreateTrainingJobComputeV1()
        {
        }

    }
}