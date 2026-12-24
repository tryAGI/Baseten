#nullable enable

namespace Baseten
{
    public partial interface ISnapshotsClient
    {
        /// <summary>
        /// List a sandbox's snapshots<br/>
        /// Return the snapshots taken from the sandbox, in one page. A sandbox holds at most 5 snapshots, so has_more is always false. A sandbox with no snapshots returns an empty list. A sandbox name with no sandbox in the team returns 404. Snapshots of a deleted sandbox leave this list; GET /sandboxes/snapshots lists the whole team's, including them.
        /// </summary>
        /// <param name="teamId"></param>
        /// <param name="xTeamId"></param>
        /// <param name="sandboxName"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::Baseten.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::Baseten.ListSandboxSnapshotsResponseV1> ListSandboxInstanceSnapshotsAsync(
            string sandboxName,
            string? teamId = default,
            string? xTeamId = default,
            global::Baseten.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// List a sandbox's snapshots<br/>
        /// Return the snapshots taken from the sandbox, in one page. A sandbox holds at most 5 snapshots, so has_more is always false. A sandbox with no snapshots returns an empty list. A sandbox name with no sandbox in the team returns 404. Snapshots of a deleted sandbox leave this list; GET /sandboxes/snapshots lists the whole team's, including them.
        /// </summary>
        /// <param name="teamId"></param>
        /// <param name="xTeamId"></param>
        /// <param name="sandboxName"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::Baseten.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::Baseten.AutoSDKHttpResponse<global::Baseten.ListSandboxSnapshotsResponseV1>> ListSandboxInstanceSnapshotsAsResponseAsync(
            string sandboxName,
            string? teamId = default,
            string? xTeamId = default,
            global::Baseten.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
    }
}