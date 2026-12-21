namespace Senswave.Presentation.Api.EndTests.Infrastructure;

/// <summary>
/// Removes the homes and brokers that earlier runs left behind, for example when a run was stopped
/// in the middle. It touches only resources whose name starts with the prefix: the tests may run
/// against an environment with real data.
/// </summary>
public static class Sweeper
{
    // An account may own 5 homes and 2 brokers, so one page of this size holds all of them.
    private const int PageSize = 100;

    /// <summary>
    /// Deletes the homes of the account whose name starts with <paramref name="prefix"/>, and leaves
    /// such homes that only are shared with the account. Then it stops the clients of such brokers
    /// and deletes the brokers. Homes go first, because a home can point to a broker. Returns the
    /// number of deleted homes and brokers.
    /// </summary>
    public static async Task<int> DeleteByPrefix(HttpClient client, string prefix)
    {
        if (string.IsNullOrWhiteSpace(prefix))
            throw new ArgumentException("The prefix of the sweep must not be empty, or it would match everything.", nameof(prefix));

        var deleted = 0;

        foreach (var home in (await ListHomes(client)).Where(home => Matches(home.Name, prefix)))
        {
            if (home.IsOwner)
            {
                await DeleteHome(client, $"{Paths.HomesPath}/{home.Id}", home);
                deleted++;
            }
            else
            {
                await DeleteHome(client, $"{Paths.HomesPath}/sharings/leave/{home.Id}", home);
            }
        }

        foreach (var broker in (await ListBrokers(client)).Where(broker => Matches(broker.Name, prefix)))
        {
            try
            {
                await BrokerClients.DeleteBroker(client, broker.Id);
            }
            catch (Exception exception) when (exception is InvalidOperationException or TimeoutException)
            {
                throw new InvalidOperationException(
                    $"Failed to sweep broker {broker.Id} '{broker.Name}': {exception.Message}", exception);
            }

            deleted++;
        }

        return deleted;
    }

    // The one place that decides what the sweep removes: an ordinary, case-sensitive prefix.
    private static bool Matches(string name, string prefix) => name.StartsWith(prefix, StringComparison.Ordinal);

    private static async Task<IReadOnlyList<SweptHome>> ListHomes(HttpClient client)
    {
        using var response = await client.GetAsync($"{Paths.HomesPath}?page=1&size={PageSize}");

        // The API answers 404 when the account has no home.
        if (response.StatusCode == HttpStatusCode.NotFound)
            return [];

        var list = await ReadList(response, "homes");
        return list
            .Select(item => new SweptHome(
                item["id"]!.GetValue<Guid>(),
                item["name"]?.GetValue<string>() ?? string.Empty,
                item["isOwner"]?.GetValue<bool>() ?? false))
            .ToList();
    }

    // Version 2 answers an empty list when the account has no broker; version 1 answers 404.
    private static async Task<IReadOnlyList<SweptBroker>> ListBrokers(HttpClient client)
    {
        using var response = await client.GetAsync($"{Paths.BrokersPathV2}?page=1&size={PageSize}");

        var list = await ReadList(response, "brokers");
        return list
            .Select(item => new SweptBroker(
                item["id"]!.GetValue<Guid>(),
                item["name"]?.GetValue<string>() ?? string.Empty))
            .ToList();
    }

    private static async Task<IEnumerable<JsonObject>> ReadList(HttpResponseMessage response, string what)
    {
        if (response.StatusCode != HttpStatusCode.OK)
        {
            var body = await response.Content.ReadAsStringAsync();
            throw new InvalidOperationException($"Failed to list {what} for the sweep: {(int)response.StatusCode} {body}");
        }

        var list = await response.Content.ReadFromJsonAsync<JsonObject>();
        return (list?["items"]?.AsArray() ?? []).OfType<JsonObject>();
    }

    private static async Task DeleteHome(HttpClient client, string path, SweptHome home)
    {
        using var response = await client.DeleteAsync(path);

        if (response.StatusCode == HttpStatusCode.NoContent)
            return;

        var body = await response.Content.ReadAsStringAsync();
        throw new InvalidOperationException(
            $"Failed to sweep home {home.Id} '{home.Name}': DELETE {path} answered {(int)response.StatusCode} {body}");
    }

    private sealed record SweptHome(Guid Id, string Name, bool IsOwner);

    private sealed record SweptBroker(Guid Id, string Name);
}
