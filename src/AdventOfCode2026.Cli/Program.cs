using System.Text;
using AdventOfCode2026.Cli;

Console.OutputEncoding = Encoding.UTF8;

try
{
    CommandLine commandLine = CommandLine.Parse(args);
    if (commandLine.Has("help"))
    {
        return Commands.Help();
    }

    return commandLine.Command switch
    {
        "new" => await Commands.NewAsync(commandLine),
        "fetch" => await Commands.FetchAsync(commandLine),
        "run" => Commands.Run(commandLine),
        "input" => Commands.AddInput(commandLine),
        "answer" => Commands.SetAnswer(commandLine),
        "status" => Commands.Status(),
        "config" => Commands.Config(commandLine),
        "open" => Commands.Open(commandLine),
        "help" or "?" => Commands.Help(),
        _ => throw new UsageException($"Unknown command '{commandLine.Command}'."),
    };
}
catch (UsageException ex)
{
    Ui.Error(ex.Message);
    Ui.Dim("Run 'aoc help' for usage.");
    return 2;
}
