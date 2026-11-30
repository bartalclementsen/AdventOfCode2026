using System.Globalization;
using System.Reflection;
using System.Text.RegularExpressions;

namespace AdventOfCode2026;

public static partial class Puzzle
{
    public const int Year = 2026;

    public const int LastPossibleDay = 25;

    /// <summary>Puzzles unlock at midnight US Eastern (UTC-5).</summary>
    public static readonly TimeSpan UnlockOffset = TimeSpan.FromHours(-5);

    private static readonly Lazy<IReadOnlyDictionary<int, Type>> s_solverTypes = new(FindSolverTypes);

    public static Uri BaseUri { get; } = new("https://adventofcode.com/");

    public static Uri PuzzleUri(int day)
    {
        return new(BaseUri, $"{Year}/day/{day}");
    }

    public static DateTimeOffset UnlockTime(int day)
    {
        return new(Year, 12, day, 0, 0, 0, UnlockOffset);
    }

    public static bool IsUnlocked(int day, DateTimeOffset now)
    {
        return now >= UnlockTime(day);
    }

    /// <summary>The newest unlocked day during the event, or day 1 before it starts. Null after the event.</summary>
    public static int? CurrentDay(DateTimeOffset now)
    {
        DateTimeOffset eastern = now.ToOffset(UnlockOffset);
        if (eastern < UnlockTime(1))
        {
            return 1;
        }

        if (eastern.Year == Year && eastern.Month == 12 && eastern.Day <= LastPossibleDay)
        {
            return eastern.Day;
        }

        return null;
    }

    public static void ValidateDay(int day)
    {
        if (day is < 1 or > LastPossibleDay)
        {
            throw new ArgumentOutOfRangeException(nameof(day), day, $"Day must be between 1 and {LastPossibleDay}.");
        }
    }

    public static int DayOf<TSolver>()
        where TSolver : SolverBase
    {
        return DayOf(typeof(TSolver));
    }

    public static int DayOf(Type solverType)
    {
        Match match = DayNamespaceRegex().Match(solverType.Namespace ?? string.Empty);
        if (!match.Success)
        {
            throw new InvalidOperationException(
                $"Solver '{solverType.FullName}' must live in a namespace ending with '.DayNN' (e.g. AdventOfCode2026.Days.Day01).");
        }

        return int.Parse(match.Groups[1].Value, CultureInfo.InvariantCulture);
    }

    /// <summary>All solvers in this assembly, keyed by day.</summary>
    public static IReadOnlyDictionary<int, Type> SolverTypes => s_solverTypes.Value;

    public static SolverBase? CreateSolver(int day)
    {
        return SolverTypes.TryGetValue(day, out Type? type)
            ? (SolverBase)Activator.CreateInstance(type)!
            : null;
    }

    private static IReadOnlyDictionary<int, Type> FindSolverTypes()
    {
        Dictionary<int, Type> solvers = [];
        foreach (Type type in Assembly.GetExecutingAssembly().GetTypes())
        {
            if (type.IsAbstract || !type.IsSubclassOf(typeof(SolverBase)))
            {
                continue;
            }

            int day = DayOf(type);
            if (!solvers.TryAdd(day, type))
            {
                throw new InvalidOperationException($"Found more than one solver for day {day}: {solvers[day].FullName} and {type.FullName}.");
            }
        }

        return solvers;
    }

    [GeneratedRegex(@"\.Day(\d+)$")]
    private static partial Regex DayNamespaceRegex();
}
