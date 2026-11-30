namespace AdventOfCode2026;

public static class PuzzleTestData
{
    /// <summary>One theory row per input file in Days/DayNN/Inputs (your own first).</summary>
    public static TheoryData<string> InputsFor<TSolver>()
        where TSolver : SolverBase
    {
        TheoryData<string> data = new();
        IReadOnlyList<string> names = PuzzleFiles.InputNames(Puzzle.DayOf<TSolver>());

        if (names.Count == 0)
        {
            // Keep a row so the test shows up (as skipped) until the input is there.
            data.Add(PuzzleFiles.MyInputName);
        }

        foreach (string name in names)
        {
            data.Add(name);
        }

        return data;
    }
}

public static class PuzzleAssert
{
    public static void Part1(SolverBase solver, string inputName)
    {
        MatchesKnownAnswer(solver, 1, inputName);
    }

    public static void Part2(SolverBase solver, string inputName)
    {
        MatchesKnownAnswer(solver, 2, inputName);
    }

    /// <summary>
    /// Runs the solver on a stored input and compares with Inputs/answers.json.
    /// Skips (with the computed answer in the reason) when the input or the answer is not known yet.
    /// </summary>
    public static void MatchesKnownAnswer(SolverBase solver, int part, string inputName)
    {
        int day = solver.Day;
        if (!PuzzleFiles.HasInput(day, inputName))
        {
            Assert.Skip($"No input '{inputName}' for day {day} yet. Run 'aoc fetch {day}' or paste it into {PuzzleFiles.InputPath(day, inputName)}");
        }

        string[] input = PuzzleFiles.ReadInput(day, inputName);

        Answer actual;
        try
        {
            actual = solver.Solve(part, input);
        }
        catch (NotImplementedException)
        {
            Assert.Skip($"Part {part} is not implemented yet.");
            throw;
        }

        string? expected = AnswerBook.Load(day).Get(inputName, part);
        if (expected is null)
        {
            Assert.Skip($"Answer for '{inputName}' part {part} not known yet. Your solver says: {actual}");
        }

        Assert.Equal(expected, actual.Value);
    }
}
