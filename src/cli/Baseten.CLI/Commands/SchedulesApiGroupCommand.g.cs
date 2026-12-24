#nullable enable

using System.CommandLine;

namespace Baseten.CLI.Commands;

internal static partial class SchedulesApiGroupCommand
{
    static partial void CustomizeCommand(ref Command command);

    public static Command Create()
    {
        var command = new Command(@"schedules", @"Schedules endpoint commands.");
                         command.Subcommands.Add(SchedulesCreateSandboxScheduleCommandApiCommand.Create());
                         command.Subcommands.Add(SchedulesDeleteSandboxScheduleCommandApiCommand.Create());
                         command.Subcommands.Add(SchedulesGetSandboxScheduleCommandApiCommand.Create());
                         command.Subcommands.Add(SchedulesListSandboxScheduleExecutionsCommandApiCommand.Create());
                         command.Subcommands.Add(SchedulesListSandboxSchedulesCommandApiCommand.Create());
                         command.Subcommands.Add(SchedulesUpdateSandboxScheduleCommandApiCommand.Create());
        CustomizeCommand(ref command);
        return command;
    }
}