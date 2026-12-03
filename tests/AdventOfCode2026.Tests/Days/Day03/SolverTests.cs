namespace AdventOfCode2026.Days.Day03;

public class SolverTests
{
    /// <summary>Every input in Days/Day03/Inputs (yours + teammates').</summary>
    public static TheoryData<string> Inputs => PuzzleTestData.InputsFor<Solver>();

    private static Solver GetUnit()
    {
        return new();
    }

    [Fact]
    public void Part1_Example()
    {
        // Arrange
        string[] input = Input.Lines("""
        #...#
        .....
        .....
        .....
        #...#
        """);
        Solver unit = GetUnit();

        // Act
        Answer result = unit.Solve1(input);

        // Assert
        Assert.Equal("1", result);
    }

    [Fact]
    public void Part1_Example_3()
    {
        // Arrange
        string[] input = Input.Lines("""
        .#..#
        .....
        .....
        .#..#
        .....
        """);
        Solver unit = GetUnit();

        // Act
        Answer result = unit.Solve1(input);

        // Assert
        Assert.Equal("1", result);
    }

    [Fact]
    public void Part1_Example_4()
    {
        // Arrange
        string[] input = Input.Lines("""
        #.###
        .##.#
        ##.##
        .#.#.
        .##.#
        """);
        Solver unit = GetUnit();

        // Act
        Answer result = unit.Solve1(input);

        // Assert
        Assert.Equal("1", result);
    }




    [Fact]
    public void Part1_Example_5()
    {
        // Arrange
        string[] input = Input.Lines("""
        #..#
        .##.
        .##.
        #..#
        """);
        Solver unit = GetUnit();

        // Act
        Answer result = unit.Solve1(input);

        // Assert
        Assert.Equal("2", result);
    }

    [Fact]
    public void Part1_Example_6()
    {
        // Arrange
        string[] input = Input.Lines("""
        #...#
        .....
        ..#.#
        .....
        #.#.#
        """);
        Solver unit = GetUnit();

        // Act
        Answer result = unit.Solve1(input);

        // Assert
        Assert.Equal("2", result);
    }

    [Fact]
    public void Part1_Example_7()
    {
        // Arrange
        string[] input = Input.Lines("""
        #...#..
        .......
        ..#...#
        .......
        #...#..
        .......
        ..#...#
        """);
        Solver unit = GetUnit();

        // Act
        Answer result = unit.Solve1(input);

        // Assert
        Assert.Equal("2", result);
    }

    [Fact]
    public void Part1_Example_8()
    {
        // Arrange
        string[] input = Input.Lines("""
        .##..
        .##.#
        .....
        #.##.
        ..##.
        """);
        Solver unit = GetUnit();

        // Act
        Answer result = unit.Solve1(input);

        // Assert
        Assert.Equal("2", result);
    }





    [Fact]
    public void Part1_Example_9()
    {
        // Arrange
        string[] input = Input.Lines("""
        #.#.#
        .....
        #.#.#
        .....
        #.#.#
        """);
        Solver unit = GetUnit();

        // Act
        Answer result = unit.Solve1(input);

        // Assert
        Assert.Equal("5", result);
    }

    [Fact]
    public void Part1_Example_10()
    {
        // Arrange
        string[] input = Input.Lines("""
        #####
        #####
        #####
        #####
        #####
        """);
        Solver unit = GetUnit();

        // Act
        Answer result = unit.Solve1(input);

        // Assert
        Assert.Equal("30", result);
    }


    [Fact]
    public void Part2_Example()
    {
        // Arrange
        string[] input = Input.Lines("""
        #...#
        .....
        .....
        .....
        #...#
        """);
        Solver unit = GetUnit();

        // Act
        Answer result = unit.Solve2(input);

        // Assert
        Assert.Equal("1", result);
    }


    [Fact]
    public void Part2_Example_2()
    {
        // Arrange
        string[] input = Input.Lines("""
        .#...
        ....#
        .....
        #....
        ...#.
        """);
        Solver unit = GetUnit();

        // Act
        Answer result = unit.Solve2(input);

        // Assert
        Assert.Equal("1", result);
    }


    [Fact]
    public void Part2_Example_3()
    {
        // Arrange
        string[] input = Input.Lines("""
        ..#..
        .....
        #...#
        .....
        ..#..
        """);
        Solver unit = GetUnit();

        // Act
        Answer result = unit.Solve2(input);

        // Assert
        Assert.Equal("1", result);
    }


    [Fact]
    public void Part2_Example_4()
    {
        // Arrange
        string[] input = Input.Lines("""
        ....#..
        .......
        #......
        .......
        ......#
        .......
        ..#....
        """);
        Solver unit = GetUnit();

        // Act
        Answer result = unit.Solve2(input);

        // Assert
        Assert.Equal("1", result);
    }


    [Fact]
    public void Part2_Example_5()
    {
        // Arrange
        string[] input = Input.Lines("""
        #..#..#
        .......
        .......
        #..#..#
        .......
        .......
        #..#..#
        """);
        Solver unit = GetUnit();

        // Act
        Answer result = unit.Solve2(input);

        // Assert
        Assert.Equal("6", result);
    }


    [Fact]
    public void Part2_Example_6()
    {
        // Arrange
        string[] input = Input.Lines("""
        ..#....
        ....#..
        .#....#
        ...#...
        #....#.
        ..#....
        ....#..
        """);
        Solver unit = GetUnit();

        // Act
        Answer result = unit.Solve2(input);

        // Assert
        Assert.Equal("6", result);
    }


    [Fact]
    public void Part2_Example_7()
    {
        // Arrange
        string[] input = Input.Lines("""
        #.###
        .##.#
        ##.##
        .#.#.
        .##.#
        """);
        Solver unit = GetUnit();

        // Act
        Answer result = unit.Solve2(input);

        // Assert
        Assert.Equal("5", result);
    }


    [Fact]
    public void Part2_Example_8()
    {
        // Arrange
        string[] input = Input.Lines("""
        #######
        #######
        #######
        #######
        #######
        #######
        #######
        """);
        Solver unit = GetUnit();

        // Act
        Answer result = unit.Solve2(input);

        // Assert
        Assert.Equal("196", result);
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
