using System.Net;

namespace AdventOfCode2026.Site;

public sealed class AocRequestException(HttpStatusCode statusCode, string message) : Exception(message)
{
    public HttpStatusCode StatusCode { get; } = statusCode;
}

/// <summary>
/// Minimal adventofcode.com client. Follows the site's automation guidelines:
/// identifies itself with a User-Agent containing your contact info, and callers only download an input once.
/// </summary>
public sealed class AocClient : IDisposable
{
    private readonly HttpClient _httpClient;

    public AocClient(string? session, string userAgent)
    {
        HttpClientHandler handler = new() { UseCookies = false };
        _httpClient = new(handler)
        {
            BaseAddress = Puzzle.BaseUri,
            Timeout = TimeSpan.FromSeconds(30),
        };
        _httpClient.DefaultRequestHeaders.TryAddWithoutValidation("User-Agent", userAgent);

        if (!string.IsNullOrWhiteSpace(session))
        {
            _httpClient.DefaultRequestHeaders.TryAddWithoutValidation("Cookie", $"session={session.Trim()}");
            HasSession = true;
        }
    }

    public bool HasSession { get; }

    public async Task<PuzzlePage> GetPuzzleAsync(int day, CancellationToken cancellationToken = default)
    {
        string html = await GetStringAsync($"{Puzzle.Year}/day/{day}", cancellationToken);
        return PuzzlePage.Parse(day, html);
    }

    public Task<string> GetInputAsync(int day, CancellationToken cancellationToken = default)
    {
        if (!HasSession)
        {
            throw new InvalidOperationException("Downloading your input requires a session cookie. Run: aoc config session <cookie>");
        }

        return GetStringAsync($"{Puzzle.Year}/day/{day}/input", cancellationToken);
    }

    public void Dispose()
    {
        _httpClient.Dispose();
    }

    private async Task<string> GetStringAsync(string path, CancellationToken cancellationToken)
    {
        using HttpResponseMessage response = await _httpClient.GetAsync(path, cancellationToken);
        string body = await response.Content.ReadAsStringAsync(cancellationToken);

        if (!response.IsSuccessStatusCode)
        {
            string hint = response.StatusCode switch
            {
                HttpStatusCode.NotFound => " (not unlocked yet?)",
                HttpStatusCode.BadRequest or HttpStatusCode.InternalServerError => " (session cookie missing or expired? Run: aoc config session <cookie>)",
                _ => string.Empty,
            };

            string detail = body.Trim();
            if (detail.Length > 200)
            {
                detail = detail[..200] + "...";
            }

            throw new AocRequestException(
                response.StatusCode,
                $"GET {path} returned {(int)response.StatusCode} {response.ReasonPhrase}{hint}. {detail}");
        }

        return body;
    }
}
