#nullable enable

namespace Baseten
{
    public partial interface IBasetenClient
    {
        /// <summary>
        /// Sets the organization's checkpoint TTL policy<br/>
        /// Sets what new training job and Loops checkpoints get when they're saved without a TTL (the platform default, a custom TTL, or no expiry) and the longest TTL they can be given. Existing checkpoints keep their expiry. Only organization admins can call it.
        /// </summary>
        /// <param name="request"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::Baseten.ApiException"></exception>
        /// <remarks>
        /// curl --request PUT \<br/>
        /// --url https://api.baseten.co/v1/training/checkpoint_ttl_policy \<br/>
        /// --header "Authorization: Bearer $BASETEN_API_KEY" \<br/>
        /// --data '{<br/>
        ///   "default_ttl_mode": null,<br/>
        ///   "default_ttl_seconds": null,<br/>
        ///   "max_ttl_seconds": null<br/>
        /// }'
        /// </remarks>
        global::System.Threading.Tasks.Task<global::Baseten.TrainingCheckpointTtlPolicyV1> PutTrainingCheckpointTtlPolicyAsync(

            global::Baseten.SetTrainingCheckpointTtlPolicyRequestV1 request,
            global::Baseten.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Sets the organization's checkpoint TTL policy<br/>
        /// Sets what new training job and Loops checkpoints get when they're saved without a TTL (the platform default, a custom TTL, or no expiry) and the longest TTL they can be given. Existing checkpoints keep their expiry. Only organization admins can call it.
        /// </summary>
        /// <param name="request"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::Baseten.ApiException"></exception>
        /// <remarks>
        /// curl --request PUT \<br/>
        /// --url https://api.baseten.co/v1/training/checkpoint_ttl_policy \<br/>
        /// --header "Authorization: Bearer $BASETEN_API_KEY" \<br/>
        /// --data '{<br/>
        ///   "default_ttl_mode": null,<br/>
        ///   "default_ttl_seconds": null,<br/>
        ///   "max_ttl_seconds": null<br/>
        /// }'
        /// </remarks>
        global::System.Threading.Tasks.Task<global::Baseten.AutoSDKHttpResponse<global::Baseten.TrainingCheckpointTtlPolicyV1>> PutTrainingCheckpointTtlPolicyAsResponseAsync(

            global::Baseten.SetTrainingCheckpointTtlPolicyRequestV1 request,
            global::Baseten.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Sets the organization's checkpoint TTL policy<br/>
        /// Sets what new training job and Loops checkpoints get when they're saved without a TTL (the platform default, a custom TTL, or no expiry) and the longest TTL they can be given. Existing checkpoints keep their expiry. Only organization admins can call it.
        /// </summary>
        /// <param name="defaultTtlMode">
        /// What training job and Loops checkpoints saved without a TTL get: `PLATFORM_DEFAULT`, `CUSTOM` (`default_ttl_seconds`), or `NEVER`. Omitted means `CUSTOM` when `default_ttl_seconds` is set, otherwise `PLATFORM_DEFAULT`.<br/>
        /// Default Value: openapi-json-null-sentinel-value-2BF93600-0FE4-4250-987A-E5DDB203E464
        /// </param>
        /// <param name="defaultTtlSeconds">
        /// Seconds from when a training job or Loops checkpoint is saved without a TTL until it expires and is deleted, from 3600 (1 hour) to 315360000 (10 years). Set only when `default_ttl_mode` is `CUSTOM`.
        /// </param>
        /// <param name="maxTtlSeconds">
        /// Longest TTL in seconds a training job or Loops checkpoint can be given, from 3600 (1 hour) to 315360000 (10 years), and no shorter than `default_ttl_seconds`. While set, a longer TTL or no TTL is refused, and `default_ttl_mode` can't be `NEVER`. Null means no limit.
        /// </param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::System.InvalidOperationException"></exception>
        global::System.Threading.Tasks.Task<global::Baseten.TrainingCheckpointTtlPolicyV1> PutTrainingCheckpointTtlPolicyAsync(
            global::Baseten.TrainingCheckpointTtlDefaultModeV1? defaultTtlMode = default,
            int? defaultTtlSeconds = default,
            int? maxTtlSeconds = default,
            global::Baseten.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
    }
}