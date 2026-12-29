using System.Text.RegularExpressions;

namespace Senswave.ArchitectureTests;

/// <summary>
/// Every log row has one form: each value has its own label at the start, then one plain
/// sentence, for example "[HomeId: {HomeId}] [FriendId: {FriendId}] Home sharing not found.".
/// </summary>
[Trait("Collection", "ArchitectureTests")]
public partial class LogRowFormatTests
{
    private static readonly string[] SourceFolders =
    [
        "src/Modules",
        "src/Shared/Senswave.Infrastructure/Persistence",
        "src/Presentation/Senswave.Presentation.Seed",
    ];

    [GeneratedRegex(@"\bLog(?:Trace|Debug|Information|Warning|Error|Critical)\(\s*(?:[^"",;()]+,\s*)?\$?""(?<text>(?:[^""\\]|\\.)*)""")]
    private static partial Regex LogCall { get; }

    [GeneratedRegex(@"^(\[([A-Z][A-Za-z0-9]*): \{\2\}\] )*[^\[\]{}]+\.$")]
    private static partial Regex LogRow { get; }

    [GeneratedRegex(@"\{(\w+)\}")]
    private static partial Regex Label { get; }

    [Fact]
    public void EveryLogCallHasTheCommonForm()
    {
        // Act
        var calls = LogCalls();

        var wrongCalls = calls
            .Where(call => !LogRow.IsMatch(call.Text))
            .Select(call => $"{call.Location} {call.Text}")
            .ToArray();

        // Assert
        Assert.NotEmpty(calls);
        Assert.True(
            wrongCalls.Length == 0,
            $"Log calls that do not match '[Label: {{Label}}] Sentence.':\n{string.Join('\n', wrongCalls)}");
    }

    [Fact]
    public void LabelsDoNotDifferOnlyInUpperAndLowerCase()
    {
        // Act
        var labels = LogCalls()
            .SelectMany(call => Label.Matches(call.Text).Select(match => (Name: match.Groups[1].Value, call.Location)))
            .ToArray();

        var splitLabels = labels
            .GroupBy(label => label.Name, StringComparer.OrdinalIgnoreCase)
            .Select(group => group.GroupBy(label => label.Name).ToArray())
            .Where(spellings => spellings.Length > 1)
            .Select(spellings => string.Join(" and ", spellings.Select(spelling => $"{spelling.Key} ({spelling.First().Location})")))
            .ToArray();

        // Assert
        Assert.NotEmpty(labels);
        Assert.True(
            splitLabels.Length == 0,
            $"Labels that differ only in upper and lower case:\n{string.Join('\n', splitLabels)}");
    }

    private static (string Location, string Text)[] LogCalls()
    {
        var root = RepositoryRoot();

        return SourceFolders
            .SelectMany(folder => Directory.EnumerateFiles(Path.Combine(root, folder), "*.cs", SearchOption.AllDirectories))
            .Select(file => Path.GetRelativePath(root, file).Replace('\\', '/'))
            .Where(file => !file.Contains("/obj/") && !file.Contains("/bin/"))
            .SelectMany(file => LogCalls(root, file))
            .ToArray();
    }

    private static IEnumerable<(string Location, string Text)> LogCalls(string root, string file)
    {
        var source = File.ReadAllText(Path.Combine(root, file));

        return LogCall.Matches(source).Select(match =>
        {
            var line = source.AsSpan(0, match.Index).Count('\n') + 1;
            return ($"{file}:{line}", match.Groups["text"].Value);
        });
    }

    private static string RepositoryRoot()
    {
        var directory = new DirectoryInfo(AppContext.BaseDirectory);

        while (directory is not null && !File.Exists(Path.Combine(directory.FullName, "Senswave.slnx")))
            directory = directory.Parent;

        return directory?.FullName
            ?? throw new InvalidOperationException("Senswave.slnx was not found above the test output folder.");
    }
}
