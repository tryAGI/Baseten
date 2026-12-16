#nullable enable
#pragma warning disable CS0618

using System.CommandLine;

namespace Baseten.CLI.Commands;

internal static partial class DeleteAccessRolesByRoleIdCommandApiCommand
{
    private static Argument<string> RoleId { get; } = new(
        name: @"role-id")
    {
        Description = @"This is a missing parameter that was added automatically. Please check the OpenAPI spec.",
    };

    private static Option<string?> ReplaceWithRoleId { get; } = new(
        name: @"--replace-with-role-id")
    {
        Description = @"ID of a role of the same kind that takes over the role's assignments, with the same subjects and scopes. It can't be an admin role, and a team role must be available in every team the role is assigned in. Omit to delete the assignments with the role.",
    };

                    private static string FormatResponse(ParseResult parseResult, global::Baseten.AccessRoleTombstoneV1 value, global::System.Text.Json.Serialization.JsonSerializerContext context, bool truncateLongStrings)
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

                    static partial void CustomizeResponseText(ParseResult parseResult, global::Baseten.AccessRoleTombstoneV1 value, ref string? text);
                    static partial void CustomizeResponseFormatHints(Dictionary<string, CliFormatHint> hints);


    static partial void CustomizeCommand(ref Command command);

    public static Command Create(string? commandName = null)
    {
        var command = new Command(commandName ?? @"delete-access-roles-by-role-id", @"Deletes a custom role
Needs `access.role.delete` where the role applies; for a team's role, for the organization unless it lets team admins manage roles. The role's assignments are deleted with it unless you pass `replace_with_role_id`, which moves every assignment to that role in the same request, or changes nothing if one can't move: a replacement that grants nothing on an assignment's resources returns 400 with reason `ROLE_GRANTS_NOTHING_ON_RESOURCES`. Built-in roles return 400.");
                        command.Arguments.Add(RoleId);
                        command.Options.Add(ReplaceWithRoleId);


        command.SetAction(async (ParseResult parseResult, CancellationToken cancellationToken) =>
            await CliRuntime.RunAsync(async () =>
            {
                        var roleId = parseResult.GetRequiredValue(RoleId);
                        var replaceWithRoleId = parseResult.GetValue(ReplaceWithRoleId);
                using var client = await CliRuntime.CreateClientAsync(parseResult, cancellationToken).ConfigureAwait(false);


                                var response = await client.DeleteAccessRolesByRoleIdAsync(
                                    roleId: roleId,
                                    replaceWithRoleId: replaceWithRoleId,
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