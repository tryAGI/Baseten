#nullable enable

using System.CommandLine;

namespace Baseten.CLI.Commands;

internal static partial class DrivesApiGroupCommand
{
    static partial void CustomizeCommand(ref Command command);

    public static Command Create()
    {
        var command = new Command(@"drives", @"Drives endpoint commands.");
                         command.Subcommands.Add(DrivesCreateDriveCommandApiCommand.Create());
                         command.Subcommands.Add(DrivesDeleteDriveCommandApiCommand.Create());
                         command.Subcommands.Add(DrivesGetDriveCommandApiCommand.Create());
                         command.Subcommands.Add(DrivesListDrivesCommandApiCommand.Create());
                         command.Subcommands.Add(DrivesUpdateDriveCommandApiCommand.Create());
        CustomizeCommand(ref command);
        return command;
    }
}