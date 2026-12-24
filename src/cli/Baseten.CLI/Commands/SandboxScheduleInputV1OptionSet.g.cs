#nullable enable

using System.CommandLine;

namespace Baseten.CLI.Commands;

internal sealed record SandboxScheduleInputV1OptionSet(
    Option<string> CommandOption,
                     Option<string?> NameOption,
                     Option<string?> WorkingDir,
                     Option<bool?> KeepAlive,
                     Option<int?> Timeout)
{
    public static SandboxScheduleInputV1OptionSet Create(string? prefix = null)
    {
        var normalizedPrefix = string.IsNullOrWhiteSpace(prefix)
            ? string.Empty
            : prefix.Trim().Trim('-') + "-";
        return new SandboxScheduleInputV1OptionSet(
                        CommandOption: new Option<string>($"--{normalizedPrefix}command")
                {
                    Description = @"Shell command to run.",
                    Required = true,
                },
                NameOption: new Option<string?>($"--{normalizedPrefix}name")
                {
                    Description = @"Name of the process each run starts, suffixed with the run's id. Defaults to the schedule's id.",
                },
                WorkingDir: new Option<string?>($"--{normalizedPrefix}working-dir")
                {
                    Description = @"Working directory of the command.",
                },
                KeepAlive: CliRuntime.CreateNullableBoolOption(name: $"--{normalizedPrefix}keep-alive", description: @"Keep the sandbox from going on standby while the process runs. Defaults to true."),
                Timeout: new Option<int?>($"--{normalizedPrefix}timeout")
                {
                    Description = @"Process timeout in seconds. Defaults to 600; 0 means no timeout.",
                }
        );
    }
}