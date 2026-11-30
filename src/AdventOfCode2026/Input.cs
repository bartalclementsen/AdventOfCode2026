namespace AdventOfCode2026;

public static class Input
{
    private static readonly string[] s_newLines = ["\r\n", "\n", "\r"];

    /// <summary>
    /// Splits text into lines (any line ending) and drops trailing empty lines.
    /// Use it for example input in tests: <c>Input.Lines("""...""")</c>.
    /// </summary>
    public static string[] Lines(string text)
    {
        string[] lines = text.Split(s_newLines, StringSplitOptions.None);

        int count = lines.Length;
        while (count > 0 && lines[count - 1].Length == 0)
        {
            count--;
        }

        return count == lines.Length ? lines : lines[..count];
    }
}
