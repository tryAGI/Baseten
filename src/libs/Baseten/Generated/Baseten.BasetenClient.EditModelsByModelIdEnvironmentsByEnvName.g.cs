
#nullable enable

namespace Baseten
{
    public partial class BasetenClient
    {


        private static readonly global::Baseten.EndPointSecurityRequirement s_EditModelsByModelIdEnvironmentsByEnvNameSecurityRequirement0 =
            new global::Baseten.EndPointSecurityRequirement
            {
                Authorizations = new global::Baseten.EndPointAuthorizationRequirement[]
                {                    new global::Baseten.EndPointAuthorizationRequirement
                    {
                        Type = "Http",
                        SchemeId = "HttpBearer",
                        Location = "Header",
                        Name = "Bearer",
                        FriendlyName = "Bearer",
                    },
                },
            };
        private static readonly global::Baseten.EndPointSecurityRequirement[] s_EditModelsByModelIdEnvironmentsByEnvNameSecurityRequirements =
            new global::Baseten.EndPointSecurityRequirement[]
            {                s_EditModelsByModelIdEnvironmentsByEnvNameSecurityRequirement0,
            };
        partial void PrepareEditModelsByModelIdEnvironmentsByEnvNameArguments(
            global::System.Net.Http.HttpClient httpClient,
            ref string modelId,
            ref string envName,
            global::Baseten.UpdateEnvironmentRequestV1 request);
        partial void PrepareEditModelsByModelIdEnvironmentsByEnvNameRequest(
            global::System.Net.Http.HttpClient httpClient,
            global::System.Net.Http.HttpRequestMessage httpRequestMessage,
            string modelId,
            string envName,
            global::Baseten.UpdateEnvironmentRequestV1 request);
        partial void ProcessEditModelsByModelIdEnvironmentsByEnvNameResponse(
            global::System.Net.Http.HttpClient httpClient,
            global::System.Net.Http.HttpResponseMessage httpResponseMessage);

        partial void ProcessEditModelsByModelIdEnvironmentsByEnvNameResponseContent(
            global::System.Net.Http.HttpClient httpClient,
            global::System.Net.Http.HttpResponseMessage httpResponseMessage,
            ref string content);

        /// <summary>
        /// Updates an environment's settings<br/>
        /// Asynchronously updates an environment's settings. Poll the GET endpoint for the applied state.
        /// </summary>
        /// <param name="modelId"></param>
        /// <param name="envName"></param>
        /// <param name="request"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::Baseten.ApiException"></exception>
        /// <remarks>
        /// curl --request PATCH \<br/>
        /// --url https://api.baseten.co/v1/models/{model_id}/environments/{env_name} \<br/>
        /// --header "Authorization: Bearer $BASETEN_API_KEY" \<br/>
        /// --data '{<br/>
        ///   "autoscaling_settings": {<br/>
        ///     "autoscaling_window": 800,<br/>
        ///     "concurrency_target": 3,<br/>
        ///     "max_replica": 2,<br/>
        ///     "max_scale_down_rate": null,<br/>
        ///     "min_replica": 1,<br/>
        ///     "scale_down_delay": 60,<br/>
        ///     "target_in_flight_tokens": null,<br/>
        ///     "target_utilization_percentage": null<br/>
        ///   },<br/>
        ///   "promotion_settings": {<br/>
        ///     "promotion_cleanup_strategy": null,<br/>
        ///     "ramp_up_duration_seconds": null,<br/>
        ///     "ramp_up_while_promoting": null,<br/>
        ///     "redeploy_on_promotion": true,<br/>
        ///     "rolling_deploy": true,<br/>
        ///     "rolling_deploy_config": null<br/>
        ///   },<br/>
        ///   "autoscaling_schedule_settings": {<br/>
        ///     "schedules": [<br/>
        ///       {<br/>
        ///         "autoscaling_settings": {<br/>
        ///           "autoscaling_window": null,<br/>
        ///           "concurrency_target": null,<br/>
        ///           "max_replica": 8,<br/>
        ///           "max_scale_down_rate": null,<br/>
        ///           "min_replica": 2,<br/>
        ///           "scale_down_delay": null,<br/>
        ///           "target_in_flight_tokens": null,<br/>
        ///           "target_utilization_percentage": null<br/>
        ///         },<br/>
        ///         "cadence": "DAILY",<br/>
        ///         "enabled": true,<br/>
        ///         "end_hour": 10,<br/>
        ///         "end_minute": 0,<br/>
        ///         "name": "weekday-peak",<br/>
        ///         "start_hour": 8,<br/>
        ///         "start_minute": 0,<br/>
        ///         "weekdays": [<br/>
        ///           "MONDAY",<br/>
        ///           "TUESDAY",<br/>
        ///           "WEDNESDAY",<br/>
        ///           "THURSDAY",<br/>
        ///           "FRIDAY"<br/>
        ///         ]<br/>
        ///       }<br/>
        ///     ],<br/>
        ///     "timezone": "America/Los_Angeles"<br/>
        ///   },<br/>
        ///   "request_backpressure_settings": {<br/>
        ///     "policy": "REJECT_ON_FULL"<br/>
        ///   },<br/>
        ///   "traffic_routing_settings": {<br/>
        ///     "rules": [<br/>
        ///       {<br/>
        ///         "expires_at": "2026-10-13T18:00:00Z",<br/>
        ///         "percent_traffic": 25,<br/>
        ///         "propagate_client_cancellation": true,<br/>
        ///         "sampling_mode": "USER_SESSION",<br/>
        ///         "targets": [<br/>
        ///           {<br/>
        ///             "deployment_id": "abc123"<br/>
        ///           }<br/>
        ///         ],<br/>
        ///         "type": "SHADOW"<br/>
        ///       }<br/>
        ///     ]<br/>
        ///   }<br/>
        /// }'
        /// </remarks>
        public async global::System.Threading.Tasks.Task<global::Baseten.UpdateEnvironmentResponseV1> EditModelsByModelIdEnvironmentsByEnvNameAsync(
            string modelId,
            string envName,

            global::Baseten.UpdateEnvironmentRequestV1 request,
            global::Baseten.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default)
        {
            var __response = await EditModelsByModelIdEnvironmentsByEnvNameAsResponseAsync(
                modelId: modelId,
                envName: envName,

                request: request,
                requestOptions: requestOptions,
                cancellationToken: cancellationToken
            ).ConfigureAwait(false);

            return __response.Body;
        }
        /// <summary>
        /// Updates an environment's settings<br/>
        /// Asynchronously updates an environment's settings. Poll the GET endpoint for the applied state.
        /// </summary>
        /// <param name="modelId"></param>
        /// <param name="envName"></param>
        /// <param name="request"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::Baseten.ApiException"></exception>
        /// <remarks>
        /// curl --request PATCH \<br/>
        /// --url https://api.baseten.co/v1/models/{model_id}/environments/{env_name} \<br/>
        /// --header "Authorization: Bearer $BASETEN_API_KEY" \<br/>
        /// --data '{<br/>
        ///   "autoscaling_settings": {<br/>
        ///     "autoscaling_window": 800,<br/>
        ///     "concurrency_target": 3,<br/>
        ///     "max_replica": 2,<br/>
        ///     "max_scale_down_rate": null,<br/>
        ///     "min_replica": 1,<br/>
        ///     "scale_down_delay": 60,<br/>
        ///     "target_in_flight_tokens": null,<br/>
        ///     "target_utilization_percentage": null<br/>
        ///   },<br/>
        ///   "promotion_settings": {<br/>
        ///     "promotion_cleanup_strategy": null,<br/>
        ///     "ramp_up_duration_seconds": null,<br/>
        ///     "ramp_up_while_promoting": null,<br/>
        ///     "redeploy_on_promotion": true,<br/>
        ///     "rolling_deploy": true,<br/>
        ///     "rolling_deploy_config": null<br/>
        ///   },<br/>
        ///   "autoscaling_schedule_settings": {<br/>
        ///     "schedules": [<br/>
        ///       {<br/>
        ///         "autoscaling_settings": {<br/>
        ///           "autoscaling_window": null,<br/>
        ///           "concurrency_target": null,<br/>
        ///           "max_replica": 8,<br/>
        ///           "max_scale_down_rate": null,<br/>
        ///           "min_replica": 2,<br/>
        ///           "scale_down_delay": null,<br/>
        ///           "target_in_flight_tokens": null,<br/>
        ///           "target_utilization_percentage": null<br/>
        ///         },<br/>
        ///         "cadence": "DAILY",<br/>
        ///         "enabled": true,<br/>
        ///         "end_hour": 10,<br/>
        ///         "end_minute": 0,<br/>
        ///         "name": "weekday-peak",<br/>
        ///         "start_hour": 8,<br/>
        ///         "start_minute": 0,<br/>
        ///         "weekdays": [<br/>
        ///           "MONDAY",<br/>
        ///           "TUESDAY",<br/>
        ///           "WEDNESDAY",<br/>
        ///           "THURSDAY",<br/>
        ///           "FRIDAY"<br/>
        ///         ]<br/>
        ///       }<br/>
        ///     ],<br/>
        ///     "timezone": "America/Los_Angeles"<br/>
        ///   },<br/>
        ///   "request_backpressure_settings": {<br/>
        ///     "policy": "REJECT_ON_FULL"<br/>
        ///   },<br/>
        ///   "traffic_routing_settings": {<br/>
        ///     "rules": [<br/>
        ///       {<br/>
        ///         "expires_at": "2026-10-13T18:00:00Z",<br/>
        ///         "percent_traffic": 25,<br/>
        ///         "propagate_client_cancellation": true,<br/>
        ///         "sampling_mode": "USER_SESSION",<br/>
        ///         "targets": [<br/>
        ///           {<br/>
        ///             "deployment_id": "abc123"<br/>
        ///           }<br/>
        ///         ],<br/>
        ///         "type": "SHADOW"<br/>
        ///       }<br/>
        ///     ]<br/>
        ///   }<br/>
        /// }'
        /// </remarks>
        public async global::System.Threading.Tasks.Task<global::Baseten.AutoSDKHttpResponse<global::Baseten.UpdateEnvironmentResponseV1>> EditModelsByModelIdEnvironmentsByEnvNameAsResponseAsync(
            string modelId,
            string envName,

            global::Baseten.UpdateEnvironmentRequestV1 request,
            global::Baseten.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default)
        {
            request = request ?? throw new global::System.ArgumentNullException(nameof(request));

            PrepareArguments(
                client: HttpClient);
            PrepareEditModelsByModelIdEnvironmentsByEnvNameArguments(
                httpClient: HttpClient,
                modelId: ref modelId,
                envName: ref envName,
                request: request);


            var __authorizations = global::Baseten.EndPointSecurityResolver.ResolveAuthorizations(
                availableAuthorizations: Authorizations,
                securityRequirements: s_EditModelsByModelIdEnvironmentsByEnvNameSecurityRequirements,
                operationName: "EditModelsByModelIdEnvironmentsByEnvNameAsync");

            using var __timeoutCancellationTokenSource = global::Baseten.AutoSDKRequestOptionsSupport.CreateTimeoutCancellationTokenSource(
                clientOptions: Options,
                requestOptions: requestOptions,
                cancellationToken: cancellationToken);
            var __effectiveCancellationToken = __timeoutCancellationTokenSource?.Token ?? cancellationToken;
            var __effectiveReadResponseAsString = global::Baseten.AutoSDKRequestOptionsSupport.GetReadResponseAsString(
                clientOptions: Options,
                requestOptions: requestOptions,
                fallbackValue: ReadResponseAsString);
            var __maxAttempts = global::Baseten.AutoSDKRequestOptionsSupport.GetMaxAttempts(
                clientOptions: Options,
                requestOptions: requestOptions,
                supportsRetry: true);

            global::System.Net.Http.HttpRequestMessage __CreateHttpRequest()
            {

                            var __pathBuilder = new global::Baseten.PathBuilder(
                                path: $"/v1/models/{modelId}/environments/{envName}",
                                baseUri: HttpClient.BaseAddress);
                            var __path = __pathBuilder.ToString();
                __path = global::Baseten.AutoSDKRequestOptionsSupport.AppendQueryParameters(
                    path: __path,
                    clientParameters: Options.QueryParameters,
                    requestParameters: requestOptions?.QueryParameters);
                var __httpRequest = new global::System.Net.Http.HttpRequestMessage(
                    method: new global::System.Net.Http.HttpMethod("PATCH"),
                    requestUri: new global::System.Uri(__path, global::System.UriKind.RelativeOrAbsolute));
#if NET6_0_OR_GREATER
                __httpRequest.Version = global::System.Net.HttpVersion.Version11;
                __httpRequest.VersionPolicy = global::System.Net.Http.HttpVersionPolicy.RequestVersionOrHigher;
#endif

            foreach (var __authorization in __authorizations)
            {
                if (__authorization.Type == "Http" ||
                    __authorization.Type == "OAuth2" ||
                    __authorization.Type == "OpenIdConnect")
                {
                    __httpRequest.Headers.Authorization = new global::System.Net.Http.Headers.AuthenticationHeaderValue(
                        scheme: __authorization.Name,
                        parameter: __authorization.Value);
                }
                else if (__authorization.Type == "ApiKey" &&
                         __authorization.Location == "Header")
                {
                    __httpRequest.Headers.Add(__authorization.Name, __authorization.Value);
                }
            }
                            var __httpRequestContentBody = request.ToJson(JsonSerializerContext);
                            var __httpRequestContent = new global::System.Net.Http.StringContent(
                                content: __httpRequestContentBody,
                                encoding: global::System.Text.Encoding.UTF8,
                                mediaType: "application/json");
                            __httpRequest.Content = __httpRequestContent;
                global::Baseten.AutoSDKRequestOptionsSupport.ApplyHeaders(
                    request: __httpRequest,
                    clientHeaders: Options.Headers,
                    requestHeaders: requestOptions?.Headers);

                PrepareRequest(
                    client: HttpClient,
                    request: __httpRequest);
                PrepareEditModelsByModelIdEnvironmentsByEnvNameRequest(
                    httpClient: HttpClient,
                    httpRequestMessage: __httpRequest,
                    modelId: modelId,
                    envName: envName,
                    request: request);

                return __httpRequest;
            }

            global::System.Net.Http.HttpRequestMessage? __httpRequest = null;
            global::System.Net.Http.HttpResponseMessage? __response = null;
            var __attemptNumber = 0;
            try
            {
                for (var __attempt = 1; __attempt <= __maxAttempts; __attempt++)
                {
                    __attemptNumber = __attempt;
                    __httpRequest = __CreateHttpRequest();
                    await global::Baseten.AutoSDKRequestOptionsSupport.OnBeforeRequestAsync(
                            clientOptions: Options,
                            context: global::Baseten.AutoSDKRequestOptionsSupport.CreateHookContext(
                                operationId: "editModelsByModelIdEnvironmentsByEnvName",
                                methodName: "EditModelsByModelIdEnvironmentsByEnvNameAsync",
                                pathTemplate: "$\"/v1/models/{modelId}/environments/{envName}\"",
                                httpMethod: "PATCH",
                                baseUri: BaseUri,
                                request: __httpRequest ?? throw new global::System.InvalidOperationException("The HTTP request was not created before invoking a request hook."),
                                response: null,
                                exception: null,
                                clientOptions: Options,
                                requestOptions: requestOptions,
                                attempt: __attempt,
                                maxAttempts: __maxAttempts,
                                willRetry: false,
                                retryDelay: null,
                                retryReason: global::System.String.Empty,
                                cancellationToken: __effectiveCancellationToken)).ConfigureAwait(false);
                    try
                    {
                        __response = await HttpClient.SendAsync(
                request: __httpRequest,
                completionOption: global::Baseten.AutoSDKRequestOptionsSupport.GetCompletionOption(clientOptions: Options, requestOptions: requestOptions, fallbackValue: global::System.Net.Http.HttpCompletionOption.ResponseContentRead),
                cancellationToken: __effectiveCancellationToken).ConfigureAwait(false);
                    }
                    catch (global::System.Net.Http.HttpRequestException __exception)
                    {
                        var __retryDelay = global::Baseten.AutoSDKRequestOptionsSupport.GetRetryDelay(
                            clientOptions: Options,
                            requestOptions: requestOptions,
                            response: null,
                            attempt: __attempt);
                        var __willRetry = __attempt < __maxAttempts && !__effectiveCancellationToken.IsCancellationRequested;
                        await global::Baseten.AutoSDKRequestOptionsSupport.OnAfterErrorAsync(
                            clientOptions: Options,
                            context: global::Baseten.AutoSDKRequestOptionsSupport.CreateHookContext(
                                operationId: "editModelsByModelIdEnvironmentsByEnvName",
                                methodName: "EditModelsByModelIdEnvironmentsByEnvNameAsync",
                                pathTemplate: "$\"/v1/models/{modelId}/environments/{envName}\"",
                                httpMethod: "PATCH",
                                baseUri: BaseUri,
                                request: __httpRequest ?? throw new global::System.InvalidOperationException("The HTTP request was not created before invoking a request hook."),
                                response: null,
                                exception: __exception,
                                clientOptions: Options,
                                requestOptions: requestOptions,
                                attempt: __attempt,
                                maxAttempts: __maxAttempts,
                                willRetry: __willRetry,
                                retryDelay: __willRetry ? __retryDelay : (global::System.TimeSpan?)null,
                                retryReason: "exception",
                                cancellationToken: __effectiveCancellationToken)).ConfigureAwait(false);
                        if (!__willRetry)
                        {
                            throw;
                        }

                        __httpRequest.Dispose();
                        __httpRequest = null;
                        await global::Baseten.AutoSDKRequestOptionsSupport.DelayBeforeRetryAsync(
                            retryDelay: __retryDelay,
                            cancellationToken: __effectiveCancellationToken).ConfigureAwait(false);
                        continue;
                    }

                    if (__response != null &&
                        (requestOptions?.OnResponseHeadersAsync is not null ||
                         Options.OnResponseHeadersAsync is not null))
                    {
                        try
                        {
                            await global::Baseten.AutoSDKRequestOptionsSupport.OnResponseHeadersAsync(
                                clientOptions: Options,
                                requestOptions: requestOptions,
                                response: __response,
                                cancellationToken: __effectiveCancellationToken).ConfigureAwait(false);
                        }
                        catch
                        {
                            __response.Dispose();
                            __response = null;
                            throw;
                        }
                    }

                    if (__response != null &&
                        __attempt < __maxAttempts &&
                        global::Baseten.AutoSDKRequestOptionsSupport.ShouldRetryStatusCode(__response.StatusCode))
                    {
                        var __retryDelay = global::Baseten.AutoSDKRequestOptionsSupport.GetRetryDelay(
                            clientOptions: Options,
                            requestOptions: requestOptions,
                            response: __response,
                            attempt: __attempt);
                        await global::Baseten.AutoSDKRequestOptionsSupport.OnAfterErrorAsync(
                            clientOptions: Options,
                            context: global::Baseten.AutoSDKRequestOptionsSupport.CreateHookContext(
                                operationId: "editModelsByModelIdEnvironmentsByEnvName",
                                methodName: "EditModelsByModelIdEnvironmentsByEnvNameAsync",
                                pathTemplate: "$\"/v1/models/{modelId}/environments/{envName}\"",
                                httpMethod: "PATCH",
                                baseUri: BaseUri,
                                request: __httpRequest ?? throw new global::System.InvalidOperationException("The HTTP request was not created before invoking a request hook."),
                                response: __response,
                                exception: null,
                                clientOptions: Options,
                                requestOptions: requestOptions,
                                attempt: __attempt,
                                maxAttempts: __maxAttempts,
                                willRetry: true,
                                retryDelay: __retryDelay,
                                retryReason: "status:" + ((int)__response.StatusCode).ToString(global::System.Globalization.CultureInfo.InvariantCulture),
                                cancellationToken: __effectiveCancellationToken)).ConfigureAwait(false);
                        __response.Dispose();
                        __response = null;
                        __httpRequest.Dispose();
                        __httpRequest = null;
                        await global::Baseten.AutoSDKRequestOptionsSupport.DelayBeforeRetryAsync(
                            retryDelay: __retryDelay,
                            cancellationToken: __effectiveCancellationToken).ConfigureAwait(false);
                        continue;
                    }

                    break;
                }

                if (__response == null)
                {
                    throw new global::System.InvalidOperationException("No response received.");
                }

                using (__response)
                {

                ProcessResponse(
                    client: HttpClient,
                    response: __response);
                ProcessEditModelsByModelIdEnvironmentsByEnvNameResponse(
                    httpClient: HttpClient,
                    httpResponseMessage: __response);
                if (__response.IsSuccessStatusCode)
                {
                    await global::Baseten.AutoSDKRequestOptionsSupport.OnAfterSuccessAsync(
                            clientOptions: Options,
                            context: global::Baseten.AutoSDKRequestOptionsSupport.CreateHookContext(
                                operationId: "editModelsByModelIdEnvironmentsByEnvName",
                                methodName: "EditModelsByModelIdEnvironmentsByEnvNameAsync",
                                pathTemplate: "$\"/v1/models/{modelId}/environments/{envName}\"",
                                httpMethod: "PATCH",
                                baseUri: BaseUri,
                                request: __httpRequest ?? throw new global::System.InvalidOperationException("The HTTP request was not created before invoking a request hook."),
                                response: __response,
                                exception: null,
                                clientOptions: Options,
                                requestOptions: requestOptions,
                                attempt: __attemptNumber,
                                maxAttempts: __maxAttempts,
                                willRetry: false,
                                retryDelay: null,
                                retryReason: global::System.String.Empty,
                                cancellationToken: __effectiveCancellationToken)).ConfigureAwait(false);
                }
                else
                {
                    await global::Baseten.AutoSDKRequestOptionsSupport.OnAfterErrorAsync(
                            clientOptions: Options,
                            context: global::Baseten.AutoSDKRequestOptionsSupport.CreateHookContext(
                                operationId: "editModelsByModelIdEnvironmentsByEnvName",
                                methodName: "EditModelsByModelIdEnvironmentsByEnvNameAsync",
                                pathTemplate: "$\"/v1/models/{modelId}/environments/{envName}\"",
                                httpMethod: "PATCH",
                                baseUri: BaseUri,
                                request: __httpRequest ?? throw new global::System.InvalidOperationException("The HTTP request was not created before invoking a request hook."),
                                response: __response,
                                exception: null,
                                clientOptions: Options,
                                requestOptions: requestOptions,
                                attempt: __attemptNumber,
                                maxAttempts: __maxAttempts,
                                willRetry: false,
                                retryDelay: null,
                                retryReason: global::System.String.Empty,
                                cancellationToken: __effectiveCancellationToken)).ConfigureAwait(false);
                }

                            if (__effectiveReadResponseAsString)
                            {
                                var __content = await __response.Content.ReadAsStringAsync(
                #if NET5_0_OR_GREATER
                                    __effectiveCancellationToken
                #endif
                                ).ConfigureAwait(false);

                                ProcessResponseContent(
                                    client: HttpClient,
                                    response: __response,
                                    content: ref __content);
                                ProcessEditModelsByModelIdEnvironmentsByEnvNameResponseContent(
                                    httpClient: HttpClient,
                                    httpResponseMessage: __response,
                                    content: ref __content);

                                try
                                {
                                    __response.EnsureSuccessStatusCode();

                                    var __value = global::Baseten.UpdateEnvironmentResponseV1.FromJson(__content, JsonSerializerContext) ??
                                        throw new global::System.InvalidOperationException($"Response deserialization failed for \"{__content}\" ");
                                    return new global::Baseten.AutoSDKHttpResponse<global::Baseten.UpdateEnvironmentResponseV1>(
                                        statusCode: __response.StatusCode,
                                        headers: global::Baseten.AutoSDKHttpResponse.CreateHeaders(__response),
                                        requestUri: __response.RequestMessage?.RequestUri,
                                        body: __value);
                                }
                                catch (global::System.Exception __ex)
                                {
                                    throw global::Baseten.ApiException.Create(
                                        statusCode: __response.StatusCode,
                                        message: __content is { Length: > 0 } ? __content : __response.ReasonPhrase ?? string.Empty,
                                        innerException: __ex,
                                        responseBody: __content,
                                        responseHeaders: global::System.Linq.Enumerable.ToDictionary(
                                            __response.Headers,
                                            h => h.Key,
                                            h => h.Value));
                                }
                            }
                            else
                            {
                                try
                                {
                                    __response.EnsureSuccessStatusCode();
                                    using var __content = await __response.Content.ReadAsStreamAsync(
                #if NET5_0_OR_GREATER
                                        __effectiveCancellationToken
                #endif
                                    ).ConfigureAwait(false);

                                    var __value = await global::Baseten.UpdateEnvironmentResponseV1.FromJsonStreamAsync(__content, JsonSerializerContext).ConfigureAwait(false) ??
                                        throw new global::System.InvalidOperationException("Response deserialization failed.");
                                    return new global::Baseten.AutoSDKHttpResponse<global::Baseten.UpdateEnvironmentResponseV1>(
                                        statusCode: __response.StatusCode,
                                        headers: global::Baseten.AutoSDKHttpResponse.CreateHeaders(__response),
                                        requestUri: __response.RequestMessage?.RequestUri,
                                        body: __value);
                                }
                                catch (global::System.Exception __ex)
                                {
                                    string? __content = null;
                                    try
                                    {
                                        __content = await __response.Content.ReadAsStringAsync(
                #if NET5_0_OR_GREATER
                                            __effectiveCancellationToken
                #endif
                                        ).ConfigureAwait(false);
                                    }
                                    catch (global::System.Exception)
                                    {
                                    }

                                    throw global::Baseten.ApiException.Create(
                                        statusCode: __response.StatusCode,
                                        message: __content is { Length: > 0 } ? __content : __response.ReasonPhrase ?? string.Empty,
                                        innerException: __ex,
                                        responseBody: __content,
                                        responseHeaders: global::System.Linq.Enumerable.ToDictionary(
                                            __response.Headers,
                                            h => h.Key,
                                            h => h.Value));
                                }
                            }

                }
            }
            finally
            {
                __httpRequest?.Dispose();
            }
        }
        /// <summary>
        /// Updates an environment's settings<br/>
        /// Asynchronously updates an environment's settings. Poll the GET endpoint for the applied state.
        /// </summary>
        /// <param name="modelId"></param>
        /// <param name="envName"></param>
        /// <param name="autoscalingSettings">
        /// Autoscaling settings for the environment<br/>
        /// Default Value: openapi-json-null-sentinel-value-2BF93600-0FE4-4250-987A-E5DDB203E464
        /// </param>
        /// <param name="promotionSettings">
        /// Promotion settings for the environment<br/>
        /// Default Value: openapi-json-null-sentinel-value-2BF93600-0FE4-4250-987A-E5DDB203E464
        /// </param>
        /// <param name="autoscalingScheduleSettings">
        /// Partial autoscaling schedule collection update. Omitted collection fields and existing schedules are unchanged; each submitted schedule is a complete create or replacement.<br/>
        /// Default Value: openapi-json-null-sentinel-value-2BF93600-0FE4-4250-987A-E5DDB203E464
        /// </param>
        /// <param name="requestBackpressureSettings">
        /// Request backpressure settings for the environment.<br/>
        /// Default Value: openapi-json-null-sentinel-value-2BF93600-0FE4-4250-987A-E5DDB203E464
        /// </param>
        /// <param name="trafficRoutingSettings">
        /// Partial traffic routing rule update. Each submitted rule is a complete create or replace. Deletes are applied first. In development.<br/>
        /// Default Value: openapi-json-null-sentinel-value-2BF93600-0FE4-4250-987A-E5DDB203E464
        /// </param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::System.InvalidOperationException"></exception>
        public async global::System.Threading.Tasks.Task<global::Baseten.UpdateEnvironmentResponseV1> EditModelsByModelIdEnvironmentsByEnvNameAsync(
            string modelId,
            string envName,
            global::Baseten.UpdateAutoscalingSettingsV1? autoscalingSettings = default,
            global::Baseten.UpdateModelPromotionSettingsV1? promotionSettings = default,
            global::Baseten.UpdateAutoscalingScheduleSettingsV1? autoscalingScheduleSettings = default,
            global::Baseten.UpdateRequestBackpressureSettingsV1? requestBackpressureSettings = default,
            global::Baseten.UpdateTrafficRoutingSettingsV1? trafficRoutingSettings = default,
            global::Baseten.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default)
        {
            var __request = new global::Baseten.UpdateEnvironmentRequestV1
            {
                AutoscalingSettings = autoscalingSettings,
                PromotionSettings = promotionSettings,
                AutoscalingScheduleSettings = autoscalingScheduleSettings,
                RequestBackpressureSettings = requestBackpressureSettings,
                TrafficRoutingSettings = trafficRoutingSettings,
            };

            return await EditModelsByModelIdEnvironmentsByEnvNameAsync(
                modelId: modelId,
                envName: envName,
                request: __request,
                requestOptions: requestOptions,
                cancellationToken: cancellationToken).ConfigureAwait(false);
        }
    }
}