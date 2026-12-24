#nullable enable

namespace Baseten
{
    public partial interface ISchedulesClient
    {
        /// <summary>
        /// Update a sandbox schedule<br/>
        /// Partially update the schedule. Omitted fields remain unchanged; a supplied input replaces the previous one as a whole. An environment variable sent with the masked value read from this API keeps its stored value. Changing type requires value too.
        /// </summary>
        /// <param name="teamId"></param>
        /// <param name="xTeamId"></param>
        /// <param name="sandboxName"></param>
        /// <param name="scheduleId"></param>
        /// <param name="request"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::Baseten.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::Baseten.SandboxScheduleV1> UpdateSandboxScheduleAsync(
            string sandboxName,
            string scheduleId,

            global::Baseten.UpdateSandboxScheduleRequestV1 request,
            string? teamId = default,
            string? xTeamId = default,
            global::Baseten.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Update a sandbox schedule<br/>
        /// Partially update the schedule. Omitted fields remain unchanged; a supplied input replaces the previous one as a whole. An environment variable sent with the masked value read from this API keeps its stored value. Changing type requires value too.
        /// </summary>
        /// <param name="teamId"></param>
        /// <param name="xTeamId"></param>
        /// <param name="sandboxName"></param>
        /// <param name="scheduleId"></param>
        /// <param name="request"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::Baseten.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::Baseten.AutoSDKHttpResponse<global::Baseten.SandboxScheduleV1>> UpdateSandboxScheduleAsResponseAsync(
            string sandboxName,
            string scheduleId,

            global::Baseten.UpdateSandboxScheduleRequestV1 request,
            string? teamId = default,
            string? xTeamId = default,
            global::Baseten.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Update a sandbox schedule<br/>
        /// Partially update the schedule. Omitted fields remain unchanged; a supplied input replaces the previous one as a whole. An environment variable sent with the masked value read from this API keeps its stored value. Changing type requires value too.
        /// </summary>
        /// <param name="teamId"></param>
        /// <param name="xTeamId"></param>
        /// <param name="sandboxName"></param>
        /// <param name="scheduleId"></param>
        /// <param name="type">
        /// How the schedule fires. CRON repeats on a 5-field cron expression in UTC, AT runs once at an RFC 3339 time, SLEEP runs once after a duration from now and is stored as AT.<br/>
        /// Example: CRON
        /// </param>
        /// <param name="value">
        /// When the schedule fires, in the format of type.<br/>
        /// Example: 0 9 * * 1-5
        /// </param>
        /// <param name="input">
        /// The command a schedule runs in the sandbox.
        /// </param>
        /// <param name="maxExecutionsRetained">
        /// How many past executions of this schedule are kept and listed. Once reached, recording a new run deletes the oldest. It does not limit how many times the schedule runs. Defaults to 100, which suits most schedules; raise it only to keep a longer history, up to the limit of 1000. Lowering it deletes the oldest runs beyond the new value.<br/>
        /// Example: 100
        /// </param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::System.InvalidOperationException"></exception>
        global::System.Threading.Tasks.Task<global::Baseten.SandboxScheduleV1> UpdateSandboxScheduleAsync(
            string sandboxName,
            string scheduleId,
            string? teamId = default,
            string? xTeamId = default,
            global::Baseten.SandboxScheduleTypeV1? type = default,
            string? value = default,
            global::Baseten.SandboxScheduleInputV1? input = default,
            int? maxExecutionsRetained = default,
            global::Baseten.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
    }
}