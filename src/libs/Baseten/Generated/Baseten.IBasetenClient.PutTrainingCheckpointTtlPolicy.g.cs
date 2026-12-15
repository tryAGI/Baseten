#nullable enable

namespace Baseten
{
    public partial interface IBasetenClient
    {
        /// <summary>
        /// Sets the organization's checkpoint TTL policy<br/>
        /// Sets the TTL that new training job and Loops checkpoints get when they're saved without one, and the longest TTL they can be given. Existing checkpoints keep their expiry. Only organization admins can call it.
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
        /// Sets the TTL that new training job and Loops checkpoints get when they're saved without one, and the longest TTL they can be given. Existing checkpoints keep their expiry. Only organization admins can call it.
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
        /// Sets the TTL that new training job and Loops checkpoints get when they're saved without one, and the longest TTL they can be given. Existing checkpoints keep their expiry. Only organization admins can call it.
        /// </summary>
        /// <param name="defaultTtlSeconds">
        /// Seconds from when a training job or Loops checkpoint is saved without a TTL until it expires and is deleted, from 3600 (1 hour) to 315360000 (10 years). Null means such checkpoints get `max_ttl_seconds`, or never expire when that's null too.
        /// </param>
        /// <param name="maxTtlSeconds">
        /// Longest TTL in seconds a training job or Loops checkpoint can be given, from 3600 (1 hour) to 315360000 (10 years), and no shorter than `default_ttl_seconds`. While set, a longer TTL or no TTL is refused. Null means no limit.
        /// </param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::System.InvalidOperationException"></exception>
        global::System.Threading.Tasks.Task<global::Baseten.TrainingCheckpointTtlPolicyV1> PutTrainingCheckpointTtlPolicyAsync(
            int? defaultTtlSeconds = default,
            int? maxTtlSeconds = default,
            global::Baseten.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
    }
}