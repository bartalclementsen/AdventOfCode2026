using System.Text.Json;
using System.Text.Json.Serialization;

namespace AdventOfCode2026;

/// <summary>Known (accepted) answers for one input.</summary>
public sealed class KnownAnswers
{
    public string? Part1 { get; set; }

    public string? Part2 { get; set; }
}

/// <summary>
/// The known answers for every input of a day, stored in <c>Days/DayNN/Inputs/answers.json</c>:
/// <code>
/// {
///   "input": { "part1": "1539", "part2": "6479180385864" },
///   "jakup": { "part1": "1601" }
/// }
/// </code>
/// Your own answers are filled in by <c>aoc fetch</c> once the site has accepted them.
/// Add a teammate's with <c>aoc answer &lt;day&gt; &lt;name&gt; &lt;part&gt; &lt;value&gt;</c> or by editing the file.
/// </summary>
public sealed class AnswerBook
{
    private static readonly JsonSerializerOptions s_jsonOptions = new()
    {
        WriteIndented = true,
        PropertyNamingPolicy = JsonNamingPolicy.CamelCase,
        PropertyNameCaseInsensitive = true,
        DefaultIgnoreCondition = JsonIgnoreCondition.WhenWritingNull,
        ReadCommentHandling = JsonCommentHandling.Skip,
        AllowTrailingCommas = true,
    };

    private readonly SortedDictionary<string, KnownAnswers> _answers;

    private AnswerBook(int day, SortedDictionary<string, KnownAnswers> answers)
    {
        Day = day;
        _answers = answers;
    }

    public int Day { get; }

    public static AnswerBook Load(int day)
    {
        SortedDictionary<string, KnownAnswers> answers = new(StringComparer.OrdinalIgnoreCase);

        string path = PuzzleFiles.AnswersPath(day);
        if (File.Exists(path))
        {
            string json = File.ReadAllText(path);
            Dictionary<string, KnownAnswers>? stored = string.IsNullOrWhiteSpace(json)
                ? null
                : JsonSerializer.Deserialize<Dictionary<string, KnownAnswers>>(json, s_jsonOptions);

            if (stored is not null)
            {
                foreach (KeyValuePair<string, KnownAnswers> entry in stored)
                {
                    answers[entry.Key] = entry.Value;
                }
            }
        }

        return new(day, answers);
    }

    public string? Get(string inputName, int part)
    {
        if (!_answers.TryGetValue(inputName, out KnownAnswers? known))
        {
            return null;
        }

        string? answer = part switch
        {
            1 => known.Part1,
            2 => known.Part2,
            _ => throw new ArgumentOutOfRangeException(nameof(part), part, "Part must be 1 or 2."),
        };

        return string.IsNullOrWhiteSpace(answer) ? null : answer.Trim();
    }

    /// <summary>Sets an answer. Returns true if anything changed.</summary>
    public bool Set(string inputName, int part, string answer)
    {
        if (!_answers.TryGetValue(inputName, out KnownAnswers? known))
        {
            known = new();
            _answers[inputName] = known;
        }

        answer = answer.Trim();
        switch (part)
        {
            case 1 when known.Part1 != answer:
                known.Part1 = answer;
                return true;
            case 2 when known.Part2 != answer:
                known.Part2 = answer;
                return true;
            case 1 or 2:
                return false;
            default:
                throw new ArgumentOutOfRangeException(nameof(part), part, "Part must be 1 or 2.");
        }
    }

    public void Save()
    {
        Directory.CreateDirectory(PuzzleFiles.InputsDirectory(Day));
        string json = JsonSerializer.Serialize(_answers, s_jsonOptions);
        File.WriteAllText(PuzzleFiles.AnswersPath(Day), json + Environment.NewLine);
    }
}
