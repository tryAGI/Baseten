#nullable enable
#pragma warning disable CS0618

using System.CommandLine;

namespace Baseten.CLI.Commands;

internal static partial class CreateTelemetryExportConfigsCommandApiCommand
{
    private static Option<global::Baseten.TelemetryExportTypeV1> ExportType { get; } = new(
        name: @"--export-type")
    {
        Description = @"Kind of telemetry to export. An organization has at most one configuration per kind.",
        Required = true,
    };

    private static Option<string> Endpoint { get; } = new(
        name: @"--endpoint")
    {
        Description = @"OTLP endpoint",
        Required = true,
    };

    private static Option<global::Baseten.TelemetryExportProtocolV1?> Protocol { get; } = new(
        name: @"--protocol")
    {
        Description = @"OTLP protocol",
    };

    private static Option<global::Baseten.TelemetryExportMetricsTemporalityV1?> MetricsTemporality { get; } = new(
        name: @"--metrics-temporality")
    {
        Description = @"Applies only to METRICS exports. Defaults to CUMULATIVE if omitted or null. Datadog requires DELTA.",
    };

    private static Option<string> AuthHeaderName { get; } = new(
        name: @"--auth-header-name")
    {
        Description = @"Authentication header name",
        Required = true,
    };

    private static Option<string?> AuthHeaderValue { get; } = new(
        name: @"--auth-header-value")
    {
        Description = @"Authentication header value",
    };

    private static Option<global::System.Collections.Generic.Dictionary<string, string>?> AdditionalHeaders { get; } = new(
        name: @"--additional-headers")
    {
        Description = @"Up to 3 additional HTTP headers sent with each export request. Do not include secrets. Baseten stores these values in plaintext and returns them to callers who can edit the export configuration.",
    };

    private static Option<bool> Enabled { get; } = new(
        name: @"--enabled")
    {
        Description = @"Whether exporting is enabled",
        Required = true,
    };

    private static Option<bool?> EnrollExistingDeployments { get; } = CliRuntime.CreateNullableBoolOption(
        name: @"--enroll-existing-deployments",
        description: @"For a metrics export: also enroll the organization's existing deployments. A one-time action that is not stored. New deployments are enrolled automatically.");

    private static Option<int?> SamplePercentage { get; } = new(
        name: @"--sample-percentage")
    {
        Description = @"Percentage of requests traced, from 1 to 100. Applies only to TRACES exports. Defaults to 100.",
    };
      private static Option<string?> Input { get; } = new(@"--input")
      {
          Description = "Load request JSON from a file path, '-' for stdin, or an inline JSON object/array string.",
      };

      private static Option<string?> RequestJson { get; } = new(@"--request-json")
      {
          Description = "Request body as JSON.",
          Hidden = true,
      };

      private static Option<string?> RequestFile { get; } = new(@"--request-file")
      {
          Description = "Path to a JSON request file, or '-' for stdin.",
          Hidden = true,
      };

                    private static string FormatResponse(ParseResult parseResult, global::Baseten.TelemetryExportConfigV1 value, global::System.Text.Json.Serialization.JsonSerializerContext context, bool truncateLongStrings)
                    {
                        string? text = null;
                        CustomizeResponseText(parseResult, value, ref text);
                        if (!string.IsNullOrWhiteSpace(text))
                        {
                            return text;
                        }

                        var hints = new Dictionary<string, CliFormatHint>(StringComparer.OrdinalIgnoreCase)
                        {
                        };
                        CustomizeResponseFormatHints(hints);
                        return CliRuntime.FormatHumanReadable(value, context, truncateLongStrings, hints);
                    }

                    static partial void CustomizeResponseText(ParseResult parseResult, global::Baseten.TelemetryExportConfigV1 value, ref string? text);
                    static partial void CustomizeResponseFormatHints(Dictionary<string, CliFormatHint> hints);


    static partial void CustomizeCommand(ref Command command);

    public static Command Create(string? commandName = null)
    {
        var command = new Command(commandName ?? @"create-telemetry-export-configs", @"Creates a telemetry export configuration");
                        command.Options.Add(ExportType);
                        command.Options.Add(Endpoint);
                        command.Options.Add(Protocol);
                        command.Options.Add(MetricsTemporality);
                        command.Options.Add(AuthHeaderName);
                        command.Options.Add(AuthHeaderValue);
                        command.Options.Add(AdditionalHeaders);
                        command.Options.Add(Enabled);
                        command.Options.Add(EnrollExistingDeployments);
                        command.Options.Add(SamplePercentage);
          command.Options.Add(Input);
          command.Options.Add(RequestJson);
          command.Options.Add(RequestFile);
          command.Validators.Add(result =>
          {
              var hasInput = result.GetResult(Input) is not null;
              var hasRequestJson = result.GetResult(RequestJson) is not null;
              var hasRequestFile = result.GetResult(RequestFile) is not null;
              var specifiedCount = (hasInput ? 1 : 0) + (hasRequestJson ? 1 : 0) + (hasRequestFile ? 1 : 0);
              if (specifiedCount > 1)
              {
                  result.AddError(@"Specify at most one of --input, --request-json, or --request-file.");
              }
          });

        command.SetAction(async (ParseResult parseResult, CancellationToken cancellationToken) =>
            await CliRuntime.RunAsync(async () =>
            {
                        var __requestBase = await CliRuntime.ReadRequestOrDefaultAsync<global::Baseten.CreateTelemetryExportConfigRequestV1>(
                            parseResult,
                            Input,
                            RequestJson,
                            RequestFile,
                            global::Baseten.SourceGenerationContext.Default,
                            cancellationToken).ConfigureAwait(false);
                        var exportType = parseResult.GetRequiredValue(ExportType);
                        var endpoint = parseResult.GetRequiredValue(Endpoint);
                        var protocol = CliRuntime.WasSpecified(parseResult, Protocol) ? parseResult.GetValue(Protocol) : (__requestBase is { } __ProtocolBaseValue ? __ProtocolBaseValue.Protocol : default);
                        var metricsTemporality = CliRuntime.WasSpecified(parseResult, MetricsTemporality) ? parseResult.GetValue(MetricsTemporality) : (__requestBase is { } __MetricsTemporalityBaseValue ? __MetricsTemporalityBaseValue.MetricsTemporality : default);
                        var authHeaderName = parseResult.GetRequiredValue(AuthHeaderName);
                        var authHeaderValue = CliRuntime.WasSpecified(parseResult, AuthHeaderValue) ? parseResult.GetValue(AuthHeaderValue) : (__requestBase is { } __AuthHeaderValueBaseValue ? __AuthHeaderValueBaseValue.AuthHeaderValue : default);
                        var additionalHeaders = CliRuntime.WasSpecified(parseResult, AdditionalHeaders) ? parseResult.GetValue(AdditionalHeaders) : (__requestBase is { } __AdditionalHeadersBaseValue ? __AdditionalHeadersBaseValue.AdditionalHeaders : default);
                        var enabled = parseResult.GetRequiredValue(Enabled);
                        var enrollExistingDeployments = CliRuntime.WasSpecified(parseResult, EnrollExistingDeployments) ? parseResult.GetValue(EnrollExistingDeployments) : (__requestBase is { } __EnrollExistingDeploymentsBaseValue ? __EnrollExistingDeploymentsBaseValue.EnrollExistingDeployments : default);
                        var samplePercentage = CliRuntime.WasSpecified(parseResult, SamplePercentage) ? parseResult.GetValue(SamplePercentage) : (__requestBase is { } __SamplePercentageBaseValue ? __SamplePercentageBaseValue.SamplePercentage : default);
                using var client = await CliRuntime.CreateClientAsync(parseResult, cancellationToken).ConfigureAwait(false);


                                var response = await client.CreateTelemetryExportConfigsAsync(
                                    exportType: exportType,
                                    endpoint: endpoint,
                                    protocol: protocol,
                                    metricsTemporality: metricsTemporality,
                                    authHeaderName: authHeaderName,
                                    authHeaderValue: authHeaderValue,
                                    additionalHeaders: additionalHeaders,
                                    enabled: enabled,
                                    enrollExistingDeployments: enrollExistingDeployments,
                                    samplePercentage: samplePercentage,
                                    cancellationToken: cancellationToken).ConfigureAwait(false);


                                await CliRuntime.WriteResponseAsync(
                                    parseResult,
                                    response,
                                    global::Baseten.SourceGenerationContext.Default,
                                    FormatResponse,
                                    cancellationToken).ConfigureAwait(false);
            }, cancellationToken).ConfigureAwait(false));
        CustomizeCommand(ref command);
        return command;
    }
}