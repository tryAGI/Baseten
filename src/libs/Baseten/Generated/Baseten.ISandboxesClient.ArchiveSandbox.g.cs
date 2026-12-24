#nullable enable

namespace Baseten
{
    public partial interface ISandboxesClient
    {
        /// <summary>
        /// Archive a sandbox<br/>
        /// Save the sandbox's filesystem to storage and shut the sandbox down, keeping its name and configuration so it can be unarchived later. An archive holds the filesystem only, not memory or running processes. The sandbox must be DEPLOYED. The call returns once the archive has started, with status ARCHIVING; inspect the sandbox until its status is ARCHIVED. An archived sandbox does not count toward the sandbox quota. Archiving again replaces the previous archive.
        /// </summary>
        /// <param name="teamId"></param>
        /// <param name="xTeamId"></param>
        /// <param name="sandboxName"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::Baseten.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::Baseten.SandboxV1> ArchiveSandboxAsync(
            string sandboxName,
            string? teamId = default,
            string? xTeamId = default,
            global::Baseten.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Archive a sandbox<br/>
        /// Save the sandbox's filesystem to storage and shut the sandbox down, keeping its name and configuration so it can be unarchived later. An archive holds the filesystem only, not memory or running processes. The sandbox must be DEPLOYED. The call returns once the archive has started, with status ARCHIVING; inspect the sandbox until its status is ARCHIVED. An archived sandbox does not count toward the sandbox quota. Archiving again replaces the previous archive.
        /// </summary>
        /// <param name="teamId"></param>
        /// <param name="xTeamId"></param>
        /// <param name="sandboxName"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::Baseten.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::Baseten.AutoSDKHttpResponse<global::Baseten.SandboxV1>> ArchiveSandboxAsResponseAsync(
            string sandboxName,
            string? teamId = default,
            string? xTeamId = default,
            global::Baseten.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
    }
}