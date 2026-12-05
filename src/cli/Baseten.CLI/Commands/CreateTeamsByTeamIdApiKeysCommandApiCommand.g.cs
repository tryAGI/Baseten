#nullable enable
#pragma warning disable CS0618

using System.CommandLine;

namespace Baseten.CLI.Commands;

internal static partial class CreateTeamsByTeamIdApiKeysCommandApiCommand
{
    private static Argument<string> TeamId { get; } = new(
        name: @"team-id")
    {
        Description = @"This is a missing parameter that was added automatically. Please check the OpenAPI spec.",
    };

    private static Option<global::System.Collections.Generic.IList<string>?> ModelIds { get; } = new(
        name: @"--model-ids")
    {
        Description = @"List of model IDs to scope the API key to, only present if type is 'WORKSPACE_EXPORT_METRICS' or 'WORKSPACE_INVOKE'",
    };

    private static Option<global::System.DateTime?> ExpiresAt { get; } = new(
        name: @"--expires-at")
    {
        Description = @"Expiration time in UTC. Must be in the future. Personal keys must expire within 90 days, or sooner if your organization sets a lower limit. Team and organization keys require an expiration within your organization's limit when one is set; otherwise they may omit it or use null. Organization lifetime limits do not apply to Grid keys.",
    };
    private static readonly CreateAPIKeyRequestV1OptionSet CreateAPIKeyRequestV1OptionSetOptions = CreateAPIKeyRequestV1OptionSet.Create();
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

                    private static string FormatResponse(ParseResult parseResult, global::Baseten.APIKeyV1 value, global::System.Text.Json.Serialization.JsonSerializerContext context, bool truncateLongStrings)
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

                    static partial void CustomizeResponseText(ParseResult parseResult, global::Baseten.APIKeyV1 value, ref string? text);
                    static partial void CustomizeResponseFormatHints(Dictionary<string, CliFormatHint> hints);


    static partial void CustomizeCommand(ref Command command);

    public static Command Create(string? commandName = null)
    {
        var command = new Command(commandName ?? @"create-teams-by-team-id-api-keys", @"Creates a team API key
Creates a team API key with the provided name and type. The API key is returned in the response.");
                        command.Arguments.Add(TeamId);
                        command.Options.Add(ModelIds);
                        command.Options.Add(ExpiresAt);                        command.Options.Add(CreateAPIKeyRequestV1OptionSetOptions.NameOption);
                        command.Options.Add(CreateAPIKeyRequestV1OptionSetOptions.Type);
                        command.Options.Add(CreateAPIKeyRequestV1OptionSetOptions.TeamId);
                        command.Options.Add(CreateAPIKeyRequestV1OptionSetOptions.ServiceAccountId);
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
                        var __requestBase = await CliRuntime.ReadRequestOrDefaultAsync<global::Baseten.CreateAPIKeyRequestV1>(
                            parseResult,
                            Input,
                            RequestJson,
                            RequestFile,
                            global::Baseten.SourceGenerationContext.Default,
                            cancellationToken).ConfigureAwait(false);
                        var teamId = parseResult.GetRequiredValue(TeamId);
                        var modelIds = CliRuntime.WasSpecified(parseResult, ModelIds) ? parseResult.GetValue(ModelIds) : (__requestBase is { } __ModelIdsBaseValue ? __ModelIdsBaseValue.ModelIds : default);
                        var expiresAt = CliRuntime.WasSpecified(parseResult, ExpiresAt) ? parseResult.GetValue(ExpiresAt) : (__requestBase is { } __ExpiresAtBaseValue ? __ExpiresAtBaseValue.ExpiresAt : default);                        var name = CliRuntime.WasSpecified(parseResult, CreateAPIKeyRequestV1OptionSetOptions.NameOption) ? parseResult.GetValue(CreateAPIKeyRequestV1OptionSetOptions.NameOption) : (__requestBase is { } __NameBaseValue ? __NameBaseValue.Name : default);
                        var type = parseResult.GetRequiredValue(CreateAPIKeyRequestV1OptionSetOptions.Type);
                        var requestTeamId = CliRuntime.WasSpecified(parseResult, CreateAPIKeyRequestV1OptionSetOptions.TeamId) ? parseResult.GetValue(CreateAPIKeyRequestV1OptionSetOptions.TeamId) : (__requestBase is { } __RequestTeamIdBaseValue ? __RequestTeamIdBaseValue.TeamId : default);
                        var serviceAccountId = CliRuntime.WasSpecified(parseResult, CreateAPIKeyRequestV1OptionSetOptions.ServiceAccountId) ? parseResult.GetValue(CreateAPIKeyRequestV1OptionSetOptions.ServiceAccountId) : (__requestBase is { } __ServiceAccountIdBaseValue ? __ServiceAccountIdBaseValue.ServiceAccountId : default);
                using var client = await CliRuntime.CreateClientAsync(parseResult, cancellationToken).ConfigureAwait(false);


                                var response = await client.CreateTeamsByTeamIdApiKeysAsync(
                                    teamId: teamId,
                                    modelIds: modelIds,
                                    expiresAt: expiresAt,
                                    name: name,
                                    type: type,
                                    requestTeamId: requestTeamId,
                                    serviceAccountId: serviceAccountId,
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