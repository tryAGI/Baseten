#nullable enable

namespace Baseten
{
    public partial interface ISnapshotsClient
    {
        /// <summary>
        /// Restore a sandbox from a snapshot<br/>
        /// Put the sandbox back in the state the snapshot holds, in place. The sandbox keeps its name, URL and previews; its running instance is replaced by one resumed from the snapshot, and everything it held since the snapshot was taken is lost. snapshot_id is the snapshot's id, or its name among the sandbox's snapshots; a snapshot of another sandbox of the team, taken in the same region, can be restored by id. The sandbox must be running; a stopped or archived sandbox returns 409. The restore completes asynchronously. The call returns 202 with the snapshot once the restore is requested, so inspect the sandbox's status before using it. To create a new sandbox from a snapshot instead, use POST /sandboxes/snapshots/{snapshot_id}/fork.
        /// </summary>
        /// <param name="teamId"></param>
        /// <param name="xTeamId"></param>
        /// <param name="sandboxName"></param>
        /// <param name="snapshotId"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::Baseten.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::Baseten.SandboxSnapshotV1> RestoreSandboxInstanceSnapshotAsync(
            string sandboxName,
            string snapshotId,
            string? teamId = default,
            string? xTeamId = default,
            global::Baseten.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Restore a sandbox from a snapshot<br/>
        /// Put the sandbox back in the state the snapshot holds, in place. The sandbox keeps its name, URL and previews; its running instance is replaced by one resumed from the snapshot, and everything it held since the snapshot was taken is lost. snapshot_id is the snapshot's id, or its name among the sandbox's snapshots; a snapshot of another sandbox of the team, taken in the same region, can be restored by id. The sandbox must be running; a stopped or archived sandbox returns 409. The restore completes asynchronously. The call returns 202 with the snapshot once the restore is requested, so inspect the sandbox's status before using it. To create a new sandbox from a snapshot instead, use POST /sandboxes/snapshots/{snapshot_id}/fork.
        /// </summary>
        /// <param name="teamId"></param>
        /// <param name="xTeamId"></param>
        /// <param name="sandboxName"></param>
        /// <param name="snapshotId"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::Baseten.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::Baseten.AutoSDKHttpResponse<global::Baseten.SandboxSnapshotV1>> RestoreSandboxInstanceSnapshotAsResponseAsync(
            string sandboxName,
            string snapshotId,
            string? teamId = default,
            string? xTeamId = default,
            global::Baseten.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
    }
}