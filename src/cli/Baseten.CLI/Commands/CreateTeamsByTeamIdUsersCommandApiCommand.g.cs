#nullable enable
#pragma warning disable CS0618

using System.CommandLine;

namespace Baseten.CLI.Commands;

internal static partial class CreateTeamsByTeamIdUsersCommandApiCommand
{
    private static Argument<string> TeamId { get; } = new(
        name: @"team-id")
    {
        Description = @"This is a missing parameter that was added automatically. Please check the OpenAPI spec.",
    };

    private static Option<string> UserId { get; } = new(
        name: @"--user-id")
    {
        Description = @"ID of the user to add, from `GET /v1/users`",
        Required = true,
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
        var command = new Command(commandName ?? @"create-teams-by-team-id-users", @"Adds a user to a team
Gives the user a team role. Returns 409 when the user already has a team role on the team; to change it, update their team role instead. Organization admins have access to every team and can't be given a team role. In an organization without teams enabled, giving a user `TEAM_ADMIN` on the default team returns 409. Requires an admin of this team or an organization admin. Returns 403 if you can see the team but can't manage it, or 404 if you can't see it. Temporary; may be removed once fine-grained access control is available.");
                        command.Arguments.Add(TeamId);
                        command.Options.Add(UserId);
                        command.Options.Add(TeamRole);


        command.SetAction(async (ParseResult parseResult, CancellationToken cancellationToken) =>
            await CliRuntime.RunAsync(async () =>
            {
                        var teamId = parseResult.GetRequiredValue(TeamId);
                        var userId = parseResult.GetRequiredValue(UserId);
                        var teamRole = parseResult.GetRequiredValue(TeamRole);
                using var client = await CliRuntime.CreateClientAsync(parseResult, cancellationToken).ConfigureAwait(false);


                                var response = await client.CreateTeamsByTeamIdUsersAsync(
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