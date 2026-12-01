namespace AdventOfCode2026.Days.Day01;

public class SolverTests
{
    // Pre-filled with the first code block of the puzzle text (usually the example). Check it!
    private const string Example = """
        57
        57
        55
        57
        76
        78
        57
        45
        43
        78
        43
        76
        43
        78
        57
        45
        57
        76
        43
        43
        76
        """;

    /// <summary>Every input in Days/Day01/Inputs (yours + teammates').</summary>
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
        Assert.Equal("186276", result);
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
        Assert.Equal("193050", result);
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
