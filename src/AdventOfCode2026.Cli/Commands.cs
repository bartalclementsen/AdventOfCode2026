using System.Diagnostics;
using System.Globalization;
using AdventOfCode2026.Site;

namespace AdventOfCode2026.Cli;

internal static class Commands
{
    private const int NameWidth = 12;
    private const int AnswerWidth = 20;

    public static int Help()
    {
        Ui.Header($"Advent of Code {Puzzle.Year}");
        Ui.WriteLine("""

            Usage: aoc <command> [arguments] [options]

              new [day] [--wait] [--open]   Start a day: Solver.cs, SolverTests.cs, Question.md and your input.
                                            Day defaults to today. --wait counts down to the unlock, then fetches.
              fetch [day] [--wait]          (Re)download the puzzle text - run it again after part 1 to get part 2.
                                            Also records your accepted answers and downloads your input (once).
              run [day|all] [-p 1|2]        Run the solver on all inputs for the day and check known answers.
                  [-i name]                   ...only the named input (e.g. -i jakup)
                  [-f path]                   ...an input file from anywhere (e.g. a teammate's download)
                  [--stdin]                   ...input piped in:  Get-Clipboard | aoc run 5 --stdin
              input <day> <name> [path]     Save a teammate's input as Inputs/<name>.txt (file or stdin) and run it.
              answer <day> <name> <part> <value>
                                            Record a known answer for an input (e.g. a teammate's accepted answer).
              status                        Overview of all days, stars and inputs.
              open [day]                    Open the puzzle page in your browser.
              config [session|contact <value>]
                                            Show or set your settings (stored outside the repo).

            Days default to the latest day you have started (or today for 'new').
            """);
        return 0;
    }

    public static async Task<int> NewAsync(CommandLine commandLine)
    {
        int day = ResolveDay(commandLine.Arg(0), preferToday: true);
        Ui.Header($"Day {day:00}");

        PuzzlePage? page = await FetchDayAsync(day, commandLine.Has("wait"));

        Directory.CreateDirectory(PuzzleFiles.InputsDirectory(day));
        CreateIfMissing(PuzzleFiles.SolverPath(day), Templates.Solver(day));
        CreateIfMissing(PuzzleFiles.TestsPath(day), Templates.Tests(day, page?.FirstExample));
        CreateIfMissing(PuzzleFiles.QuestionPath(day), Templates.QuestionPlaceholder(day));
        CreateIfMissing(PuzzleFiles.InputPath(day, PuzzleFiles.MyInputName), string.Empty);

        Ui.WriteLine();
        Ui.WriteLine($"Write your example tests in {Ui.Relative(PuzzleFiles.TestsPath(day))}, then:  aoc run {day}");

        if (commandLine.Has("open"))
        {
            OpenBrowser(Puzzle.PuzzleUri(day));
        }

        return 0;
    }

    public static async Task<int> FetchAsync(CommandLine commandLine)
    {
        int day = ResolveDay(commandLine.Arg(0), preferToday: false);
        Ui.Header($"Day {day:00}");
        PuzzlePage? page = await FetchDayAsync(day, commandLine.Has("wait"));
        return page is null ? 1 : 0;
    }

    public static int Run(CommandLine commandLine)
    {
        string? dayArgument = commandLine.Arg(0);
        List<int> days = string.Equals(dayArgument, "all", StringComparison.OrdinalIgnoreCase)
            ? Puzzle.SolverTypes.Keys.Order().ToList()
            : new List<int> { ResolveDay(dayArgument, preferToday: false) };

        int[] parts = commandLine.Get("part") switch
        {
            null => new[] { 1, 2 },
            "1" => new[] { 1 },
            "2" => new[] { 2 },
            string other => throw new UsageException($"--part must be 1 or 2, not '{other}'."),
        };

        bool allGood = true;
        foreach (int day in days)
        {
            List<NamedInput> inputs = SelectInputs(day, commandLine);
            allGood &= RunDay(day, parts, inputs);
        }

        return allGood ? 0 : 1;
    }

    public static int AddInput(CommandLine commandLine)
    {
        int day = ParseDay(commandLine.Arg(0) ?? throw new UsageException("Usage: aoc input <day> <name> [path]"));
        string name = commandLine.Arg(1) ?? throw new UsageException("Usage: aoc input <day> <name> [path]");
        ValidateInputName(name);

        string content;
        string? path = commandLine.Arg(2) ?? commandLine.Get("file");
        if (path is not null)
        {
            content = File.ReadAllText(path);
        }
        else if (Console.IsInputRedirected)
        {
            content = Console.In.ReadToEnd();
        }
        else
        {
            throw new UsageException("Give a file path, or pipe the input in (e.g. Get-Clipboard | aoc input 5 jakup).");
        }

        if (string.IsNullOrWhiteSpace(content))
        {
            throw new UsageException("The input is empty.");
        }

        if (PuzzleFiles.HasInput(day, name) && !commandLine.Has("force"))
        {
            throw new UsageException($"{Ui.Relative(PuzzleFiles.InputPath(day, name))} already exists. Use --force to replace it.");
        }

        PuzzleFiles.WriteInput(day, name, content);
        Ui.Success($"Saved {Ui.Relative(PuzzleFiles.InputPath(day, name))}");
        Ui.WriteLine();

        return RunDay(day, [1, 2], [NamedInput.FromStore(day, name)]) ? 0 : 1;
    }

    public static int SetAnswer(CommandLine commandLine)
    {
        const string usage = "Usage: aoc answer <day> <name> <part> <value>";
        int day = ParseDay(commandLine.Arg(0) ?? throw new UsageException(usage));
        string name = commandLine.Arg(1) ?? throw new UsageException(usage);
        string partText = commandLine.Arg(2) ?? throw new UsageException(usage);
        string value = commandLine.Arg(3) ?? throw new UsageException(usage);

        if (partText is not ("1" or "2"))
        {
            throw new UsageException("Part must be 1 or 2.");
        }

        ValidateInputName(name);
        AnswerBook book = AnswerBook.Load(day);
        book.Set(name, int.Parse(partText, CultureInfo.InvariantCulture), value);
        book.Save();
        Ui.Success($"Day {day} '{name}' part {partText} = {value}");
        return 0;
    }

    public static int Status()
    {
        IReadOnlyList<int> days = PuzzleFiles.ExistingDays();
        if (days.Count == 0)
        {
            Ui.WriteLine("No days yet. Start one with:  aoc new");
            return 0;
        }

        int stars = 0;
        foreach (int day in days)
        {
            AnswerBook book = AnswerBook.Load(day);
            bool part1 = book.Get(PuzzleFiles.MyInputName, 1) is not null;
            bool part2 = book.Get(PuzzleFiles.MyInputName, 2) is not null;
            stars += (part1 ? 1 : 0) + (part2 ? 1 : 0);

            Ui.Write($"Day {day:00}  ");
            Ui.Write(part1 ? "*" : ".", part1 ? ConsoleColor.Yellow : ConsoleColor.DarkGray);
            Ui.Write(part2 ? "*" : ".", part2 ? ConsoleColor.Yellow : ConsoleColor.DarkGray);
            Ui.Write($"  {PuzzleFiles.ReadTitle(day) ?? "(no title)",-40}");

            List<string> others = PuzzleFiles.InputNames(day)
                .Where(name => !string.Equals(name, PuzzleFiles.MyInputName, StringComparison.OrdinalIgnoreCase))
                .ToList();
            Ui.WriteLine(others.Count == 0 ? string.Empty : $"  + {string.Join(", ", others)}", ConsoleColor.DarkGray);
        }

        Ui.WriteLine();
        Ui.WriteLine($"{stars} star(s)", ConsoleColor.Yellow);
        return 0;
    }

    public static int Config(CommandLine commandLine)
    {
        Settings settings = Settings.Load();
        string? key = commandLine.Arg(0)?.ToLowerInvariant();
        string? value = commandLine.Arg(1);

        if (key is null)
        {
            Ui.WriteLine($"Settings file: {Settings.FilePath}");
            string? session = settings.EffectiveSession;
            Ui.WriteLine($"session: {(session is null ? "(not set)" : Mask(session))}");
            Ui.WriteLine($"contact: {settings.EffectiveContact ?? "(not set)"}");
            Ui.Dim($"User-Agent: {settings.UserAgent}");
            return 0;
        }

        if (value is null)
        {
            throw new UsageException($"Usage: aoc config {key} <value>");
        }

        switch (key)
        {
            case "session":
                settings.Session = value.Trim();
                break;
            case "contact":
                settings.Contact = value.Trim();
                break;
            default:
                throw new UsageException($"Unknown setting '{key}'. Use 'session' or 'contact'.");
        }

        settings.Save();
        Ui.Success($"Saved {key} to {Settings.FilePath}");
        return 0;
    }

    public static int Open(CommandLine commandLine)
    {
        int day = ResolveDay(commandLine.Arg(0), preferToday: true);
        OpenBrowser(Puzzle.PuzzleUri(day));
        return 0;
    }

    private static async Task<PuzzlePage?> FetchDayAsync(int day, bool wait)
    {
        if (!Puzzle.IsUnlocked(day, DateTimeOffset.Now))
        {
            DateTimeOffset unlock = Puzzle.UnlockTime(day);
            if (!wait)
            {
                Ui.Warn($"Day {day} unlocks {unlock.ToLocalTime():yyyy-MM-dd HH:mm} local time (in {Ui.Countdown(unlock - DateTimeOffset.Now)}).");
                Ui.Dim($"Use --wait to wait for it, or run 'aoc fetch {day}' later.");
                return null;
            }

            await WaitForUnlockAsync(unlock);
        }

        Settings settings = Settings.Load();
        if (settings.EffectiveContact is null)
        {
            Ui.Dim("Tip: set your contact info for the User-Agent the site asks for:  aoc config contact you@example.com");
        }

        using AocClient client = new(settings.EffectiveSession, settings.UserAgent);

        PuzzlePage page;
        try
        {
            page = await client.GetPuzzleAsync(day);
        }
        catch (Exception ex) when (ex is HttpRequestException or AocRequestException or InvalidDataException or TaskCanceledException)
        {
            Ui.Error($"Could not fetch the puzzle: {ex.Message}");
            return null;
        }

        Directory.CreateDirectory(PuzzleFiles.DayDirectory(day));
        await File.WriteAllTextAsync(PuzzleFiles.QuestionPath(day), page.ToMarkdown().ReplaceLineEndings("\r\n"));
        Ui.Success($"Question:  {Ui.Relative(PuzzleFiles.QuestionPath(day))}  ({page.Title}, {(page.HasPartTwo ? "part 1 + 2" : "part 1")})");

        if (page.AcceptedAnswers.Count > 0)
        {
            AnswerBook book = AnswerBook.Load(day);
            bool changed = false;
            for (int i = 0; i < page.AcceptedAnswers.Count && i < 2; i++)
            {
                changed |= book.Set(PuzzleFiles.MyInputName, i + 1, page.AcceptedAnswers[i]);
            }

            if (changed)
            {
                book.Save();
            }

            Ui.Success($"Answers:   {string.Join(", ", page.AcceptedAnswers)}  (recorded in {Ui.Relative(PuzzleFiles.AnswersPath(day))})");
        }

        // 'aoc new' before the unlock leaves a placeholder example; fill it in if the test file is untouched.
        string testsPath = PuzzleFiles.TestsPath(day);
        if (page.FirstExample is not null
            && File.Exists(testsPath)
            && await File.ReadAllTextAsync(testsPath) == Templates.Tests(day, example: null))
        {
            await File.WriteAllTextAsync(testsPath, Templates.Tests(day, page.FirstExample));
            Ui.Success($"Example:   filled into {Ui.Relative(testsPath)}");
        }

        if (PuzzleFiles.HasInput(day, PuzzleFiles.MyInputName))
        {
            Ui.Dim("Input:     already downloaded");
        }
        else if (!client.HasSession)
        {
            Ui.Warn("Input:     no session cookie configured. Run 'aoc config session <cookie>' (see README),");
            Ui.Warn($"           or paste your input into {Ui.Relative(PuzzleFiles.InputPath(day, PuzzleFiles.MyInputName))}");
        }
        else
        {
            try
            {
                string input = await client.GetInputAsync(day);
                PuzzleFiles.WriteInput(day, PuzzleFiles.MyInputName, input);
                Ui.Success($"Input:     {Ui.Relative(PuzzleFiles.InputPath(day, PuzzleFiles.MyInputName))}  ({Input.Lines(input).Length} lines)");
            }
            catch (Exception ex) when (ex is HttpRequestException or AocRequestException or TaskCanceledException)
            {
                Ui.Error($"Could not download your input: {ex.Message}");
            }
        }

        return page;
    }

    private static async Task WaitForUnlockAsync(DateTimeOffset unlock)
    {
        // A couple of seconds of margin so we never ask before the puzzle is actually there.
        DateTimeOffset target = unlock.AddSeconds(2);
        while (true)
        {
            TimeSpan remaining = target - DateTimeOffset.Now;
            if (remaining <= TimeSpan.Zero)
            {
                break;
            }

            Console.Write($"\rUnlocks in {Ui.Countdown(remaining)}   ");
            await Task.Delay(TimeSpan.FromMilliseconds(Math.Min(1000, remaining.TotalMilliseconds)));
        }

        Console.WriteLine("\rUnlocked!                    ");
    }

    private static bool RunDay(int day, int[] parts, List<NamedInput> inputs)
    {
        SolverBase? solver = Puzzle.CreateSolver(day);
        if (solver is null)
        {
            Ui.Error($"Day {day:00}: no solver found. Start the day with:  aoc new {day}");
            return false;
        }

        Ui.Header($"Day {day:00}: {PuzzleFiles.ReadTitle(day) ?? "?"}");
        if (inputs.Count == 0)
        {
            Ui.Warn($"  No inputs yet. Run 'aoc fetch {day}' or paste into {Ui.Relative(PuzzleFiles.InputPath(day, PuzzleFiles.MyInputName))}");
            return true;
        }

        AnswerBook book = AnswerBook.Load(day);
        bool allGood = true;

        foreach (NamedInput input in inputs)
        {
            string[] lines = input.Load();
            foreach (int part in parts)
            {
                string label = part == parts[0] ? input.Name : string.Empty;
                Ui.Write($"  {Truncate(label, NameWidth),-NameWidth} part {part}  ");

                string? answer = null;
                string? error = null;
                long start = Stopwatch.GetTimestamp();
                try
                {
                    answer = solver.Solve(part, lines).ToString();
                }
                catch (NotImplementedException)
                {
                    error = "not implemented";
                }
                catch (Exception ex)
                {
                    error = $"{ex.GetType().Name}: {ex.Message}";
                }

                TimeSpan elapsed = Stopwatch.GetElapsedTime(start);

                if (answer is null)
                {
                    Ui.WriteLine(error ?? "no answer", error == "not implemented" ? ConsoleColor.DarkGray : ConsoleColor.Red);
                    allGood &= error == "not implemented";
                    continue;
                }

                string? expected = input.IsStored ? book.Get(input.Name, part) : null;
                Ui.Write($"{answer,-AnswerWidth} ", ConsoleColor.White);

                if (expected is null)
                {
                    Ui.Write("?  unknown  ", ConsoleColor.Yellow);
                }
                else if (expected == answer)
                {
                    Ui.Write("✓  correct  ", ConsoleColor.Green);
                }
                else
                {
                    Ui.Write($"✗  expected {expected}  ", ConsoleColor.Red);
                    allGood = false;
                }

                Ui.WriteLine(Ui.Duration(elapsed), ConsoleColor.DarkGray);
            }
        }

        return allGood;
    }

    private static List<NamedInput> SelectInputs(int day, CommandLine commandLine)
    {
        if (commandLine.Get("file") is { } path)
        {
            return [NamedInput.FromFile(path)];
        }

        if (commandLine.Has("stdin"))
        {
            string content = Console.In.ReadToEnd();
            return [new NamedInput("stdin", IsStored: false, () => Input.Lines(content))];
        }

        if (commandLine.Get("input") is { } name)
        {
            if (!PuzzleFiles.HasInput(day, name))
            {
                throw new UsageException($"No input named '{name}' for day {day} ({Ui.Relative(PuzzleFiles.InputPath(day, name))}).");
            }

            return [NamedInput.FromStore(day, name)];
        }

        return PuzzleFiles.InputNames(day)
            .Where(inputName => PuzzleFiles.HasInput(day, inputName))
            .Select(inputName => NamedInput.FromStore(day, inputName))
            .ToList();
    }

    private static int ResolveDay(string? argument, bool preferToday)
    {
        if (argument is not null)
        {
            return ParseDay(argument);
        }

        DateTimeOffset now = DateTimeOffset.Now;
        if (preferToday && Puzzle.CurrentDay(now) is int today)
        {
            return today;
        }

        IReadOnlyList<int> existing = PuzzleFiles.ExistingDays();
        if (existing.Count > 0)
        {
            return existing[^1];
        }

        return Puzzle.CurrentDay(now) ?? throw new UsageException("Which day? e.g. 'aoc run 3'.");
    }

    private static int ParseDay(string argument)
    {
        if (!int.TryParse(argument, NumberStyles.None, CultureInfo.InvariantCulture, out int day) || day is < 1 or > Puzzle.LastPossibleDay)
        {
            throw new UsageException($"'{argument}' is not a valid day (1-{Puzzle.LastPossibleDay}).");
        }

        return day;
    }

    private static void ValidateInputName(string name)
    {
        if (name.Length == 0
            || name.IndexOfAny(Path.GetInvalidFileNameChars()) >= 0
            || name.Contains(' ', StringComparison.Ordinal)
            || string.Equals(name, "answers", StringComparison.OrdinalIgnoreCase))
        {
            throw new UsageException($"'{name}' is not a usable input name. Use something like 'jakup'.");
        }
    }

    private static void CreateIfMissing(string path, string content)
    {
        if (File.Exists(path))
        {
            Ui.Dim($"Exists:    {Ui.Relative(path)}");
            return;
        }

        Directory.CreateDirectory(Path.GetDirectoryName(path)!);
        File.WriteAllText(path, content);
        Ui.Success($"Created:   {Ui.Relative(path)}");
    }

    private static void OpenBrowser(Uri uri)
    {
        try
        {
            Process.Start(new ProcessStartInfo(uri.ToString()) { UseShellExecute = true });
        }
        catch (Exception ex) when (ex is System.ComponentModel.Win32Exception or InvalidOperationException or PlatformNotSupportedException)
        {
            Ui.Warn($"Could not open a browser ({ex.Message}). Go to {uri}");
        }
    }

    private static string Mask(string secret)
    {
        return secret.Length <= 8 ? "********" : secret[..4] + new string('*', 8) + secret[^4..];
    }

    private static string Truncate(string text, int length)
    {
        return text.Length <= length ? text : text[..(length - 1)] + "…";
    }

    private sealed record NamedInput(string Name, bool IsStored, Func<string[]> Load)
    {
        public static NamedInput FromStore(int day, string name)
        {
            return new(name, IsStored: true, () => PuzzleFiles.ReadInput(day, name));
        }

        public static NamedInput FromFile(string path)
        {
            if (!File.Exists(path))
            {
                throw new UsageException($"File not found: {path}");
            }

            return new(Path.GetFileNameWithoutExtension(path), IsStored: false, () => PuzzleFiles.ReadInputFile(path));
        }
    }
}
