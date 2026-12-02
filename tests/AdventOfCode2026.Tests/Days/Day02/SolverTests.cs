namespace AdventOfCode2026.Days.Day02;

public class SolverTests
{
    /// <summary>Every input in Days/Day02/Inputs (yours + teammates').</summary>
    public static TheoryData<string> Inputs => PuzzleTestData.InputsFor<Solver>();

    private static Solver GetUnit()
    {
        return new();
    }

    [Fact]
    public void Part1_Example()
    {
        // Arrange
        string[] input = Input.Lines("obbvb");
        Solver unit = GetUnit();

        // Act
        Answer result = unit.Solve1(input);

        // Assert
        Assert.Equal("16", result);
    }

    [Fact]
    public void Part1_Example_2()
    {
        // Arrange
        string[] input = Input.Lines("roygbv");
        Solver unit = GetUnit();

        // Act
        Answer result = unit.Solve1(input);

        // Assert
        Assert.Equal("11", result);
    }

    [Fact]
    public void Part1_Example_3()
    {
        // Arrange
        string[] input = Input.Lines("vbgyor");
        Solver unit = GetUnit();

        // Act
        Answer result = unit.Solve1(input);

        // Assert
        Assert.Equal("30", result);
    }

    [Fact]
    public void Part1_Example_4()
    {
        // Arrange
        string[] input = Input.Lines("vvvvvv");
        Solver unit = GetUnit();

        // Act
        Answer result = unit.Solve1(input);

        // Assert
        Assert.Equal("35", result);
    }

    [Fact]
    public void Part2_Example()
    {
        // Arrange
        string[] input = Input.Lines("rrbbyy");
        Solver unit = GetUnit();

        // Act
        Answer result = unit.Solve2(input);

        // Assert
        Assert.Equal("32", result);
    }

    [Fact]
    public void Part2_Example_2()
    {
        // Arrange
        string[] input = Input.Lines("vrvbvg");
        Solver unit = GetUnit();

        // Act
        Answer result = unit.Solve2(input);

        // Assert
        Assert.Equal("33", result);
    }

    [Fact]
    public void Part2_Example_3()
    {
        // Arrange
        string[] input = Input.Lines("groovyyoyo");
        Solver unit = GetUnit();

        // Act
        Answer result = unit.Solve2(input);

        // Assert
        Assert.Equal("55", result);
    }

    [Fact]
    public void Part2_Example_4()
    {
        // Arrange
        string[] input = Input.Lines("roygbvroygbvroygbv");
        Solver unit = GetUnit();

        // Act
        Answer result = unit.Solve2(input);

        // Assert
        Assert.Equal("103", result);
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
