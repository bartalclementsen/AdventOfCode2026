using AdventOfCode2026.Site;

namespace AdventOfCode2026.Infrastructure;

public class AnswerTests
{
    [Fact]
    public void Numbers_convert_to_answers()
    {
        // Arrange
        Answer fromInt = 42;
        Answer fromLong = 6479180385864L;
        Answer fromString = "CFLELOLE";

        // Act / Assert
        Assert.Equal("42", fromInt);
        Assert.Equal(42, fromInt);
        Assert.Equal("6479180385864", fromLong);
        Assert.Equal("CFLELOLE", fromString);
    }
}

public class InputTests
{
    [Fact]
    public void Lines_handles_any_line_ending_and_drops_trailing_blank_lines()
    {
        // Act
        string[] lines = Input.Lines("a\r\nb\n\nc\n\n");

        // Assert
        Assert.Equal(new[] { "a", "b", string.Empty, "c" }, lines);
    }
}

public class HtmlToMarkdownTests
{
    [Fact]
    public void Paragraphs_emphasis_and_inline_code()
    {
        // Arrange
        string html = "<p>Hello <em>world</em>, see <code>x + 1</code>.</p>\n<p>Second\nline.</p>";

        // Act
        string markdown = HtmlToMarkdown.Convert(html);

        // Assert
        Assert.Equal("Hello **world**, see `x + 1`.\n\nSecond line.\n", markdown);
    }

    [Fact]
    public void Code_blocks_keep_their_content()
    {
        // Arrange
        string html = "<p>For example:</p>\n<pre><code>1abc2\n  pqr3stu8vwx\n</code></pre>\n<p>Done.</p>";

        // Act
        string markdown = HtmlToMarkdown.Convert(html);

        // Assert
        Assert.Equal("For example:\n\n```\n1abc2\n  pqr3stu8vwx\n```\n\nDone.\n", markdown);
    }

    [Fact]
    public void Lists_and_links()
    {
        // Arrange
        string html = "<ul>\n<li>One <code><em>11</em></code></li>\n<li>Two</li>\n</ul>\n"
            + "<p>Get your <a href=\"/2026/day/1/input\" target=\"_blank\">puzzle input</a>.</p>";

        // Act
        string markdown = HtmlToMarkdown.Convert(html);

        // Assert
        Assert.Equal("- One `11`\n- Two\n\nGet your [puzzle input](https://adventofcode.com/2026/day/1/input).\n", markdown);
    }

    [Fact]
    public void Hover_text_is_kept_and_markdown_characters_are_escaped()
    {
        // Arrange
        string html = "<p>Use <span title=\"Ha!\">5 * 3</span> and a_b.</p>";

        // Act
        string markdown = HtmlToMarkdown.Convert(html);

        // Assert
        Assert.Equal("Use <span title=\"Ha!\">5 \\* 3</span> and a\\_b.\n", markdown);
    }
}

public class PuzzlePageTests
{
    private const string Html =
        "<main>\n"
        + "<article class=\"day-desc\"><h2>--- Day 1: Test &amp; Title ---</h2><p>Part one text.</p>\n"
        + "<pre><code>1\n2\n<em>3</em>\n</code></pre>\n</article>\n"
        + "<p>Your puzzle answer was <code>42</code>.</p>\n"
        + "<article class=\"day-desc\"><h2 id=\"part2\">--- Part Two ---</h2><p>Part two text.</p></article>\n"
        + "<p>Your puzzle answer was <code>99</code>.</p>\n"
        + "</main>";

    [Fact]
    public void Parses_title_parts_example_and_answers()
    {
        // Act
        PuzzlePage page = PuzzlePage.Parse(1, Html);

        // Assert
        Assert.Equal("Test & Title", page.Title);
        Assert.True(page.HasPartTwo);
        Assert.Equal(new[] { "42", "99" }, page.AcceptedAnswers);
        Assert.Equal("1\n2\n3", page.FirstExample);
    }

    [Fact]
    public void Markdown_contains_both_parts_and_answers()
    {
        // Act
        string markdown = PuzzlePage.Parse(1, Html).ToMarkdown();

        // Assert
        Assert.StartsWith("# Day 1: Test & Title\n", markdown);
        Assert.Contains("## Part One\n\nPart one text.", markdown);
        Assert.Contains("## Part Two\n\nPart two text.", markdown);
        Assert.Contains("Your puzzle answer was `99`.", markdown);
        Assert.DoesNotContain("--- Day 1", markdown);
    }
}
