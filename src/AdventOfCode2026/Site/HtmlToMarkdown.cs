using System.Net;
using System.Text;
using System.Text.RegularExpressions;

namespace AdventOfCode2026.Site;

/// <summary>
/// A small HTML to Markdown converter for the subset of HTML used in Advent of Code puzzle text
/// (p, h2, pre/code, code, em, ul/ol/li, a, span[title], br, s).
/// </summary>
public static partial class HtmlToMarkdown
{
    public static string Convert(string html, Uri? baseUri = null)
    {
        Converter converter = new(baseUri ?? Puzzle.BaseUri);

        foreach (Match token in TokenRegex().Matches(html))
        {
            Group text = token.Groups["text"];
            Group name = token.Groups["name"];

            if (text.Success)
            {
                converter.Text(WebUtility.HtmlDecode(text.Value));
            }
            else if (name.Success)
            {
                bool isClosing = token.Groups["close"].Value.Length > 0;
                converter.Tag(isClosing, name.Value.ToLowerInvariant(), token.Groups["attrs"].Value);
            }
        }

        return converter.Finish();
    }

    [GeneratedRegex(@"<!--.*?-->|<(?<close>/?)(?<name>[a-zA-Z][a-zA-Z0-9]*)(?<attrs>[^>]*)>|(?<text>[^<]+)", RegexOptions.Singleline)]
    private static partial Regex TokenRegex();

    [GeneratedRegex(@"(?<key>[a-zA-Z_:-]+)\s*=\s*(?:""(?<value>[^""]*)""|'(?<value>[^']*)')")]
    private static partial Regex AttributeRegex();

    [GeneratedRegex(@"\s+")]
    private static partial Regex WhitespaceRegex();

    private static string? GetAttribute(string attributes, string key)
    {
        foreach (Match match in AttributeRegex().Matches(attributes))
        {
            if (string.Equals(match.Groups["key"].Value, key, StringComparison.OrdinalIgnoreCase))
            {
                return WebUtility.HtmlDecode(match.Groups["value"].Value);
            }
        }

        return null;
    }

    private sealed class Converter(Uri baseUri)
    {
        private readonly StringBuilder _output = new();
        private readonly StringBuilder _inline = new();
        private readonly Stack<string> _lists = new();
        private readonly Stack<(int Start, string? Href)> _links = new();
        private readonly Stack<bool> _spans = new();
        private StringBuilder? _pre;
        private StringBuilder? _code;

        private bool InCode => _pre is not null || _code is not null;

        public void Text(string text)
        {
            if (_pre is not null)
            {
                _pre.Append(text);
            }
            else if (_code is not null)
            {
                _code.Append(WhitespaceRegex().Replace(text, " "));
            }
            else
            {
                _inline.Append(Escape(WhitespaceRegex().Replace(text, " ")));
            }
        }

        public void Tag(bool isClosing, string name, string attributes)
        {
            switch (name)
            {
                case "p" or "div" or "article" or "main" or "tr":
                    Flush();
                    break;

                case "h1" or "h2" or "h3" or "h4" or "h5" or "h6":
                    if (isClosing)
                    {
                        string heading = TakeInline();
                        if (heading.Length > 0)
                        {
                            _output.Append('#', name[1] - '0').Append(' ').Append(heading).Append("\n\n");
                        }
                    }
                    else
                    {
                        Flush();
                    }

                    break;

                case "pre":
                    if (isClosing)
                    {
                        FlushPre();
                    }
                    else
                    {
                        Flush();
                        _pre = new();
                    }

                    break;

                case "code":
                    if (_pre is not null)
                    {
                        break;
                    }

                    if (isClosing)
                    {
                        FlushCode();
                    }
                    else
                    {
                        _code = new();
                    }

                    break;

                case "em" or "strong" or "b":
                    if (!InCode)
                    {
                        _inline.Append("**");
                    }

                    break;

                case "i":
                    if (!InCode)
                    {
                        _inline.Append('*');
                    }

                    break;

                case "s" or "del":
                    if (!InCode)
                    {
                        _inline.Append("~~");
                    }

                    break;

                case "a":
                    if (isClosing)
                    {
                        CloseLink();
                    }
                    else
                    {
                        _links.Push(InCode ? (-1, null) : (_inline.Length, GetAttribute(attributes, "href")));
                    }

                    break;

                case "span":
                    if (isClosing)
                    {
                        if (_spans.Count > 0 && _spans.Pop())
                        {
                            _inline.Append("</span>");
                        }
                    }
                    else
                    {
                        string? title = GetAttribute(attributes, "title");
                        bool keep = title is not null && !InCode;
                        if (keep)
                        {
                            // Keep hover texts (easter eggs) as inline HTML; Markdown viewers show them as tooltips.
                            _inline.Append("<span title=\"").Append(WebUtility.HtmlEncode(title)).Append("\">");
                        }

                        _spans.Push(keep);
                    }

                    break;

                case "ul" or "ol":
                    Flush();
                    if (isClosing)
                    {
                        if (_lists.Count > 0)
                        {
                            _lists.Pop();
                        }

                        if (_lists.Count == 0)
                        {
                            _output.Append('\n');
                        }
                    }
                    else
                    {
                        _lists.Push(name);
                    }

                    break;

                case "li":
                    Flush();
                    break;

                case "br":
                    if (_pre is not null)
                    {
                        _pre.Append('\n');
                    }
                    else if (!InCode)
                    {
                        _inline.Append("  \n");
                    }

                    break;

                default:
                    break;
            }
        }

        public string Finish()
        {
            FlushCode();
            FlushPre();
            Flush();
            return _output.ToString().Trim('\n').TrimEnd() + "\n";
        }

        private void Flush()
        {
            string text = TakeInline();
            if (text.Length == 0)
            {
                return;
            }

            if (_lists.Count > 0)
            {
                string bullet = _lists.Peek() == "ol" ? "1." : "-";
                _output.Append(' ', (_lists.Count - 1) * 2).Append(bullet).Append(' ').Append(text).Append('\n');
            }
            else
            {
                _output.Append(text).Append("\n\n");
            }
        }

        private string TakeInline()
        {
            string text = _inline.ToString().Trim();
            _inline.Clear();
            _links.Clear();
            return text;
        }

        private void FlushPre()
        {
            if (_pre is null)
            {
                return;
            }

            string content = _pre.ToString().Trim('\r', '\n');
            _pre = null;
            _output.Append("```\n").Append(content).Append("\n```\n\n");
        }

        private void FlushCode()
        {
            if (_code is null)
            {
                return;
            }

            string code = _code.ToString();
            _code = null;
            if (code.Length == 0)
            {
                return;
            }

            string fence = code.Contains('`') ? "``" : "`";
            string padding = code.StartsWith('`') || code.EndsWith('`') ? " " : string.Empty;
            _inline.Append(fence).Append(padding).Append(code).Append(padding).Append(fence);
        }

        private void CloseLink()
        {
            if (_links.Count == 0)
            {
                return;
            }

            (int start, string? href) = _links.Pop();
            if (href is null || start < 0 || start > _inline.Length)
            {
                return;
            }

            string url = Uri.TryCreate(baseUri, href, out Uri? absolute) ? absolute.ToString() : href;
            _inline.Insert(start, '[').Append("](").Append(url).Append(')');
        }

        private static string Escape(string text)
        {
            return text
                .Replace("\\", "\\\\")
                .Replace("*", "\\*")
                .Replace("_", "\\_")
                .Replace("`", "\\`");
        }
    }
}
