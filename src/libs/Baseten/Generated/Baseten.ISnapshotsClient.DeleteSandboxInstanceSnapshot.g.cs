#nullable enable

namespace Baseten
{
    public partial interface ISnapshotsClient
    {
        /// <summary>
        /// Delete a sandbox's snapshot<br/>
        /// Delete the snapshot for the whole team, as DELETE /sandboxes/snapshots/{snapshot_id} does. snapshot_id is the snapshot's id, or its name among the sandbox's snapshots. Sandboxes already forked from it keep running.
        /// </summary>
        /// <param name="teamId"></param>
        /// <param name="xTeamId"></param>
        /// <param name="sandboxName"></param>
        /// <param name="snapshotId"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::Baseten.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::Baseten.SandboxSnapshotV1> DeleteSandboxInstanceSnapshotAsync(
            string sandboxName,
            string snapshotId,
            string? teamId = default,
            string? xTeamId = default,
            global::Baseten.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Delete a sandbox's snapshot<br/>
        /// Delete the snapshot for the whole team, as DELETE /sandboxes/snapshots/{snapshot_id} does. snapshot_id is the snapshot's id, or its name among the sandbox's snapshots. Sandboxes already forked from it keep running.
        /// </summary>
        /// <param name="teamId"></param>
        /// <param name="xTeamId"></param>
        /// <param name="sandboxName"></param>
        /// <param name="snapshotId"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::Baseten.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::Baseten.AutoSDKHttpResponse<global::Baseten.SandboxSnapshotV1>> DeleteSandboxInstanceSnapshotAsResponseAsync(
            string sandboxName,
            string snapshotId,
            string? teamId = default,
            string? xTeamId = default,
            global::Baseten.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
    }
}