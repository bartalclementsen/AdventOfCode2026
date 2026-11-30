namespace AdventOfCode2026.Cli;

internal sealed class UsageException(string message) : Exception(message);

/// <summary>Tiny argument parser: <c>aoc &lt;command&gt; [args...] [--option value] [--flag]</c>.</summary>
internal sealed class CommandLine
{
    private static readonly HashSet<string> s_flags = new(StringComparer.OrdinalIgnoreCase)
    {
        "stdin", "wait", "open", "force", "help",
    };

    private static readonly Dictionary<string, string> s_aliases = new(StringComparer.OrdinalIgnoreCase)
    {
        ["p"] = "part",
        ["i"] = "input",
        ["f"] = "file",
        ["w"] = "wait",
        ["o"] = "open",
        ["h"] = "help",
    };

    private readonly Dictionary<string, string?> _options;

    private CommandLine(string command, List<string> arguments, Dictionary<string, string?> options)
    {
        Command = command;
        Arguments = arguments;
        _options = options;
    }

    public string Command { get; }

    /// <summary>Positional arguments after the command.</summary>
    public IReadOnlyList<string> Arguments { get; }

    public static CommandLine Parse(string[] args)
    {
        List<string> positional = [];
        Dictionary<string, string?> options = new(StringComparer.OrdinalIgnoreCase);

        for (int i = 0; i < args.Length; i++)
        {
            string arg = args[i];
            bool isOption = arg.StartsWith("--", StringComparison.Ordinal)
                || (arg.Length == 2 && arg[0] == '-' && char.IsLetter(arg[1]));

            if (!isOption)
            {
                positional.Add(arg);
                continue;
            }

            string key = arg.TrimStart('-');
            string? value = null;

            int equals = key.IndexOf('=', StringComparison.Ordinal);
            if (equals >= 0)
            {
                value = key[(equals + 1)..];
                key = key[..equals];
            }

            if (s_aliases.TryGetValue(key, out string? fullName))
            {
                key = fullName;
            }

            if (value is null && !s_flags.Contains(key))
            {
                if (i + 1 >= args.Length)
                {
                    throw new UsageException($"Option --{key} needs a value.");
                }

                value = args[++i];
            }

            options[key] = value;
        }

        string command = positional.Count > 0 ? positional[0].ToLowerInvariant() : "help";
        List<string> arguments = positional.Skip(1).ToList();
        return new(command, arguments, options);
    }

    public bool Has(string option)
    {
        return _options.ContainsKey(option);
    }

    public string? Get(string option)
    {
        return _options.TryGetValue(option, out string? value) ? value : null;
    }

    public string? Arg(int index)
    {
        return index < Arguments.Count ? Arguments[index] : null;
    }
}
