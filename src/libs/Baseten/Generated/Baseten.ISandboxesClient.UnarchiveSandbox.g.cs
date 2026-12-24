#nullable enable

namespace Baseten
{
    public partial interface ISandboxesClient
    {
        /// <summary>
        /// Unarchive a sandbox<br/>
        /// Recreate an archived sandbox from its archive, with the same name and configuration. The archived filesystem is restored before anything starts, then the saved processes start again. The sandbox must be ARCHIVED, and it counts toward the sandbox quota again. The call returns once the sandbox is recreated, with status UNARCHIVING; inspect the sandbox until its status is DEPLOYED, with a token that can write sandboxes. Reading it with such a token is what moves it to DEPLOYED; a read-only token only reads the stored status.
        /// </summary>
        /// <param name="teamId"></param>
        /// <param name="xTeamId"></param>
        /// <param name="sandboxName"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::Baseten.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::Baseten.SandboxV1> UnarchiveSandboxAsync(
            string sandboxName,
            string? teamId = default,
            string? xTeamId = default,
            global::Baseten.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Unarchive a sandbox<br/>
        /// Recreate an archived sandbox from its archive, with the same name and configuration. The archived filesystem is restored before anything starts, then the saved processes start again. The sandbox must be ARCHIVED, and it counts toward the sandbox quota again. The call returns once the sandbox is recreated, with status UNARCHIVING; inspect the sandbox until its status is DEPLOYED, with a token that can write sandboxes. Reading it with such a token is what moves it to DEPLOYED; a read-only token only reads the stored status.
        /// </summary>
        /// <param name="teamId"></param>
        /// <param name="xTeamId"></param>
        /// <param name="sandboxName"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::Baseten.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::Baseten.AutoSDKHttpResponse<global::Baseten.SandboxV1>> UnarchiveSandboxAsResponseAsync(
            string sandboxName,
            string? teamId = default,
            string? xTeamId = default,
            global::Baseten.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
    }
}