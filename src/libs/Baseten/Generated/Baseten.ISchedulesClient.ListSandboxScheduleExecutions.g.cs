#nullable enable

namespace Baseten
{
    public partial interface ISchedulesClient
    {
        /// <summary>
        /// List sandbox schedule executions<br/>
        /// Return the runs of the sandbox's schedules, newest first, or of one schedule with schedule_id. status says whether the sandbox accepted the command, not whether the command succeeded; read its logs by process_name. Follow pagination.cursor while has_more is true. A sandbox name with no sandbox in the team returns 404.
        /// </summary>
        /// <param name="teamId"></param>
        /// <param name="xTeamId"></param>
        /// <param name="cursor">
        /// Example: eyJ2IjoxLCJsYXN0X2tleSI6ImJhc2V0ZW4tYXBpLXJldmlldy0wOTE2Iiwic29ydCI6ImRlc2MifQ
        /// </param>
        /// <param name="limit">
        /// Default Value: 20<br/>
        /// Example: 20
        /// </param>
        /// <param name="scheduleId">
        /// Example: schedule-0
        /// </param>
        /// <param name="sandboxName"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::Baseten.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::Baseten.ListSandboxScheduleExecutionsResponseV1> ListSandboxScheduleExecutionsAsync(
            string sandboxName,
            string? teamId = default,
            string? xTeamId = default,
            string? cursor = default,
            int? limit = default,
            string? scheduleId = default,
            global::Baseten.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// List sandbox schedule executions<br/>
        /// Return the runs of the sandbox's schedules, newest first, or of one schedule with schedule_id. status says whether the sandbox accepted the command, not whether the command succeeded; read its logs by process_name. Follow pagination.cursor while has_more is true. A sandbox name with no sandbox in the team returns 404.
        /// </summary>
        /// <param name="teamId"></param>
        /// <param name="xTeamId"></param>
        /// <param name="cursor">
        /// Example: eyJ2IjoxLCJsYXN0X2tleSI6ImJhc2V0ZW4tYXBpLXJldmlldy0wOTE2Iiwic29ydCI6ImRlc2MifQ
        /// </param>
        /// <param name="limit">
        /// Default Value: 20<br/>
        /// Example: 20
        /// </param>
        /// <param name="scheduleId">
        /// Example: schedule-0
        /// </param>
        /// <param name="sandboxName"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::Baseten.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::Baseten.AutoSDKHttpResponse<global::Baseten.ListSandboxScheduleExecutionsResponseV1>> ListSandboxScheduleExecutionsAsResponseAsync(
            string sandboxName,
            string? teamId = default,
            string? xTeamId = default,
            string? cursor = default,
            int? limit = default,
            string? scheduleId = default,
            global::Baseten.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
    }
}