using System.Text.RegularExpressions;

namespace Senswave.Presentation.Api.EndTests.Infrastructure;

/// <summary>
/// Finds the link of the "Confirm your email" message: <c>{ConfirmationUrl}?userId=..&amp;code=..</c>.
/// </summary>
public static partial class ConfirmationLink
{
    /// <summary>
    /// Returns the decoded <c>userId</c> and <c>code</c> of the first link that has both, or null.
    /// The caller escapes them again with <see cref="Uri.EscapeDataString(string)"/>.
    /// </summary>
    public static (string UserId, string Code)? Find(string body)
    {
        foreach (Match match in HrefPattern().Matches(body))
        {
            var href = WebUtility.HtmlDecode(match.Groups["url"].Value);
            var query = QueryOf(href);

            if (query.TryGetValue("userId", out var userId) && query.TryGetValue("code", out var code))
                return (userId, code);
        }

        return null;
    }

    private static Dictionary<string, string> QueryOf(string url)
    {
        var values = new Dictionary<string, string>(StringComparer.Ordinal);

        var start = url.IndexOf('?', StringComparison.Ordinal);
        if (start < 0)
            return values;

        var query = url[(start + 1)..];
        var fragment = query.IndexOf('#', StringComparison.Ordinal);
        if (fragment >= 0)
            query = query[..fragment];

        foreach (var pair in query.Split('&', StringSplitOptions.RemoveEmptyEntries))
        {
            var parts = pair.Split('=', 2);
            if (parts.Length == 2)
                values.TryAdd(parts[0], Uri.UnescapeDataString(parts[1]));
        }

        return values;
    }

    [GeneratedRegex("""href\s*=\s*["'](?<url>[^"']*)["']""", RegexOptions.IgnoreCase)]
    private static partial Regex HrefPattern();
}
