using System.Text.Json;
using System.Text.Json.Serialization;

namespace AdventOfCode2026.Cli;

/// <summary>
/// Personal settings, stored outside the repository so the session cookie can never be committed
/// (%APPDATA%\AdventOfCode\settings.json, shared with future years).
/// Environment variables AOC_SESSION / AOC_CONTACT override the file.
/// </summary>
internal sealed class Settings
{
    private static readonly JsonSerializerOptions s_jsonOptions = new()
    {
        WriteIndented = true,
        PropertyNamingPolicy = JsonNamingPolicy.CamelCase,
        PropertyNameCaseInsensitive = true,
    };

    /// <summary>The value of the "session" cookie on adventofcode.com.</summary>
    public string? Session { get; set; }

    /// <summary>Your contact info (e-mail or repo URL). Sent in the User-Agent, as the site asks.</summary>
    public string? Contact { get; set; }

    public static string FilePath => Path.Combine(
        Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData),
        "AdventOfCode",
        "settings.json");

    [JsonIgnore]
    public string? EffectiveSession => NullIfEmpty(Environment.GetEnvironmentVariable("AOC_SESSION")) ?? NullIfEmpty(Session);

    [JsonIgnore]
    public string? EffectiveContact => NullIfEmpty(Environment.GetEnvironmentVariable("AOC_CONTACT")) ?? NullIfEmpty(Contact);

    [JsonIgnore]
    public string UserAgent => EffectiveContact is { } contact
        ? $"AdventOfCode{Puzzle.Year} .NET starter by {contact}"
        : $"AdventOfCode{Puzzle.Year} .NET starter";

    public static Settings Load()
    {
        if (!File.Exists(FilePath))
        {
            return new();
        }

        try
        {
            return JsonSerializer.Deserialize<Settings>(File.ReadAllText(FilePath), s_jsonOptions) ?? new();
        }
        catch (JsonException ex)
        {
            Ui.Warn($"Ignoring invalid settings file {FilePath}: {ex.Message}");
            return new();
        }
    }

    public void Save()
    {
        Directory.CreateDirectory(Path.GetDirectoryName(FilePath)!);
        File.WriteAllText(FilePath, JsonSerializer.Serialize(this, s_jsonOptions));
    }

    private static string? NullIfEmpty(string? value)
    {
        return string.IsNullOrWhiteSpace(value) ? null : value.Trim();
    }
}
