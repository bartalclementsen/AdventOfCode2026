namespace AdventOfCode2026;

/// <summary>
/// Base class for a day's solution. Put it in namespace <c>AdventOfCode2026.Days.DayNN</c>;
/// the day number is taken from the namespace.
/// </summary>
public abstract class SolverBase
{
    public int Day => Puzzle.DayOf(GetType());

    /// <summary>Solve part 1. Return the answer directly: <c>return total;</c> (int, long, string, ... all work).</summary>
    public abstract Answer Solve1(string[] input);

    /// <summary>Solve part 2. Return the answer directly: <c>return total;</c> (int, long, string, ... all work).</summary>
    public abstract Answer Solve2(string[] input);

    public Answer Solve(int part, string[] input)
    {
        return part switch
        {
            1 => Solve1(input),
            2 => Solve2(input),
            _ => throw new ArgumentOutOfRangeException(nameof(part), part, "Part must be 1 or 2."),
        };
    }
}
