#nullable enable

namespace Baseten
{
    public partial interface ISchedulesClient
    {
        /// <summary>
        /// Create a sandbox schedule<br/>
        /// Run a command in the sandbox on a schedule. type CRON repeats on a 5-field cron expression in UTC, AT runs once at an RFC 3339 time, and SLEEP runs once after a duration from now (stored as AT). The sandbox is started if it is on standby. A one-time schedule is removed once it has run; its executions stay listed. A sandbox holds at most 100 schedules.
        /// </summary>
        /// <param name="teamId"></param>
        /// <param name="xTeamId"></param>
        /// <param name="sandboxName"></param>
        /// <param name="request"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::Baseten.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::Baseten.SandboxScheduleV1> CreateSandboxScheduleAsync(
            string sandboxName,

            global::Baseten.CreateSandboxScheduleRequestV1 request,
            string? teamId = default,
            string? xTeamId = default,
            global::Baseten.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Create a sandbox schedule<br/>
        /// Run a command in the sandbox on a schedule. type CRON repeats on a 5-field cron expression in UTC, AT runs once at an RFC 3339 time, and SLEEP runs once after a duration from now (stored as AT). The sandbox is started if it is on standby. A one-time schedule is removed once it has run; its executions stay listed. A sandbox holds at most 100 schedules.
        /// </summary>
        /// <param name="teamId"></param>
        /// <param name="xTeamId"></param>
        /// <param name="sandboxName"></param>
        /// <param name="request"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::Baseten.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::Baseten.AutoSDKHttpResponse<global::Baseten.SandboxScheduleV1>> CreateSandboxScheduleAsResponseAsync(
            string sandboxName,

            global::Baseten.CreateSandboxScheduleRequestV1 request,
            string? teamId = default,
            string? xTeamId = default,
            global::Baseten.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Create a sandbox schedule<br/>
        /// Run a command in the sandbox on a schedule. type CRON repeats on a 5-field cron expression in UTC, AT runs once at an RFC 3339 time, and SLEEP runs once after a duration from now (stored as AT). The sandbox is started if it is on standby. A one-time schedule is removed once it has run; its executions stay listed. A sandbox holds at most 100 schedules.
        /// </summary>
        /// <param name="teamId"></param>
        /// <param name="xTeamId"></param>
        /// <param name="sandboxName"></param>
        /// <param name="type">
        /// How the schedule fires. CRON repeats on a 5-field cron expression in UTC, AT runs once at an RFC 3339 time, SLEEP runs once after a duration from now and is stored as AT.<br/>
        /// Example: CRON
        /// </param>
        /// <param name="value">
        /// When the schedule fires. For CRON a 5-field cron expression in UTC (0 8 * * 1-5), for AT a future RFC 3339 time (2026-07-01T09:00:00Z), for SLEEP a duration (30m, 2h, 7d).<br/>
        /// Example: 0 8 * * 1-5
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
        global::System.Threading.Tasks.Task<global::Baseten.SandboxScheduleV1> CreateSandboxScheduleAsync(
            string sandboxName,
            global::Baseten.SandboxScheduleTypeV1 type,
            string value,
            global::Baseten.SandboxScheduleInputV1 input,
            string? teamId = default,
            string? xTeamId = default,
            int? maxExecutionsRetained = default,
            global::Baseten.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
    }
}