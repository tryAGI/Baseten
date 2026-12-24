#nullable enable

namespace Baseten
{
    public partial interface ISandboxesClient
    {
        /// <summary>
        /// Fork a sandbox<br/>
        /// Create a new sandbox that copies the current state of a running sandbox. The fork runs the source's image, memory, cpu, region and ports, and the source keeps running unchanged. Inspect status before using the fork. Environment variables in envs are added on top of the source's, replacing any with the same name. Labels are not copied from the source; set them in labels. Without lifecycle the fork keeps the source's lifecycle. A source that mounts a persistent volume cannot be forked, since the volume stays attached to the source; the request returns 409 with details.error_code RESOURCE_IN_USE.
        /// </summary>
        /// <param name="teamId"></param>
        /// <param name="xTeamId"></param>
        /// <param name="sandboxName"></param>
        /// <param name="request"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::Baseten.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::Baseten.SandboxV1> ForkSandboxAsync(
            string sandboxName,

            global::Baseten.ForkSandboxRequestV1 request,
            string? teamId = default,
            string? xTeamId = default,
            global::Baseten.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Fork a sandbox<br/>
        /// Create a new sandbox that copies the current state of a running sandbox. The fork runs the source's image, memory, cpu, region and ports, and the source keeps running unchanged. Inspect status before using the fork. Environment variables in envs are added on top of the source's, replacing any with the same name. Labels are not copied from the source; set them in labels. Without lifecycle the fork keeps the source's lifecycle. A source that mounts a persistent volume cannot be forked, since the volume stays attached to the source; the request returns 409 with details.error_code RESOURCE_IN_USE.
        /// </summary>
        /// <param name="teamId"></param>
        /// <param name="xTeamId"></param>
        /// <param name="sandboxName"></param>
        /// <param name="request"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::Baseten.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::Baseten.AutoSDKHttpResponse<global::Baseten.SandboxV1>> ForkSandboxAsResponseAsync(
            string sandboxName,

            global::Baseten.ForkSandboxRequestV1 request,
            string? teamId = default,
            string? xTeamId = default,
            global::Baseten.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Fork a sandbox<br/>
        /// Create a new sandbox that copies the current state of a running sandbox. The fork runs the source's image, memory, cpu, region and ports, and the source keeps running unchanged. Inspect status before using the fork. Environment variables in envs are added on top of the source's, replacing any with the same name. Labels are not copied from the source; set them in labels. Without lifecycle the fork keeps the source's lifecycle. A source that mounts a persistent volume cannot be forked, since the volume stays attached to the source; the request returns 409 with details.error_code RESOURCE_IN_USE.
        /// </summary>
        /// <param name="teamId"></param>
        /// <param name="xTeamId"></param>
        /// <param name="sandboxName"></param>
        /// <param name="name">
        /// Unique name of the new sandbox. Must differ from the source sandbox's name. Names belonging to failed or terminated sandboxes can be reused; an active sandbox reserves its name.<br/>
        /// Example: baseten-api-review-0916-fork
        /// </param>
        /// <param name="envs">
        /// Environment variables added on top of the source's. A variable the source already has takes this value in the fork; every other variable of the source is kept.<br/>
        /// Example: [{"name":"NODE_ENV","secret":false,"value":"staging"}]
        /// </param>
        /// <param name="labels">
        /// Labels of the new sandbox. The source's labels are not copied.<br/>
        /// Example: {"env":"staging","project":"api-review"}
        /// </param>
        /// <param name="lifecycle">
        /// Lifecycle of the new sandbox, replacing the source's. When omitted, the fork keeps the source's lifecycle.<br/>
        /// Example: {"expiration_policies":[{"action":"DELETE","type":"TTL_IDLE","value":"1h"}]}
        /// </param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::System.InvalidOperationException"></exception>
        global::System.Threading.Tasks.Task<global::Baseten.SandboxV1> ForkSandboxAsync(
            string sandboxName,
            string name,
            string? teamId = default,
            string? xTeamId = default,
            global::System.Collections.Generic.IList<global::Baseten.SandboxEnvV1>? envs = default,
            global::System.Collections.Generic.Dictionary<string, string>? labels = default,
            global::Baseten.SandboxLifecycleV1? lifecycle = default,
            global::Baseten.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
    }
}