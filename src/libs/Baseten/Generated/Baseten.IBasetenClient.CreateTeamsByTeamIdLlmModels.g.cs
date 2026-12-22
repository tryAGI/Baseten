#nullable enable

namespace Baseten
{
    public partial interface IBasetenClient
    {
        /// <summary>
        /// Creates a new BIS-LLM deployment
        /// </summary>
        /// <param name="teamId"></param>
        /// <param name="request"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::Baseten.ApiException"></exception>
        /// <remarks>
        /// curl --request POST \<br/>
        /// --url https://api.baseten.co/v1/teams/{team_id}/llm_models \<br/>
        /// --header "Authorization: Bearer $BASETEN_API_KEY" \<br/>
        /// --data '{<br/>
        ///   "resources": null,<br/>
        ///   "deployment_name": null,<br/>
        ///   "region": null,<br/>
        ///   "llm_version": null,<br/>
        ///   "model_metadata": null,<br/>
        ///   "autoscaling_settings": {<br/>
        ///     "autoscaling_window": 600,<br/>
        ///     "concurrency_target": null,<br/>
        ///     "max_replica": 5,<br/>
        ///     "max_scale_down_rate": null,<br/>
        ///     "min_replica": 1,<br/>
        ///     "scale_down_delay": 300,<br/>
        ///     "target_in_flight_tokens": null,<br/>
        ///     "target_utilization_percentage": null<br/>
        ///   },<br/>
        ///   "additional_autoscaling_config": {<br/>
        ///     "metrics": [<br/>
        ///       {<br/>
        ///         "name": "in_flight_tokens",<br/>
        ///         "target": 40000<br/>
        ///       }<br/>
        ///     ]<br/>
        ///   },<br/>
        ///   "metadata": {<br/>
        ///     "environment": "production",<br/>
        ///     "git_sha": "abc123"<br/>
        ///   },<br/>
        ///   "weights": [<br/>
        ///     {<br/>
        ///       "mount_location": "/models/base",<br/>
        ///       "source": "hf://meta-llama/Llama-3-8B"<br/>
        ///     }<br/>
        ///   ],<br/>
        ///   "bdn": null,<br/>
        ///   "egress_restrictions": null,<br/>
        ///   "runtime": null,<br/>
        ///   "metrics_endpoint": null,<br/>
        ///   "secrets": {<br/>
        ///     "DOCKER_REGISTRY_https://index.docker.io/v1/": null<br/>
        ///   },<br/>
        ///   "runtime_secrets": null,<br/>
        ///   "name": null<br/>
        /// }'
        /// </remarks>
        global::System.Threading.Tasks.Task<global::Baseten.LLMModelHandleV1> CreateTeamsByTeamIdLlmModelsAsync(
            string teamId,

            global::Baseten.CreateLLMModelRequestV1 request,
            global::Baseten.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Creates a new BIS-LLM deployment
        /// </summary>
        /// <param name="teamId"></param>
        /// <param name="request"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::Baseten.ApiException"></exception>
        /// <remarks>
        /// curl --request POST \<br/>
        /// --url https://api.baseten.co/v1/teams/{team_id}/llm_models \<br/>
        /// --header "Authorization: Bearer $BASETEN_API_KEY" \<br/>
        /// --data '{<br/>
        ///   "resources": null,<br/>
        ///   "deployment_name": null,<br/>
        ///   "region": null,<br/>
        ///   "llm_version": null,<br/>
        ///   "model_metadata": null,<br/>
        ///   "autoscaling_settings": {<br/>
        ///     "autoscaling_window": 600,<br/>
        ///     "concurrency_target": null,<br/>
        ///     "max_replica": 5,<br/>
        ///     "max_scale_down_rate": null,<br/>
        ///     "min_replica": 1,<br/>
        ///     "scale_down_delay": 300,<br/>
        ///     "target_in_flight_tokens": null,<br/>
        ///     "target_utilization_percentage": null<br/>
        ///   },<br/>
        ///   "additional_autoscaling_config": {<br/>
        ///     "metrics": [<br/>
        ///       {<br/>
        ///         "name": "in_flight_tokens",<br/>
        ///         "target": 40000<br/>
        ///       }<br/>
        ///     ]<br/>
        ///   },<br/>
        ///   "metadata": {<br/>
        ///     "environment": "production",<br/>
        ///     "git_sha": "abc123"<br/>
        ///   },<br/>
        ///   "weights": [<br/>
        ///     {<br/>
        ///       "mount_location": "/models/base",<br/>
        ///       "source": "hf://meta-llama/Llama-3-8B"<br/>
        ///     }<br/>
        ///   ],<br/>
        ///   "bdn": null,<br/>
        ///   "egress_restrictions": null,<br/>
        ///   "runtime": null,<br/>
        ///   "metrics_endpoint": null,<br/>
        ///   "secrets": {<br/>
        ///     "DOCKER_REGISTRY_https://index.docker.io/v1/": null<br/>
        ///   },<br/>
        ///   "runtime_secrets": null,<br/>
        ///   "name": null<br/>
        /// }'
        /// </remarks>
        global::System.Threading.Tasks.Task<global::Baseten.AutoSDKHttpResponse<global::Baseten.LLMModelHandleV1>> CreateTeamsByTeamIdLlmModelsAsResponseAsync(
            string teamId,

            global::Baseten.CreateLLMModelRequestV1 request,
            global::Baseten.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Creates a new BIS-LLM deployment
        /// </summary>
        /// <param name="teamId"></param>
        /// <param name="resources">
        /// Resources allocated to the model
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
        /// <param name="name">
        /// Name of the model
        /// </param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::System.InvalidOperationException"></exception>
        global::System.Threading.Tasks.Task<global::Baseten.LLMModelHandleV1> CreateTeamsByTeamIdLlmModelsAsync(
            string teamId,
            object resources,
            string name,
            string? deploymentName = default,
            string? region = default,
            string? llmVersion = default,
            object? llmConfig = default,
            object? environmentVariables = default,
            object? modelMetadata = default,
            global::Baseten.UpdateAutoscalingSettingsV1? autoscalingSettings = default,
            object? additionalAutoscalingConfig = default,
            object? metadata = default,
            global::System.Collections.Generic.IList<object>? weights = default,
            object? bdn = default,
            global::Baseten.EgressRestrictionsV1? egressRestrictions = default,
            global::Baseten.LLMRuntimeV1? runtime = default,
            global::Baseten.LLMMetricsEndpointRequestV1? metricsEndpoint = default,
            global::Baseten.AnyOf<object, global::System.Collections.Generic.IList<string>>? secrets = default,
            global::System.Collections.Generic.IList<string>? runtimeSecrets = default,
            global::Baseten.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
    }
}