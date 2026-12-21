namespace Senswave.Presentation.Api.EndTests.Infrastructure;

/// <summary>
/// Removes the homes that earlier runs left behind, for example when a run was stopped in the
/// middle. It touches only homes whose name starts with the prefix: the tests may run against an
/// environment with real data.
/// </summary>
public static class Sweeper
{
    // An account may own 5 homes, so one page of this size holds all of them.
    private const int PageSize = 100;

    /// <summary>
    /// Deletes the homes of the account whose name starts with <paramref name="prefix"/>, and leaves
    /// such homes that only are shared with the account. Returns the number of deleted homes.
    /// </summary>
    public static async Task<int> DeleteByPrefix(HttpClient client, string prefix)
    {
        var homes = Matching(await ListHomes(client), prefix);
        var deleted = 0;

        foreach (var home in homes)
        {
            if (home.IsOwner)
            {
                await Delete(client, $"{Paths.HomesPath}/{home.Id}", home);
                deleted++;
            }
            else
            {
                await Delete(client, $"{Paths.HomesPath}/sharings/leave/{home.Id}", home);
            }
        }

        return deleted;
    }

    /// <summary>
    /// The homes whose name starts with <paramref name="prefix"/>, compared case by case. The one
    /// place that decides what the sweep removes.
    /// </summary>
    public static IReadOnlyList<SweptHome> Matching(IEnumerable<SweptHome> homes, string prefix)
    {
        if (string.IsNullOrWhiteSpace(prefix))
            throw new ArgumentException("The prefix of the sweep must not be empty, or it would match every home.", nameof(prefix));

        return homes
            .Where(home => home.Name.StartsWith(prefix, StringComparison.Ordinal))
            .ToList();
    }

    private static async Task<IReadOnlyList<SweptHome>> ListHomes(HttpClient client)
    {
        using var response = await client.GetAsync($"{Paths.HomesPath}?page=1&size={PageSize}");

        // The API answers 404 when the account has no home.
        if (response.StatusCode == HttpStatusCode.NotFound)
            return [];

        if (response.StatusCode != HttpStatusCode.OK)
        {
            var body = await response.Content.ReadAsStringAsync();
            throw new InvalidOperationException($"Failed to list homes for the sweep: {(int)response.StatusCode} {body}");
        }

        var list = await response.Content.ReadFromJsonAsync<JsonObject>();
        return (list?["items"]?.AsArray() ?? [])
            .OfType<JsonObject>()
            .Select(item => new SweptHome(
                item["id"]!.GetValue<Guid>(),
                item["name"]?.GetValue<string>() ?? string.Empty,
                item["isOwner"]?.GetValue<bool>() ?? false))
            .ToList();
    }

    private static async Task Delete(HttpClient client, string path, SweptHome home)
    {
        using var response = await client.DeleteAsync(path);

        if (response.StatusCode == HttpStatusCode.NoContent)
            return;

        var body = await response.Content.ReadAsStringAsync();
        throw new InvalidOperationException(
            $"Failed to sweep home {home.Id} '{home.Name}': DELETE {path} answered {(int)response.StatusCode} {body}");
    }

    public sealed record SweptHome(Guid Id, string Name, bool IsOwner);
}
