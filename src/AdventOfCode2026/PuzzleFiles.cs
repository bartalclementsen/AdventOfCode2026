namespace AdventOfCode2026;

/// <summary>
/// Locates a day's files in the source tree:
/// <code>
/// src/AdventOfCode2026/Days/Day01/
///     Solver.cs
///     Question.md          puzzle text (part 1 + part 2)
///     Inputs/
///         input.txt        your input
///         jakup.txt        a teammate's input (any name)
///         answers.json     known answers per input
/// </code>
/// Files are read straight from the source folder (found by walking up to the .slnx),
/// so dropping in a new input never requires a rebuild.
/// </summary>
public static class PuzzleFiles
{
    public const string MyInputName = "input";

    private const string SolutionsProjectName = "AdventOfCode2026";

    private static readonly Lazy<string> s_repositoryRoot = new(FindRepositoryRoot);

    public static string RepositoryRoot => s_repositoryRoot.Value;

    public static string SolutionsProjectDirectory => Path.Combine(RepositoryRoot, "src", SolutionsProjectName);

    public static string TestsProjectDirectory => Path.Combine(RepositoryRoot, "tests", SolutionsProjectName + ".Tests");

    public static string DayFolderName(int day)
    {
        return $"Day{day:00}";
    }

    public static string DayDirectory(int day)
    {
        return Path.Combine(SolutionsProjectDirectory, "Days", DayFolderName(day));
    }

    public static string TestsDirectory(int day)
    {
        return Path.Combine(TestsProjectDirectory, "Days", DayFolderName(day));
    }

    public static string SolverPath(int day)
    {
        return Path.Combine(DayDirectory(day), "Solver.cs");
    }

    public static string TestsPath(int day)
    {
        return Path.Combine(TestsDirectory(day), "SolverTests.cs");
    }

    public static string QuestionPath(int day)
    {
        return Path.Combine(DayDirectory(day), "Question.md");
    }

    public static string InputsDirectory(int day)
    {
        return Path.Combine(DayDirectory(day), "Inputs");
    }

    public static string InputPath(int day, string name)
    {
        return Path.Combine(InputsDirectory(day), name + ".txt");
    }

    public static string AnswersPath(int day)
    {
        return Path.Combine(InputsDirectory(day), "answers.json");
    }

    /// <summary>Days that have a folder under Days/, ascending.</summary>
    public static IReadOnlyList<int> ExistingDays()
    {
        string daysDirectory = Path.Combine(SolutionsProjectDirectory, "Days");
        if (!Directory.Exists(daysDirectory))
        {
            return [];
        }

        List<int> days = [];
        foreach (string directory in Directory.EnumerateDirectories(daysDirectory, "Day*"))
        {
            string name = Path.GetFileName(directory);
            if (int.TryParse(name.AsSpan(3), out int day) && day is >= 1 and <= Puzzle.LastPossibleDay)
            {
                days.Add(day);
            }
        }

        days.Sort();
        return days;
    }

    /// <summary>Names of all inputs for a day (file names without .txt). Your own input comes first.</summary>
    public static IReadOnlyList<string> InputNames(int day)
    {
        string directory = InputsDirectory(day);
        if (!Directory.Exists(directory))
        {
            return [];
        }

        return Directory.EnumerateFiles(directory, "*.txt")
            .Select(path => Path.GetFileNameWithoutExtension(path))
            .OrderBy(name => string.Equals(name, MyInputName, StringComparison.OrdinalIgnoreCase) ? 0 : 1)
            .ThenBy(name => name, StringComparer.OrdinalIgnoreCase)
            .ToList();
    }

    public static bool HasInput(int day, string name)
    {
        FileInfo file = new(InputPath(day, name));
        return file.Exists && file.Length > 0;
    }

    public static string[] ReadInput(int day, string name)
    {
        return ReadInputFile(InputPath(day, name));
    }

    public static string[] ReadInputFile(string path)
    {
        return Input.Lines(File.ReadAllText(path));
    }

    /// <summary>Writes an input with '\n' line endings and a trailing newline, like the site serves it.</summary>
    public static void WriteInput(int day, string name, string content)
    {
        Directory.CreateDirectory(InputsDirectory(day));
        string normalized = string.Join('\n', Input.Lines(content)) + "\n";
        File.WriteAllText(InputPath(day, name), normalized);
    }

    /// <summary>The puzzle title from the first line of Question.md ("# Day 1: Title"), if fetched.</summary>
    public static string? ReadTitle(int day)
    {
        string path = QuestionPath(day);
        if (!File.Exists(path))
        {
            return null;
        }

        string? firstLine = File.ReadLines(path).FirstOrDefault();
        return firstLine is not null && firstLine.StartsWith("# ", StringComparison.Ordinal)
            ? firstLine[2..].Trim()
            : null;
    }

    private static string FindRepositoryRoot()
    {
        foreach (string start in new[] { AppContext.BaseDirectory, Environment.CurrentDirectory })
        {
            DirectoryInfo? directory = new(start);
            while (directory is not null)
            {
                if (directory.EnumerateFiles("*.slnx").Any())
                {
                    return directory.FullName;
                }

                directory = directory.Parent;
            }
        }

        throw new InvalidOperationException(
            "Could not find the repository root (a folder containing a .slnx file) above " + AppContext.BaseDirectory);
    }
}
