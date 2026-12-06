namespace AdventOfCode2026.Days.Day04;

public class SolverTests
{
    // Pre-filled with the first code block of the puzzle text (usually the example). Check it!
    private const string Example = """
        rgbrgbrgbr
        ?rv
        o??v???y
        ??bg?v??
        ??b?????
        ???
        """;

    /// <summary>Every input in Days/Day04/Inputs (yours + teammates').</summary>
    public static TheoryData<string> Inputs => PuzzleTestData.InputsFor<Solver>();

    private static Solver GetUnit()
    {
        return new();
    }

    [Fact]
    public void Part1_Example()
    {
        // Arrange
        string[] input = Input.Lines("rgbrgbrgbr");
        Solver unit = GetUnit();

        // Act
        Answer result = unit.Solve1(input);

        // Assert
        Assert.Equal("3", result);
    }

    [Fact]
    public void Part1_Example_2()
    {
        // Arrange
        string[] input = Input.Lines("?rv");
        Solver unit = GetUnit();

        // Act
        Answer result = unit.Solve1(input);

        // Assert
        Assert.Equal("2", result);
    }

    [Fact]
    public void Part1_Example_3()
    {
        // Arrange
        string[] input = Input.Lines("o??v???y");
        Solver unit = GetUnit();

        // Act
        Answer result = unit.Solve1(input);

        // Assert
        Assert.Equal("5", result);
    }

    [Fact]
    public void Part1_Example_5()
    {
        // Arrange
        string[] input = Input.Lines("??bg?v??");
        Solver unit = GetUnit();

        // Act
        Answer result = unit.Solve1(input);

        // Assert
        Assert.Equal("4", result);
    }

    [Fact]
    public void Part1_Example_6()
    {
        // Arrange
        string[] input = Input.Lines("??b?????");
        Solver unit = GetUnit();

        // Act
        Answer result = unit.Solve1(input);

        // Assert
        Assert.Equal("1", result);
    }

    [Fact]
    public void Part1_Example_7()
    {
        // Arrange
        string[] input = Input.Lines("???");
        Solver unit = GetUnit();

        // Act
        Answer result = unit.Solve1(input);

        // Assert
        Assert.Equal("1", result);
    }

    [Fact]
    public void Part1_Example_8()
    {
        // Arrange
        string[] input = Input.Lines(Example);
        Solver unit = GetUnit();

        // Act
        Answer result = unit.Solve1(input);

        // Assert
        Assert.Equal("16", result);
    }

    [Fact]
    public void Part1_Example_9()
    {
        // Arrange
        string[] input = Input.Lines("""
            rgbrgbrgbr
            ?rv
            o??v???y
            ??bg?v??
            ??b?????
            ???
            """);
        Solver unit = GetUnit();

        // Act
        Answer result = unit.Solve1(input);

        // Assert
        Assert.Equal("16", result);
    }

    [Fact]
    public void Part2_Example()
    {
        // Arrange
        string[] input = Input.Lines("""
            rro??
            ?g
            ?g???
            ??r?????
            ??g?
            ??
            yy?v?o
            ???v
            b?g??
            ?y??v?or
            ????r?o
            ??
            ?????
            ?r??v?r
            """);
        Solver unit = GetUnit();

        // Act
        Answer result = unit.Solve2(input);

        // Assert
        Assert.Equal("16", result);
    }

    [Fact]
    public void Part2_Example_2()
    {
        // Arrange
        string[] input = Input.Lines("""
            rro???g?g?????r???????g???yy?v?o???vb?g???y??v?or????r?o????????r??v?r
            """);
        Solver unit = GetUnit();

        // Act
        Answer result = unit.Solve2(input);

        // Assert
        Assert.Equal("16", result);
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
