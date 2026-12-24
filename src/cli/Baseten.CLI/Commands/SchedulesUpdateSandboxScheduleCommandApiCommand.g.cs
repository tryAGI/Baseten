#nullable enable
#pragma warning disable CS0618

using System.CommandLine;

namespace Baseten.CLI.Commands;

internal static partial class SchedulesUpdateSandboxScheduleCommandApiCommand
{
    private static Argument<string> SandboxName { get; } = new(
        name: @"sandbox-name")
    {
        Description = @"This is a missing parameter that was added automatically. Please check the OpenAPI spec.",
    };

    private static Argument<string> ScheduleId { get; } = new(
        name: @"schedule-id")
    {
        Description = @"This is a missing parameter that was added automatically. Please check the OpenAPI spec.",
    };

    private static Option<string?> TeamId { get; } = new(
        name: @"--team-id")
    {
        Description = @"Optional team ID. Must match X-Team-Id when both are supplied. If neither selector is supplied, defaults to the caller's only accessible team. Callers with multiple accessible teams must select a team. Requests without access to any team are forbidden.",
    };

    private static Option<string?> XTeamId { get; } = new(
        name: @"--x-team-id")
    {
        Description = @"Optional team ID. Must match the team_id query parameter when both are supplied. If neither selector is supplied, defaults to the caller's only accessible team. Callers with multiple accessible teams must select a team. Requests without access to any team are forbidden.",
    };

    private static Option<global::Baseten.SandboxScheduleTypeV1?> Type { get; } = new(
        name: @"--type")
    {
        Description = @"How the schedule fires. CRON repeats on a 5-field cron expression in UTC, AT runs once at an RFC 3339 time, SLEEP runs once after a duration from now and is stored as AT.",
    };

    private static Option<string?> Value { get; } = new(
        name: @"--value")
    {
        Description = @"When the schedule fires, in the format of type.",
    };

    private static Option<int?> MaxExecutionsRetained { get; } = new(
        name: @"--max-executions-retained")
    {
        Description = @"How many past executions of this schedule are kept and listed. Once reached, recording a new run deletes the oldest. It does not limit how many times the schedule runs. Defaults to 100, which suits most schedules; raise it only to keep a longer history, up to the limit of 1000. Lowering it deletes the oldest runs beyond the new value.",
    };
    private static readonly SandboxScheduleInputV1OptionSet InputOptions = SandboxScheduleInputV1OptionSet.Create(@"input");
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

                    private static string FormatResponse(ParseResult parseResult, global::Baseten.SandboxScheduleV1 value, global::System.Text.Json.Serialization.JsonSerializerContext context, bool truncateLongStrings)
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

                    static partial void CustomizeResponseText(ParseResult parseResult, global::Baseten.SandboxScheduleV1 value, ref string? text);
                    static partial void CustomizeResponseFormatHints(Dictionary<string, CliFormatHint> hints);


    static partial void CustomizeCommand(ref Command command);

    public static Command Create(string? commandName = null)
    {
        var command = new Command(commandName ?? @"update-sandbox-schedule", @"Update a sandbox schedule
Partially update the schedule. Omitted fields remain unchanged; a supplied input replaces the previous one as a whole. An environment variable sent with the masked value read from this API keeps its stored value. Changing type requires value too.");
                        command.Arguments.Add(SandboxName);
                        command.Arguments.Add(ScheduleId);
                        command.Options.Add(TeamId);
                        command.Options.Add(XTeamId);
                        command.Options.Add(Type);
                        command.Options.Add(Value);
                        command.Options.Add(MaxExecutionsRetained);                        command.Options.Add(InputOptions.CommandOption);
                        command.Options.Add(InputOptions.NameOption);
                        command.Options.Add(InputOptions.WorkingDir);
                        command.Options.Add(InputOptions.KeepAlive);
                        command.Options.Add(InputOptions.Timeout);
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
                        var __requestBase = await CliRuntime.ReadRequestOrDefaultAsync<global::Baseten.UpdateSandboxScheduleRequestV1>(
                            parseResult,
                            Input,
                            RequestJson,
                            RequestFile,
                            global::Baseten.SourceGenerationContext.Default,
                            cancellationToken).ConfigureAwait(false);
                        var sandboxName = parseResult.GetRequiredValue(SandboxName);
                        var scheduleId = parseResult.GetRequiredValue(ScheduleId);
                        var teamId = parseResult.GetValue(TeamId);
                        var xTeamId = parseResult.GetValue(XTeamId);
                        var type = CliRuntime.WasSpecified(parseResult, Type) ? parseResult.GetValue(Type) : (__requestBase is { } __TypeBaseValue ? __TypeBaseValue.Type : default);
                        var value = CliRuntime.WasSpecified(parseResult, Value) ? parseResult.GetValue(Value) : (__requestBase is { } __ValueBaseValue ? __ValueBaseValue.Value : default);
                        var maxExecutionsRetained = CliRuntime.WasSpecified(parseResult, MaxExecutionsRetained) ? parseResult.GetValue(MaxExecutionsRetained) : (__requestBase is { } __MaxExecutionsRetainedBaseValue ? __MaxExecutionsRetainedBaseValue.MaxExecutionsRetained : default);

                        var __InputBase = __requestBase is { } __InputBaseValue ? __InputBaseValue.Input : default;                        var inputCommandOption = parseResult.GetValue(InputOptions.CommandOption);
                        var inputNameOption = CliRuntime.WasSpecified(parseResult, InputOptions.NameOption) ? parseResult.GetValue(InputOptions.NameOption) : (__InputBase is { } __InputnameBaseValue ? __InputnameBaseValue.Name : default);
                        var inputWorkingDir = CliRuntime.WasSpecified(parseResult, InputOptions.WorkingDir) ? parseResult.GetValue(InputOptions.WorkingDir) : (__InputBase is { } __InputworkingDirBaseValue ? __InputworkingDirBaseValue.WorkingDir : default);
                        var inputKeepAlive = CliRuntime.WasSpecified(parseResult, InputOptions.KeepAlive) ? parseResult.GetValue(InputOptions.KeepAlive) : (__InputBase is { } __InputkeepAliveBaseValue ? __InputkeepAliveBaseValue.KeepAlive : default);
                        var inputTimeout = CliRuntime.WasSpecified(parseResult, InputOptions.Timeout) ? parseResult.GetValue(InputOptions.Timeout) : (__InputBase is { } __InputtimeoutBaseValue ? __InputtimeoutBaseValue.Timeout : default);
                        var __InputSpecified = CliRuntime.WasSpecified(parseResult, InputOptions.CommandOption) || CliRuntime.WasSpecified(parseResult, InputOptions.NameOption) || CliRuntime.WasSpecified(parseResult, InputOptions.WorkingDir) || CliRuntime.WasSpecified(parseResult, InputOptions.KeepAlive) || CliRuntime.WasSpecified(parseResult, InputOptions.Timeout);
                        var input =
                            __InputSpecified || __InputBase is not null
                                ? new global::Baseten.SandboxScheduleInputV1
                                {
	                                Command = inputCommandOption!,
                                Name = inputNameOption,
                                WorkingDir = inputWorkingDir,
                                KeepAlive = inputKeepAlive,
                                Timeout = inputTimeout,

                                }
                                : __InputBase;
                using var client = await CliRuntime.CreateClientAsync(parseResult, cancellationToken).ConfigureAwait(false);


                                var response = await client.Schedules.UpdateSandboxScheduleAsync(
                                    sandboxName: sandboxName,
                                    scheduleId: scheduleId,
                                    teamId: teamId,
                                    xTeamId: xTeamId,
                                    type: type,
                                    value: value,
                                    maxExecutionsRetained: maxExecutionsRetained,
                                    input: input,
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