#nullable enable

using System.CommandLine;

namespace Baseten.CLI.Commands;

internal sealed record CreateAPIKeyRequestV1OptionSet(
    Option<string?> NameOption,
                     Option<global::Baseten.APIKeyCategory> Type,
                     Option<string?> TeamId,
                     Option<string?> ServiceAccountId)
{
    public static CreateAPIKeyRequestV1OptionSet Create(string? prefix = null)
    {
        var normalizedPrefix = string.IsNullOrWhiteSpace(prefix)
            ? string.Empty
            : prefix.Trim().Trim('-') + "-";
        return new CreateAPIKeyRequestV1OptionSet(
                        NameOption: new Option<string?>($"--{normalizedPrefix}name")
                {
                    Description = @"Optional name for the API key",
                },
                Type: new Option<global::Baseten.APIKeyCategory>($"--{normalizedPrefix}type")
                {
                    Description = @"Type of the API key.",
                    Required = true,
                },
                TeamId: new Option<string?>($"--{normalizedPrefix}team-id")
                {
                    Description = @"Team ID for a team-scoped key. When omitted, uses the team in the URL if present, otherwise your organization's default team. Must match the URL team when both are provided. Not supported for PERSONAL, WORKSPACE_MANAGE_API_KEYS, or SERVICE_ACCOUNT keys.",
                },
                ServiceAccountId: new Option<string?>($"--{normalizedPrefix}service-account-id")
                {
                    Description = @"ID of the service account the key acts as. Required for SERVICE_ACCOUNT keys and not allowed for other types. The key has no access of its own: it has the service account's.",
                }
        );
    }
}