#nullable enable

namespace Baseten
{
    public partial interface IDrivesClient
    {
        /// <summary>
        /// Create a drive<br/>
        /// Create a drive, shared storage that outlives sandboxes and can be used by several of them at once. The name is generated when omitted. The access token must be issued with the drives scope (403 otherwise).
        /// </summary>
        /// <param name="teamId"></param>
        /// <param name="xTeamId"></param>
        /// <param name="request"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::Baseten.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::Baseten.DriveV1> CreateDriveAsync(

            global::Baseten.CreateDriveRequestV1 request,
            string? teamId = default,
            string? xTeamId = default,
            global::Baseten.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Create a drive<br/>
        /// Create a drive, shared storage that outlives sandboxes and can be used by several of them at once. The name is generated when omitted. The access token must be issued with the drives scope (403 otherwise).
        /// </summary>
        /// <param name="teamId"></param>
        /// <param name="xTeamId"></param>
        /// <param name="request"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::Baseten.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::Baseten.AutoSDKHttpResponse<global::Baseten.DriveV1>> CreateDriveAsResponseAsync(

            global::Baseten.CreateDriveRequestV1 request,
            string? teamId = default,
            string? xTeamId = default,
            global::Baseten.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Create a drive<br/>
        /// Create a drive, shared storage that outlives sandboxes and can be used by several of them at once. The name is generated when omitted. The access token must be issued with the drives scope (403 otherwise).
        /// </summary>
        /// <param name="teamId"></param>
        /// <param name="xTeamId"></param>
        /// <param name="name">
        /// Drive name, unique in the team. Generated when omitted.<br/>
        /// Example: shared-data
        /// </param>
        /// <param name="region">
        /// Region of the drive, or auto. Defaults to auto, the closest region where drives are available (us-was-1 when the caller's location is unknown).<br/>
        /// Example: us-pdx-1
        /// </param>
        /// <param name="labels">
        /// Key-value pairs for organizing and filtering resources. Labels can be used to categorize resources by environment, project, team, or any custom taxonomy.<br/>
        /// Example: {"env":"development","project":"api-review","team":"engineering"}
        /// </param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::System.InvalidOperationException"></exception>
        global::System.Threading.Tasks.Task<global::Baseten.DriveV1> CreateDriveAsync(
            string? teamId = default,
            string? xTeamId = default,
            string? name = default,
            string? region = default,
            global::System.Collections.Generic.Dictionary<string, string>? labels = default,
            global::Baseten.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
    }
}