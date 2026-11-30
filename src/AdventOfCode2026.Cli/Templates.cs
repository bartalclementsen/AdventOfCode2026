namespace AdventOfCode2026.Cli;

/// <summary>Files created by 'aoc new'. Edit these to change what a new day looks like.</summary>
internal static class Templates
{
    private const string ExampleIndent = "        ";

    public static string Solver(int day)
    {
        return $$"""
            namespace AdventOfCode2026.Days.Day{{day:00}};

            public class Solver : SolverBase
            {
                public override Answer Solve1(string[] input)
                {
                    throw new NotImplementedException();
                }

                public override Answer Solve2(string[] input)
                {
                    throw new NotImplementedException();
                }
            }

            """.ReplaceLineEndings("\r\n");
    }

    public static string Tests(int day, string? example)
    {
        string exampleBlock = string.Join(
            "\n",
            Input.Lines(example ?? "paste the example input here")
                .Select(line => line.Length == 0 ? line : ExampleIndent + line));

        return $$""""
            namespace AdventOfCode2026.Days.Day{{day:00}};

            public class SolverTests
            {
                // Pre-filled with the first code block of the puzzle text (usually the example). Check it!
                private const string Example = """
            {{exampleBlock}}
                    """;

                /// <summary>Every input in Days/Day{{day:00}}/Inputs (yours + teammates').</summary>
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
                    Assert.Equal("?", result);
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

            """".ReplaceLineEndings("\r\n");
    }

    public static string QuestionPlaceholder(int day)
    {
        return $$"""
            # Day {{day}}

            <{{Puzzle.PuzzleUri(day)}}>

            ## Part One

            _Not fetched yet. Run `aoc fetch {{day}}`, or paste the puzzle text here._

            ## Part Two

            _Not unlocked yet._

            """.ReplaceLineEndings("\r\n");
    }
}
