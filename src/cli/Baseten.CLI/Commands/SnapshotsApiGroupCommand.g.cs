#nullable enable

using System.CommandLine;

namespace Baseten.CLI.Commands;

internal static partial class SnapshotsApiGroupCommand
{
    static partial void CustomizeCommand(ref Command command);

    public static Command Create()
    {
        var command = new Command(@"snapshots", @"Snapshots endpoint commands.");
                         command.Subcommands.Add(SnapshotsCreateSandboxInstanceSnapshotCommandApiCommand.Create());
                         command.Subcommands.Add(SnapshotsDeleteSandboxInstanceSnapshotCommandApiCommand.Create());
                         command.Subcommands.Add(SnapshotsDeleteSandboxSnapshotCommandApiCommand.Create());
                         command.Subcommands.Add(SnapshotsForkSandboxSnapshotCommandApiCommand.Create());
                         command.Subcommands.Add(SnapshotsGetSandboxSnapshotCommandApiCommand.Create());
                         command.Subcommands.Add(SnapshotsListSandboxInstanceSnapshotsCommandApiCommand.Create());
                         command.Subcommands.Add(SnapshotsListSandboxSnapshotsCommandApiCommand.Create());
                         command.Subcommands.Add(SnapshotsRestoreSandboxInstanceSnapshotCommandApiCommand.Create());
        CustomizeCommand(ref command);
        return command;
    }
}