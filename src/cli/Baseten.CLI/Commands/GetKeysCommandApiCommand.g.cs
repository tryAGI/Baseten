#nullable enable
#pragma warning disable CS0618

using System.CommandLine;

namespace Baseten.CLI.Commands;

internal static partial class GetKeysCommandApiCommand
{
    private static Option<global::Baseten.APIKeyCategory?> Type { get; } = new(
        name: @"--type")
    {
        Description = @"Filter by API key type",
    };

    private static Option<bool?> CreatedByMe { get; } = CliRuntime.CreateNullableBoolOption(
        name: @"--created-by-me",
        description: @"Return only keys created by the authenticated user");

    private static Option<string?> ServiceAccountId { get; } = new(
        name: @"--service-account-id")
    {
        Description = @"Return only this service account's keys, which are SERVICE_ACCOUNT keys.",
    };

                    private static string FormatResponse(ParseResult parseResult, global::Baseten.APIKeysV1 value, global::System.Text.Json.Serialization.JsonSerializerContext context, bool truncateLongStrings)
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

                    static partial void CustomizeResponseText(ParseResult parseResult, global::Baseten.APIKeysV1 value, ref string? text);
                    static partial void CustomizeResponseFormatHints(Dictionary<string, CliFormatHint> hints);


    static partial void CustomizeCommand(ref Command command);

    public static Command Create(string? commandName = null)
    {
        var command = new Command(commandName ?? @"get-keys", @"Lists API keys (metadata only, no plain text keys)
Returns metadata for your personal API keys and the workspace, team, and service account API keys you can manage. Organization admins also receive every member's personal API keys, each with an owner identifying the member it belongs to.");
                        command.Options.Add(Type);
                        command.Options.Add(CreatedByMe);
                        command.Options.Add(ServiceAccountId);


        command.SetAction(async (ParseResult parseResult, CancellationToken cancellationToken) =>
            await CliRuntime.RunAsync(async () =>
            {
                        var type = parseResult.GetValue(Type);
                        var createdByMe = parseResult.GetValue(CreatedByMe);
                        var serviceAccountId = parseResult.GetValue(ServiceAccountId);
                using var client = await CliRuntime.CreateClientAsync(parseResult, cancellationToken).ConfigureAwait(false);


                                var response = await client.GetKeysAsync(
                                    type: type,
                                    createdByMe: createdByMe,
                                    serviceAccountId: serviceAccountId,
                                    cancellationToken: cancellationToken).ConfigureAwait(false);


                                if (!await CliRuntime.TryWriteOutputDirectoryAsync(
                                        parseResult,
                                        response,
                                        global::Baseten.SourceGenerationContext.Default,
                                        @"Keys",
                                        cancellationToken).ConfigureAwait(false))
                                {
                                await CliRuntime.WriteResponseAsync(
                                    parseResult,
                                    response,
                                    global::Baseten.SourceGenerationContext.Default,
                                    FormatResponse,
                                    cancellationToken).ConfigureAwait(false);
                                }
            }, cancellationToken).ConfigureAwait(false));
        CustomizeCommand(ref command);
        return command;
    }
}