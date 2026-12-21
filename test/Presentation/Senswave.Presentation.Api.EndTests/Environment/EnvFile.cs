namespace Senswave.Presentation.Api.EndTests.Environment;

/// <summary>
/// Reads a file of <c>NAME=value</c> lines, such as <c>environment.env</c>.
/// </summary>
public static class EnvFile
{
    public static Dictionary<string, string> Parse(string text)
    {
        var values = new Dictionary<string, string>();

        foreach (var rawLine in text.Split('\n'))
        {
            var line = rawLine.Trim();
            if (line.Length == 0 || line.StartsWith('#'))
                continue;

            var separator = line.IndexOf('=', StringComparison.Ordinal);
            if (separator < 0)
                continue;

            values[line[..separator].Trim()] = line[(separator + 1)..].Trim();
        }

        return values;
    }
}
