#nullable enable
#pragma warning disable CS0618

using System.CommandLine;

namespace Baseten.CLI.Commands;

internal static partial class EditTeamsByTeamIdUsersByUserIdCommandApiCommand
{
    private static Argument<string> TeamId { get; } = new(
        name: @"team-id")
    {
        Description = @"This is a missing parameter that was added automatically. Please check the OpenAPI spec.",
    };

    private static Argument<string> UserId { get; } = new(
        name: @"user-id")
    {
        Description = @"This is a missing parameter that was added automatically. Please check the OpenAPI spec.",
    };

    private static Option<global::Baseten.TeamRoleV1> TeamRole { get; } = new(
        name: @"--team-role")
    {
        Description = @"Team role to give the user",
        Required = true,
    };

                    private static string FormatResponse(ParseResult parseResult, global::Baseten.TeamUserV1 value, global::System.Text.Json.Serialization.JsonSerializerContext context, bool truncateLongStrings)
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

                    static partial void CustomizeResponseText(ParseResult parseResult, global::Baseten.TeamUserV1 value, ref string? text);
                    static partial void CustomizeResponseFormatHints(Dictionary<string, CliFormatHint> hints);


    static partial void CustomizeCommand(ref Command command);

    public static Command Create(string? commandName = null)
    {
        var command = new Command(commandName ?? @"edit-teams-by-team-id-users-by-user-id", @"Changes a user's team role
Replaces the team role the user was given. Setting the team role they already have changes nothing. Returns 404 when the user wasn't given a team role; to give them one, add them to the team instead. In an organization without teams enabled, giving a user `TEAM_ADMIN` on the default team returns 409. Requires an admin of this team or an organization admin. Returns 403 if you can see the team but can't manage it, or 404 if you can't see it. Temporary; may be removed once fine-grained access control is available.");
                        command.Arguments.Add(TeamId);
                        command.Arguments.Add(UserId);
                        command.Options.Add(TeamRole);


        command.SetAction(async (ParseResult parseResult, CancellationToken cancellationToken) =>
            await CliRuntime.RunAsync(async () =>
            {
                        var teamId = parseResult.GetRequiredValue(TeamId);
                        var userId = parseResult.GetRequiredValue(UserId);
                        var teamRole = parseResult.GetRequiredValue(TeamRole);
                using var client = await CliRuntime.CreateClientAsync(parseResult, cancellationToken).ConfigureAwait(false);


                                var response = await client.EditTeamsByTeamIdUsersByUserIdAsync(
                                    teamId: teamId,
                                    userId: userId,
                                    teamRole: teamRole,
                                    cancellationToken: cancellationToken).ConfigureAwait(false);


                                if (!await CliRuntime.TryWriteOutputDirectoryAsync(
                                        parseResult,
                                        response,
                                        global::Baseten.SourceGenerationContext.Default,
                                        @"AccessRoles",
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