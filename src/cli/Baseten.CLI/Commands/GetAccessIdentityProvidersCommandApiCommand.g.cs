#nullable enable
#pragma warning disable CS0618

using System.CommandLine;

namespace Baseten.CLI.Commands;

internal static partial class GetAccessIdentityProvidersCommandApiCommand
{
    private static Option<string?> Cursor { get; } = new(
        name: @"--cursor")
    {
        Description = @"Opaque cursor returned by a previous page. Omit to fetch the first page.",
    };

    private static Option<int?> Limit { get; } = new(
        name: @"--limit")
    {
        Description = @"Maximum number of items to return.",
    };

    private static Option<string?> NameOption { get; } = new(
        name: @"--name")
    {
        Description = @"Only the provider with this name, ignoring case",
    };

    private static Option<global::Baseten.PredefinedIdentityProviderKindV1?> PredefinedKind { get; } = new(
        name: @"--predefined-kind")
    {
        Description = @"Only this predefined provider's issuers",
    };

    private static Option<global::Baseten.IdentityProviderTypeV1?> Type { get; } = new(
        name: @"--type")
    {
        Description = @"Only predefined or only custom providers",
    };

                    private static string FormatResponse(ParseResult parseResult, global::Baseten.IdentityProvidersV1 value, global::System.Text.Json.Serialization.JsonSerializerContext context, bool truncateLongStrings)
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

                    static partial void CustomizeResponseText(ParseResult parseResult, global::Baseten.IdentityProvidersV1 value, ref string? text);
                    static partial void CustomizeResponseFormatHints(Dictionary<string, CliFormatHint> hints);


    static partial void CustomizeCommand(ref Command command);

    public static Command Create(string? commandName = null)
    {
        var command = new Command(commandName ?? @"get-access-identity-providers", @"Lists identity providers
Organization admins, team admins, and API Key Managers can list all identity providers in the organization.");
                        command.Options.Add(Cursor);
                        command.Options.Add(Limit);
                        command.Options.Add(NameOption);
                        command.Options.Add(PredefinedKind);
                        command.Options.Add(Type);


        command.SetAction(async (ParseResult parseResult, CancellationToken cancellationToken) =>
            await CliRuntime.RunAsync(async () =>
            {
                        var cursor = parseResult.GetValue(Cursor);
                        var limit = parseResult.GetValue(Limit);
                        var name = parseResult.GetValue(NameOption);
                        var predefinedKind = parseResult.GetValue(PredefinedKind);
                        var type = parseResult.GetValue(Type);
                using var client = await CliRuntime.CreateClientAsync(parseResult, cancellationToken).ConfigureAwait(false);


                                var response = await client.GetAccessIdentityProvidersAsync(
                                    cursor: cursor,
                                    limit: limit,
                                    name: name,
                                    predefinedKind: predefinedKind,
                                    type: type,
                                    cancellationToken: cancellationToken).ConfigureAwait(false);


                                if (!await CliRuntime.TryWriteOutputDirectoryAsync(
                                        parseResult,
                                        response,
                                        global::Baseten.SourceGenerationContext.Default,
                                        @"Items",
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