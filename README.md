# Advent of Code 2026

Test-driven Advent of Code in C# / .NET 10, with a small `aoc` command-line helper that does the boring parts:
scaffolding a day, saving the puzzle text and input, and running your solver against your own and your teammates' inputs.

## One-time setup

1. Log in on <https://adventofcode.com>, open DevTools (F12) → **Application** → **Cookies** → `https://adventofcode.com`, and copy the value of the `session` cookie.
2. In the repository folder:

   ```powershell
   .\aoc config session <paste-cookie-here>
   .\aoc config contact you@example.com     # sent in the User-Agent, as the site asks of tools
   ```

   Settings are stored in `%APPDATA%\AdventOfCode\settings.json`, outside the repo, so the cookie can never be committed
   (and next year's repo can reuse it). `AOC_SESSION` / `AOC_CONTACT` environment variables override the file.

`aoc` is `aoc.cmd` in the repo root (it runs `dotnet run` on the CLI project in Release). You can also start the CLI from
Visual Studio: pick a profile like *aoc run (latest day)* on the `AdventOfCode2026.Cli` project.

## A day, start to finish

```powershell
.\aoc new --wait     # start a minute early: counts down to the unlock (05:00 Faroe time), then
                     # creates Solver.cs + SolverTests.cs, saves Question.md and downloads your input
```

1. Open `tests/AdventOfCode2026.Tests/Days/DayNN/SolverTests.cs`. `Example` is pre-filled with the first code block
   from the puzzle text (check it!). Put the expected example answer into `Part1_Example` → red.
2. Implement `Solve1` in `src/AdventOfCode2026/Days/DayNN/Solver.cs` until it's green. Add more small tests as you go,
   just like last year.
3. Get the real answer: run the `Part1(inputName: "input")` test (it's *skipped* while the answer is unknown, and the
   skip reason shows what your solver returned), or run `.\aoc run`.
4. Submit it on the site, then:

   ```powershell
   .\aoc fetch       # adds Part Two to Question.md and records your accepted answer in Inputs/answers.json
   ```

   From now on `Part1(input)` is a real regression test, so refactoring for part 2 can't silently break part 1.
5. Repeat for part 2 and `.\aoc fetch` once more to record that answer too.

`Solve1`/`Solve2` take the input as `string[]` lines and return an `Answer`, which converts implicitly from
`int`, `long`, `ulong`, `Int128`, `BigInteger`, `string` and `char`, so just `return total;`.
In tests, `Assert.Equal("42", result)` and `Assert.Equal(42, result)` both work.

## Checking a teammate's input

```powershell
.\aoc input 5 jakup C:\Users\me\Downloads\input.txt   # saves Days/Day05/Inputs/jakup.txt and runs it
Get-Clipboard | .\aoc input 5 jakup                   # same, from the clipboard
.\aoc run 5 -f C:\Users\me\Downloads\input.txt        # just run a file, without saving it
.\aoc answer 5 jakup 1 12345                          # record their accepted answer, if you want a regression test
```

Every saved input automatically becomes a test case: `Part1(inputName: "jakup")` shows up next to your own in Test Explorer.

## Commands

| Command | What it does |
| --- | --- |
| `aoc new [day] [--wait] [--open]` | Scaffold a day and fetch it. Day defaults to today. `--wait` counts down to the unlock. |
| `aoc fetch [day] [--wait]` | (Re)download the puzzle text (part 2 appears after you solve part 1), record your accepted answers, download your input once. |
| `aoc run [day\|all] [-p 1\|2] [-i name] [-f path] [--stdin]` | Run the solver on all of a day's inputs and compare with known answers, with timings. |
| `aoc input <day> <name> [path]` | Save someone else's input (file or piped) and run it. |
| `aoc answer <day> <name> <part> <value>` | Record a known answer for an input. |
| `aoc status` | All days with stars and extra inputs. |
| `aoc open [day]` | Open the puzzle page in the browser. |
| `aoc config [session\|contact <value>]` | Show or change settings. |

Without a day, `run`/`fetch` use the latest day you've started.

## Layout

```text
src/AdventOfCode2026/                 solutions (class library)
    Days/Day01/
        Solver.cs
        Question.md                   puzzle text, part 1 + part 2 (+ your accepted answers)
        Inputs/
            input.txt                 your input
            jakup.txt                 teammates' inputs, any name
            answers.json              known answers per input
    SolverBase.cs, Answer.cs, Input.cs, PuzzleFiles.cs, AnswerBook.cs, Site/   the plumbing
src/AdventOfCode2026.Cli/             the 'aoc' tool (Templates.cs = what a new day looks like)
tests/AdventOfCode2026.Tests/
    Days/Day01/SolverTests.cs         same namespace as the solver
    PuzzleAssert.cs                   real-input tests against answers.json
```

Inputs and puzzle text are read straight from the source folders (the tools find the repo root by its `.slnx`),
so adding or editing an input never needs a rebuild, and nothing has to be added to the `.csproj` for a new day.

## Notes

- Puzzle text and inputs are committed so the repo is a complete archive. The Advent of Code author asks people not to
  publish them, so keep the GitHub repo **private** if you commit them.
- The tool downloads an input only once and only fetches pages when you ask, in line with the site's automation guidelines.
- `InvariantGlobalization` is on, so `int.Parse`, `double.Parse` and `ToString()` behave the same regardless of Windows culture.
- Targets .NET 10 (LTS). If you install the .NET 11 SDK, change `TargetFramework` in `Directory.Build.props` to `net11.0`
  to try C# 15.
