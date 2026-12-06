namespace AdventOfCode2026.Days.Day05;

public class SolverTests
{
    // Pre-filled with the first code block of the puzzle text (usually the example). Check it!
    private const string Example = """
        [9] [*9] [/2] [1->9] [oct] [bksp]
        """;

    /// <summary>Every input in Days/Day05/Inputs (yours + teammates').</summary>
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
        Assert.Equal("4268", result);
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
        Assert.Equal("35332647", result);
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
