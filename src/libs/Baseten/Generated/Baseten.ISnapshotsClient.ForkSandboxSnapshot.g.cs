#nullable enable

namespace Baseten
{
    public partial interface ISnapshotsClient
    {
        /// <summary>
        /// Fork a snapshot into a new sandbox<br/>
        /// Create a new sandbox from the snapshot, with the memory and filesystem it captured. The snapshot's sandbox is left untouched; to put a sandbox back in a snapshot's state instead, use POST /sandboxes/instances/{sandbox_name}/snapshots/{snapshot_id}/restore. Each fork creates a sandbox, so several can be forked from one snapshot at the same time. The new sandbox runs the image, memory, cpu, region and ports of the snapshot's sandbox, and keeps its environment variables and lifecycle while that sandbox exists. Environment variables in envs are added on top, replacing any with the same name. Labels are not copied; set them in labels. Inspect status before using the new sandbox. A snapshot whose sandbox mounted a persistent volume that is still attached elsewhere cannot be forked; the request returns 409 with details.error_code RESOURCE_IN_USE.
        /// </summary>
        /// <param name="teamId"></param>
        /// <param name="xTeamId"></param>
        /// <param name="snapshotId"></param>
        /// <param name="request"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::Baseten.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::Baseten.SandboxV1> ForkSandboxSnapshotAsync(
            string snapshotId,

            global::Baseten.ForkSandboxSnapshotRequestV1 request,
            string? teamId = default,
            string? xTeamId = default,
            global::Baseten.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Fork a snapshot into a new sandbox<br/>
        /// Create a new sandbox from the snapshot, with the memory and filesystem it captured. The snapshot's sandbox is left untouched; to put a sandbox back in a snapshot's state instead, use POST /sandboxes/instances/{sandbox_name}/snapshots/{snapshot_id}/restore. Each fork creates a sandbox, so several can be forked from one snapshot at the same time. The new sandbox runs the image, memory, cpu, region and ports of the snapshot's sandbox, and keeps its environment variables and lifecycle while that sandbox exists. Environment variables in envs are added on top, replacing any with the same name. Labels are not copied; set them in labels. Inspect status before using the new sandbox. A snapshot whose sandbox mounted a persistent volume that is still attached elsewhere cannot be forked; the request returns 409 with details.error_code RESOURCE_IN_USE.
        /// </summary>
        /// <param name="teamId"></param>
        /// <param name="xTeamId"></param>
        /// <param name="snapshotId"></param>
        /// <param name="request"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::Baseten.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::Baseten.AutoSDKHttpResponse<global::Baseten.SandboxV1>> ForkSandboxSnapshotAsResponseAsync(
            string snapshotId,

            global::Baseten.ForkSandboxSnapshotRequestV1 request,
            string? teamId = default,
            string? xTeamId = default,
            global::Baseten.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Fork a snapshot into a new sandbox<br/>
        /// Create a new sandbox from the snapshot, with the memory and filesystem it captured. The snapshot's sandbox is left untouched; to put a sandbox back in a snapshot's state instead, use POST /sandboxes/instances/{sandbox_name}/snapshots/{snapshot_id}/restore. Each fork creates a sandbox, so several can be forked from one snapshot at the same time. The new sandbox runs the image, memory, cpu, region and ports of the snapshot's sandbox, and keeps its environment variables and lifecycle while that sandbox exists. Environment variables in envs are added on top, replacing any with the same name. Labels are not copied; set them in labels. Inspect status before using the new sandbox. A snapshot whose sandbox mounted a persistent volume that is still attached elsewhere cannot be forked; the request returns 409 with details.error_code RESOURCE_IN_USE.
        /// </summary>
        /// <param name="teamId"></param>
        /// <param name="xTeamId"></param>
        /// <param name="snapshotId"></param>
        /// <param name="name">
        /// Unique name of the new sandbox. Names belonging to failed or terminated sandboxes can be reused; an active sandbox reserves its name.<br/>
        /// Example: api-review-forked
        /// </param>
        /// <param name="envs">
        /// Environment variables added on top of the snapshot sandbox's. A variable it already has takes this value; every other one is kept.
        /// </param>
        /// <param name="labels">
        /// Labels of the new sandbox. The snapshot sandbox's labels are not copied.
        /// </param>
        /// <param name="lifecycle">
        /// Lifecycle of the new sandbox. When omitted, the new sandbox keeps the lifecycle of the snapshot's sandbox while that sandbox exists, and the default lifecycle otherwise.
        /// </param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::System.InvalidOperationException"></exception>
        global::System.Threading.Tasks.Task<global::Baseten.SandboxV1> ForkSandboxSnapshotAsync(
            string snapshotId,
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