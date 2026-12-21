namespace Senswave.Presentation.Api.EndTests.Infrastructure;

/// <summary>
/// Remembers what a test created so it can delete it afterwards, the newest first.
/// </summary>
public sealed class ResourceTracker
{
    private readonly List<(string Description, Func<Task> Delete)> _resources = [];

    public void Add(string description, Func<Task> delete) => _resources.Add((description, delete));

    /// <summary>
    /// Deletes everything in reverse order and returns a message for each delete that failed.
    /// </summary>
    public async Task<IReadOnlyList<string>> DeleteAll()
    {
        var failures = new List<string>();

        for (var index = _resources.Count - 1; index >= 0; index--)
        {
            var (description, delete) = _resources[index];
            try
            {
                await delete();
            }
            catch (Exception exception)
            {
                failures.Add($"Failed to delete {description}: {exception.Message}");
            }
        }

        _resources.Clear();
        return failures;
    }
}
