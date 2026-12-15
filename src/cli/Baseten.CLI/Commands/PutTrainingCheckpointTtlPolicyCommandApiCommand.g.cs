#nullable enable
#pragma warning disable CS0618

using System.CommandLine;

namespace Baseten.CLI.Commands;

internal static partial class PutTrainingCheckpointTtlPolicyCommandApiCommand
{
    private static Option<int?> DefaultTtlSeconds { get; } = new(
        name: @"--default-ttl-seconds")
    {
        Description = @"Seconds from when a training job or Loops checkpoint is saved without a TTL until it expires and is deleted, from 3600 (1 hour) to 315360000 (10 years). Null means such checkpoints get `max_ttl_seconds`, or never expire when that's null too.",
    };

    private static Option<int?> MaxTtlSeconds { get; } = new(
        name: @"--max-ttl-seconds")
    {
        Description = @"Longest TTL in seconds a training job or Loops checkpoint can be given, from 3600 (1 hour) to 315360000 (10 years), and no shorter than `default_ttl_seconds`. While set, a longer TTL or no TTL is refused. Null means no limit.",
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

                    private static string FormatResponse(ParseResult parseResult, global::Baseten.TrainingCheckpointTtlPolicyV1 value, global::System.Text.Json.Serialization.JsonSerializerContext context, bool truncateLongStrings)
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

                    static partial void CustomizeResponseText(ParseResult parseResult, global::Baseten.TrainingCheckpointTtlPolicyV1 value, ref string? text);
                    static partial void CustomizeResponseFormatHints(Dictionary<string, CliFormatHint> hints);


    static partial void CustomizeCommand(ref Command command);

    public static Command Create(string? commandName = null)
    {
        var command = new Command(commandName ?? @"put-training-checkpoint-ttl-policy", @"Sets the organization's checkpoint TTL policy
Sets the TTL that new training job and Loops checkpoints get when they're saved without one, and the longest TTL they can be given. Existing checkpoints keep their expiry. Only organization admins can call it.");
                        command.Options.Add(DefaultTtlSeconds);
                        command.Options.Add(MaxTtlSeconds);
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
                        var __requestBase = await CliRuntime.ReadRequestOrDefaultAsync<global::Baseten.SetTrainingCheckpointTtlPolicyRequestV1>(
                            parseResult,
                            Input,
                            RequestJson,
                            RequestFile,
                            global::Baseten.SourceGenerationContext.Default,
                            cancellationToken).ConfigureAwait(false);
                        var defaultTtlSeconds = CliRuntime.WasSpecified(parseResult, DefaultTtlSeconds) ? parseResult.GetValue(DefaultTtlSeconds) : (__requestBase is { } __DefaultTtlSecondsBaseValue ? __DefaultTtlSecondsBaseValue.DefaultTtlSeconds : default);
                        var maxTtlSeconds = CliRuntime.WasSpecified(parseResult, MaxTtlSeconds) ? parseResult.GetValue(MaxTtlSeconds) : (__requestBase is { } __MaxTtlSecondsBaseValue ? __MaxTtlSecondsBaseValue.MaxTtlSeconds : default);
                using var client = await CliRuntime.CreateClientAsync(parseResult, cancellationToken).ConfigureAwait(false);


                                var response = await client.PutTrainingCheckpointTtlPolicyAsync(
                                    defaultTtlSeconds: defaultTtlSeconds,
                                    maxTtlSeconds: maxTtlSeconds,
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