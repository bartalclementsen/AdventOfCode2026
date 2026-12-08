namespace AdventOfCode2026.Days.Day07;

public class SolverTests
{
    // Pre-filled with the first code block of the puzzle text (usually the example). Check it!
    private const string Example = """
        A is at 10606,13707
        B is +17,-161 from A
        C is -91,+60 from D
        E is at 10379,13888
        G is +0,-0 from H
        SHOVEL is between F and C
        F is at 9960,13817
        D is between E and B
        """;

    /// <summary>Every input in Days/Day07/Inputs (yours + teammates').</summary>
    public static TheoryData<string> Inputs => PuzzleTestData.InputsFor<Solver>();

    private static Solver GetUnit()
    {
        return new();
    }

    [Fact]
    public void Part1_Example()
    {
        // Arrange
        string[] input = Input.Lines(Example);
        Solver unit = GetUnit();

        // Act
        Answer result = unit.Solve1(input);

        // Assert
        Assert.Equal("10185,13797", result);
    }

    [Fact]
    public void Part2_Example()
    {
        // Arrange
        string[] input = Input.Lines(Example);
        Solver unit = GetUnit();

        // Act
        Answer result = unit.Solve2(input);

        // Assert
        Assert.Equal("?", result);
    }

    // Real inputs: verified against Inputs/answers.json.
    // While an answer is unknown the test is skipped and the skip reason shows what your solver returned.
    [Theory]
    [MemberData(nameof(Inputs))]
    public void Part1(string inputName)
    {
        PuzzleAssert.Part1(GetUnit(), inputName);
    }

    [Theory]
    [MemberData(nameof(Inputs))]
    public void Part2(string inputName)
    {
        PuzzleAssert.Part2(GetUnit(), inputName);
    }
}
