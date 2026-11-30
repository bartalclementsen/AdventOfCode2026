using System.Net;
using System.Text;
using System.Text.RegularExpressions;

namespace AdventOfCode2026.Site;

/// <summary>The parsed puzzle page for a day (part 2 is only present once you have solved part 1).</summary>
public sealed partial class PuzzlePage
{
    public required int Day { get; init; }

    public required string Title { get; init; }

    /// <summary>Raw HTML for each unlocked part (without the "--- Day N ---" headings).</summary>
    public required IReadOnlyList<string> Parts { get; init; }

    /// <summary>Answers the site has accepted for your account, in part order.</summary>
    public required IReadOnlyList<string> AcceptedAnswers { get; init; }

    public bool HasPartTwo => Parts.Count > 1;

    /// <summary>The first code block of part 1; usually the example input.</summary>
    public string? FirstExample
    {
        get
        {
            Match match = CodeBlockRegex().Match(Parts[0]);
            return match.Success
                ? WebUtility.HtmlDecode(TagRegex().Replace(match.Groups["code"].Value, string.Empty)).Trim('\r', '\n')
                : null;
        }
    }

    public static PuzzlePage Parse(int day, string html)
    {
        MatchCollection articles = ArticleRegex().Matches(html);
        if (articles.Count == 0)
        {
            throw new InvalidDataException($"Could not find the puzzle text for day {day} in the page.");
        }

        Match titleMatch = TitleRegex().Match(articles[0].Value);
        string title = titleMatch.Success
            ? WebUtility.HtmlDecode(titleMatch.Groups["title"].Value).Trim()
            : $"Day {day}";

        List<string> parts = [];
        foreach (Match article in articles)
        {
            parts.Add(HeadingRegex().Replace(article.Groups["body"].Value, string.Empty));
        }

        List<string> answers = [];
        foreach (Match answer in AnswerRegex().Matches(html))
        {
            answers.Add(WebUtility.HtmlDecode(answer.Groups["answer"].Value).Trim());
        }

        return new()
        {
            Day = day,
            Title = title,
            Parts = parts,
            AcceptedAnswers = answers,
        };
    }

    public string ToMarkdown()
    {
        StringBuilder markdown = new();
        markdown.Append("# Day ").Append(Day).Append(": ").Append(Title).Append("\n\n");
        markdown.Append('<').Append(Puzzle.PuzzleUri(Day)).Append(">\n\n");

        AppendPart(markdown, "Part One", 0);
        markdown.Append('\n');

        if (HasPartTwo)
        {
            AppendPart(markdown, "Part Two", 1);
        }
        else
        {
            markdown.Append("## Part Two\n\n");
            markdown.Append("_Not unlocked yet. Solve part one, then run `aoc fetch ").Append(Day).Append("` to get it._\n");
        }

        return markdown.ToString();
    }

    private void AppendPart(StringBuilder markdown, string heading, int index)
    {
        markdown.Append("## ").Append(heading).Append("\n\n");
        markdown.Append(HtmlToMarkdown.Convert(Parts[index]));

        if (index < AcceptedAnswers.Count)
        {
            markdown.Append("\nYour puzzle answer was `").Append(AcceptedAnswers[index]).Append("`.\n");
        }
    }

    [GeneratedRegex(@"<article[^>]*class=""day-desc""[^>]*>(?<body>.*?)</article>", RegexOptions.Singleline)]
    private static partial Regex ArticleRegex();

    [GeneratedRegex(@"<h2[^>]*>\s*---\s*Day\s+\d+:\s*(?<title>.*?)\s*---\s*</h2>", RegexOptions.Singleline)]
    private static partial Regex TitleRegex();

    [GeneratedRegex(@"<h2[^>]*>.*?</h2>", RegexOptions.Singleline)]
    private static partial Regex HeadingRegex();

    [GeneratedRegex(@"Your puzzle answer was\s*<code>(?<answer>.*?)</code>", RegexOptions.Singleline)]
    private static partial Regex AnswerRegex();

    [GeneratedRegex(@"<pre[^>]*>\s*<code[^>]*>(?<code>.*?)</code>\s*</pre>", RegexOptions.Singleline)]
    private static partial Regex CodeBlockRegex();

    [GeneratedRegex(@"<[^>]+>")]
    private static partial Regex TagRegex();
}
