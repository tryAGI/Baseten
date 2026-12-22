
#nullable enable

namespace Baseten
{
    /// <summary>
    /// A request to create a BIS-LLM model
    /// </summary>
    public sealed partial class CreateLLMModelRequestV1
    {
        /// <summary>
        /// Resources allocated to the model
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("resources")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required object Resources { get; set; }

        /// <summary>
        /// Name of the deployment, unique within the model. Use only A-Z, a-z, 0-9, '-', '_', and '.'. The name 'development' is reserved. If omitted or empty, a name is generated automatically.<br/>
        /// Default Value: openapi-json-null-sentinel-value-2BF93600-0FE4-4250-987A-E5DDB203E464
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("deployment_name")]
        public string? DeploymentName { get; set; }

        /// <summary>
        /// Region in which to deploy the model<br/>
        /// Default Value: openapi-json-null-sentinel-value-2BF93600-0FE4-4250-987A-E5DDB203E464
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("region")]
        public string? Region { get; set; }

        /// <summary>
        /// Version of the helm chart to use.<br/>
        /// Default Value: openapi-json-null-sentinel-value-2BF93600-0FE4-4250-987A-E5DDB203E464
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("llm_version")]
        public string? LlmVersion { get; set; }

        /// <summary>
        /// Configuration specific to the LLM model
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("llm_config")]
        public object? LlmConfig { get; set; }

        /// <summary>
        /// Environment variables for the model
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("environment_variables")]
        public object? EnvironmentVariables { get; set; }

        /// <summary>
        /// Model metadata persisted into model_config<br/>
        /// Default Value: openapi-json-null-sentinel-value-2BF93600-0FE4-4250-987A-E5DDB203E464
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("model_metadata")]
        public object? ModelMetadata { get; set; }

        /// <summary>
        /// Autoscaling settings for the model<br/>
        /// Default Value: openapi-json-null-sentinel-value-2BF93600-0FE4-4250-987A-E5DDB203E464
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("autoscaling_settings")]
        public global::Baseten.UpdateAutoscalingSettingsV1? AutoscalingSettings { get; set; }

        /// <summary>
        /// Additional autoscaling configuration (e.g. target in-flight tokens)<br/>
        /// Default Value: openapi-json-null-sentinel-value-2BF93600-0FE4-4250-987A-E5DDB203E464
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("additional_autoscaling_config")]
        public object? AdditionalAutoscalingConfig { get; set; }

        /// <summary>
        /// User-defined metadata for the deployment<br/>
        /// Default Value: openapi-json-null-sentinel-value-2BF93600-0FE4-4250-987A-E5DDB203E464
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("metadata")]
        public object? Metadata { get; set; }

        /// <summary>
        /// Weight configurations for BDN model weight distribution<br/>
        /// Default Value: openapi-json-null-sentinel-value-2BF93600-0FE4-4250-987A-E5DDB203E464
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("weights")]
        public global::System.Collections.Generic.IList<object>? Weights { get; set; }

        /// <summary>
        /// BDN configuration: read-only sealed volume mounts, and Hot Load at /bdn on worker pods<br/>
        /// Default Value: openapi-json-null-sentinel-value-2BF93600-0FE4-4250-987A-E5DDB203E464
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("bdn")]
        public object? Bdn { get; set; }

        /// <summary>
        /// Restricts this deployment's egress to the specified FQDNs and IP addresses; an empty block allows none. Requires the organization to have egress restrictions enabled.<br/>
        /// Default Value: openapi-json-null-sentinel-value-2BF93600-0FE4-4250-987A-E5DDB203E464
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("egress_restrictions")]
        public global::Baseten.EgressRestrictionsV1? EgressRestrictions { get; set; }

        /// <summary>
        /// Runtime configuration for the deployment<br/>
        /// Default Value: openapi-json-null-sentinel-value-2BF93600-0FE4-4250-987A-E5DDB203E464
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("runtime")]
        public global::Baseten.LLMRuntimeV1? Runtime { get; set; }

        /// <summary>
        /// Metrics scraping settings for the deployment<br/>
        /// Default Value: openapi-json-null-sentinel-value-2BF93600-0FE4-4250-987A-E5DDB203E464
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("metrics_endpoint")]
        public global::Baseten.LLMMetricsEndpointRequestV1? MetricsEndpoint { get; set; }

        /// <summary>
        /// Names of the secrets the deployment declares, as in a Truss config. Values are ignored. A custom engine build pulls the engine image with the DOCKER_REGISTRY_&lt;host&gt; secrets named here.<br/>
        /// Default Value: openapi-json-null-sentinel-value-2BF93600-0FE4-4250-987A-E5DDB203E464
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("secrets")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::Baseten.JsonConverters.AnyOfJsonConverter<object, global::System.Collections.Generic.IList<string>>))]
        public global::Baseten.AnyOf<object, global::System.Collections.Generic.IList<string>>? Secrets { get; set; }

        /// <summary>
        /// Names of the secrets the deployment's pods may read, as in a Truss config. When set, the pods get only these and hf_access_token. A custom engine build pulls the engine image with the DOCKER_REGISTRY_&lt;host&gt; secrets named here. Can't be set with secrets.<br/>
        /// Default Value: openapi-json-null-sentinel-value-2BF93600-0FE4-4250-987A-E5DDB203E464
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("runtime_secrets")]
        public global::System.Collections.Generic.IList<string>? RuntimeSecrets { get; set; }

        /// <summary>
        /// Name of the model
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("name")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required string Name { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="CreateLLMModelRequestV1" /> class.
        /// </summary>
        /// <param name="resources">
        /// Resources allocated to the model
        /// </param>
        /// <param name="name">
        /// Name of the model
        /// </param>
        /// <param name="deploymentName">
        /// Name of the deployment, unique within the model. Use only A-Z, a-z, 0-9, '-', '_', and '.'. The name 'development' is reserved. If omitted or empty, a name is generated automatically.<br/>
        /// Default Value: openapi-json-null-sentinel-value-2BF93600-0FE4-4250-987A-E5DDB203E464
        /// </param>
        /// <param name="region">
        /// Region in which to deploy the model<br/>
        /// Default Value: openapi-json-null-sentinel-value-2BF93600-0FE4-4250-987A-E5DDB203E464
        /// </param>
        /// <param name="llmVersion">
        /// Version of the helm chart to use.<br/>
        /// Default Value: openapi-json-null-sentinel-value-2BF93600-0FE4-4250-987A-E5DDB203E464
        /// </param>
        /// <param name="llmConfig">
        /// Configuration specific to the LLM model
        /// </param>
        /// <param name="environmentVariables">
        /// Environment variables for the model
        /// </param>
        /// <param name="modelMetadata">
        /// Model metadata persisted into model_config<br/>
        /// Default Value: openapi-json-null-sentinel-value-2BF93600-0FE4-4250-987A-E5DDB203E464
        /// </param>
        /// <param name="autoscalingSettings">
        /// Autoscaling settings for the model<br/>
        /// Default Value: openapi-json-null-sentinel-value-2BF93600-0FE4-4250-987A-E5DDB203E464
        /// </param>
        /// <param name="additionalAutoscalingConfig">
        /// Additional autoscaling configuration (e.g. target in-flight tokens)<br/>
        /// Default Value: openapi-json-null-sentinel-value-2BF93600-0FE4-4250-987A-E5DDB203E464
        /// </param>
        /// <param name="metadata">
        /// User-defined metadata for the deployment<br/>
        /// Default Value: openapi-json-null-sentinel-value-2BF93600-0FE4-4250-987A-E5DDB203E464
        /// </param>
        /// <param name="weights">
        /// Weight configurations for BDN model weight distribution<br/>
        /// Default Value: openapi-json-null-sentinel-value-2BF93600-0FE4-4250-987A-E5DDB203E464
        /// </param>
        /// <param name="bdn">
        /// BDN configuration: read-only sealed volume mounts, and Hot Load at /bdn on worker pods<br/>
        /// Default Value: openapi-json-null-sentinel-value-2BF93600-0FE4-4250-987A-E5DDB203E464
        /// </param>
        /// <param name="egressRestrictions">
        /// Restricts this deployment's egress to the specified FQDNs and IP addresses; an empty block allows none. Requires the organization to have egress restrictions enabled.<br/>
        /// Default Value: openapi-json-null-sentinel-value-2BF93600-0FE4-4250-987A-E5DDB203E464
        /// </param>
        /// <param name="runtime">
        /// Runtime configuration for the deployment<br/>
        /// Default Value: openapi-json-null-sentinel-value-2BF93600-0FE4-4250-987A-E5DDB203E464
        /// </param>
        /// <param name="metricsEndpoint">
        /// Metrics scraping settings for the deployment<br/>
        /// Default Value: openapi-json-null-sentinel-value-2BF93600-0FE4-4250-987A-E5DDB203E464
        /// </param>
        /// <param name="secrets">
        /// Names of the secrets the deployment declares, as in a Truss config. Values are ignored. A custom engine build pulls the engine image with the DOCKER_REGISTRY_&lt;host&gt; secrets named here.<br/>
        /// Default Value: openapi-json-null-sentinel-value-2BF93600-0FE4-4250-987A-E5DDB203E464
        /// </param>
        /// <param name="runtimeSecrets">
        /// Names of the secrets the deployment's pods may read, as in a Truss config. When set, the pods get only these and hf_access_token. A custom engine build pulls the engine image with the DOCKER_REGISTRY_&lt;host&gt; secrets named here. Can't be set with secrets.<br/>
        /// Default Value: openapi-json-null-sentinel-value-2BF93600-0FE4-4250-987A-E5DDB203E464
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public CreateLLMModelRequestV1(
            object resources,
            string name,
            string? deploymentName,
            string? region,
            string? llmVersion,
            object? llmConfig,
            object? environmentVariables,
            object? modelMetadata,
            global::Baseten.UpdateAutoscalingSettingsV1? autoscalingSettings,
            object? additionalAutoscalingConfig,
            object? metadata,
            global::System.Collections.Generic.IList<object>? weights,
            object? bdn,
            global::Baseten.EgressRestrictionsV1? egressRestrictions,
            global::Baseten.LLMRuntimeV1? runtime,
            global::Baseten.LLMMetricsEndpointRequestV1? metricsEndpoint,
            global::Baseten.AnyOf<object, global::System.Collections.Generic.IList<string>>? secrets,
            global::System.Collections.Generic.IList<string>? runtimeSecrets)
        {
            this.Resources = resources ?? throw new global::System.ArgumentNullException(nameof(resources));
            this.DeploymentName = deploymentName;
            this.Region = region;
            this.LlmVersion = llmVersion;
            this.LlmConfig = llmConfig;
            this.EnvironmentVariables = environmentVariables;
            this.ModelMetadata = modelMetadata;
            this.AutoscalingSettings = autoscalingSettings;
            this.AdditionalAutoscalingConfig = additionalAutoscalingConfig;
            this.Metadata = metadata;
            this.Weights = weights;
            this.Bdn = bdn;
            this.EgressRestrictions = egressRestrictions;
            this.Runtime = runtime;
            this.MetricsEndpoint = metricsEndpoint;
            this.Secrets = secrets;
            this.RuntimeSecrets = runtimeSecrets;
            this.Name = name ?? throw new global::System.ArgumentNullException(nameof(name));
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="CreateLLMModelRequestV1" /> class.
        /// </summary>
        public CreateLLMModelRequestV1()
        {
        }

    }
}