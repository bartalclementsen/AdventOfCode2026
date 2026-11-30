namespace AdventOfCode2026.Cli;

internal static class Ui
{
    public static void Write(string text, ConsoleColor? color = null)
    {
        if (color is null)
        {
            Console.Write(text);
            return;
        }

        ConsoleColor previous = Console.ForegroundColor;
        Console.ForegroundColor = color.Value;
        Console.Write(text);
        Console.ForegroundColor = previous;
    }

    public static void WriteLine(string text = "", ConsoleColor? color = null)
    {
        Write(text, color);
        Console.WriteLine();
    }

    public static void Header(string text)
    {
        WriteLine(text, ConsoleColor.Cyan);
    }

    public static void Success(string text)
    {
        WriteLine(text, ConsoleColor.Green);
    }

    public static void Warn(string text)
    {
        WriteLine(text, ConsoleColor.Yellow);
    }

    public static void Error(string text)
    {
        WriteLine(text, ConsoleColor.Red);
    }

    public static void Dim(string text)
    {
        WriteLine(text, ConsoleColor.DarkGray);
    }

    /// <summary>Path relative to the repository root, for friendlier output.</summary>
    public static string Relative(string path)
    {
        return Path.GetRelativePath(PuzzleFiles.RepositoryRoot, path);
    }

    public static string Duration(TimeSpan elapsed)
    {
        if (elapsed.TotalMilliseconds < 1)
        {
            return $"{elapsed.TotalMilliseconds:0.000} ms";
        }

        if (elapsed.TotalSeconds < 1)
        {
            return $"{elapsed.TotalMilliseconds:0.0} ms";
        }

        return $"{elapsed.TotalSeconds:0.00} s";
    }

    public static string Countdown(TimeSpan remaining)
    {
        return remaining.TotalDays >= 1
            ? $"{(int)remaining.TotalDays}d {remaining:hh\\:mm\\:ss}"
            : $"{remaining:hh\\:mm\\:ss}";
    }
}
