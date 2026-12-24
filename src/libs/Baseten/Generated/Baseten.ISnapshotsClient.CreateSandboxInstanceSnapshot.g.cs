#nullable enable

namespace Baseten
{
    public partial interface ISnapshotsClient
    {
        /// <summary>
        /// Snapshot a sandbox<br/>
        /// Capture the current state of a running sandbox, its memory and filesystem, as a snapshot. The sandbox keeps running unchanged. The snapshot belongs to the team, not to the sandbox, so it stays usable after the sandbox is deleted; fork it into new sandboxes with the snapshot fork endpoint. Without a name, the snapshot is named after its id. A name is unique among the snapshots of one sandbox. A team holds at most 20 snapshots, and a sandbox at most 5. A sandbox that mounts a persistent volume cannot be snapshotted, since the volume stays attached to it; the request returns 409 with details.error_code RESOURCE_IN_USE.
        /// </summary>
        /// <param name="teamId"></param>
        /// <param name="xTeamId"></param>
        /// <param name="sandboxName"></param>
        /// <param name="request"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::Baseten.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::Baseten.SandboxSnapshotV1> CreateSandboxInstanceSnapshotAsync(
            string sandboxName,

            global::Baseten.CreateSandboxSnapshotRequestV1 request,
            string? teamId = default,
            string? xTeamId = default,
            global::Baseten.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Snapshot a sandbox<br/>
        /// Capture the current state of a running sandbox, its memory and filesystem, as a snapshot. The sandbox keeps running unchanged. The snapshot belongs to the team, not to the sandbox, so it stays usable after the sandbox is deleted; fork it into new sandboxes with the snapshot fork endpoint. Without a name, the snapshot is named after its id. A name is unique among the snapshots of one sandbox. A team holds at most 20 snapshots, and a sandbox at most 5. A sandbox that mounts a persistent volume cannot be snapshotted, since the volume stays attached to it; the request returns 409 with details.error_code RESOURCE_IN_USE.
        /// </summary>
        /// <param name="teamId"></param>
        /// <param name="xTeamId"></param>
        /// <param name="sandboxName"></param>
        /// <param name="request"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::Baseten.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::Baseten.AutoSDKHttpResponse<global::Baseten.SandboxSnapshotV1>> CreateSandboxInstanceSnapshotAsResponseAsync(
            string sandboxName,

            global::Baseten.CreateSandboxSnapshotRequestV1 request,
            string? teamId = default,
            string? xTeamId = default,
            global::Baseten.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Snapshot a sandbox<br/>
        /// Capture the current state of a running sandbox, its memory and filesystem, as a snapshot. The sandbox keeps running unchanged. The snapshot belongs to the team, not to the sandbox, so it stays usable after the sandbox is deleted; fork it into new sandboxes with the snapshot fork endpoint. Without a name, the snapshot is named after its id. A name is unique among the snapshots of one sandbox. A team holds at most 20 snapshots, and a sandbox at most 5. A sandbox that mounts a persistent volume cannot be snapshotted, since the volume stays attached to it; the request returns 409 with details.error_code RESOURCE_IN_USE.
        /// </summary>
        /// <param name="teamId"></param>
        /// <param name="xTeamId"></param>
        /// <param name="sandboxName"></param>
        /// <param name="name">
        /// Name of the snapshot, unique among the snapshots of the sandbox. Lowercase letters, digits and hyphens, starting and ending with a letter or digit, at most 63 characters. Defaults to the snapshot's id.<br/>
        /// Example: before-migration
        /// </param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::System.InvalidOperationException"></exception>
        global::System.Threading.Tasks.Task<global::Baseten.SandboxSnapshotV1> CreateSandboxInstanceSnapshotAsync(
            string sandboxName,
            string? teamId = default,
            string? xTeamId = default,
            string? name = default,
            global::Baseten.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
    }
}