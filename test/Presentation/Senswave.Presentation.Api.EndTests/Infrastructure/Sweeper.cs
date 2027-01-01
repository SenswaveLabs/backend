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

    // Each round deletes one page; the next round lists what is left.
    private const int MaxRounds = 20;

    /// <summary>
    /// Deletes the homes of the account whose name starts with <paramref name="prefix"/>, and leaves
    /// such homes that only are shared with the account. Before it deletes a home it deletes the
    /// automations and devices in it, because a published version can keep them when the home goes.
    /// Then it stops the clients of such brokers and deletes the brokers. Homes go first, because a
    /// home can point to a broker.
    /// Returns the number of deleted homes and brokers.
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
                await DeleteAutomations(client, home);
                await DeleteDevices(client, home);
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

    // A published version can keep the automations of a deleted home, and they point to operations of its
    // devices.
    // The list answers 404 when the home has no automation.
    private static async Task DeleteAutomations(HttpClient client, SweptHome home)
    {
        var where = $"home {home.Id} '{home.Name}'";
        var listPath = $"{Paths.AutomationPath}/display?homeId={home.Id}";

        List<Guid> ids;
        using (var response = await client.GetAsync(listPath))
        {
            if (response.StatusCode == HttpStatusCode.NotFound)
                return;

            ids = (await ReadList(response, $"GET {listPath} of {where}"))
                .Select(item => item["id"]!.GetValue<Guid>())
                .ToList();
        }

        foreach (var id in ids)
        {
            using var response = await client.DeleteAsync($"{Paths.AutomationPath}/{id}");

            // 404: the automation is already gone.
            if (response.StatusCode != HttpStatusCode.NotFound)
                await EnsureStatus(response, HttpStatusCode.NoContent, where);
        }
    }

    // A published version can keep the devices of a deleted home, and nothing can reach them after that. It
    // can also refuse to delete a device with operations or dashboards, and an operation that a widget or a
    // tile uses, so they go one by one. Sharings of a device go with it.
    private static async Task DeleteDevices(HttpClient client, SweptHome home)
    {
        var where = $"home {home.Id} '{home.Name}'";

        await DeleteAll(client, where, $"{Paths.DevicesPath}?homeId={home.Id}&page=1&size={PageSize}", async deviceId =>
        {
            var device = $"{Paths.DevicesPath}/{deviceId}";

            // The default tile uses no operation.
            using (var patch = await client.PatchAsync(device, JsonContent.Create(new JsonObject { ["type"] = "Default" })))
                await EnsureStatus(patch, HttpStatusCode.NoContent, where);

            await DeleteAll(client, where, $"{Paths.DashboardsPathV2}/display?deviceId={deviceId}",
                id => Delete(client, $"{Paths.DashboardsPath}/{id}", where));
            await DeleteAll(client, where, $"{Paths.WidgetsPathV2}/display?deviceId={deviceId}&page=1&pageSize={PageSize}",
                id => Delete(client, $"{Paths.WidgetsPath}/{id}", where));
            await DeleteAll(client, where, $"{Paths.OperationsPath}/display?deviceId={deviceId}&page=1&size={PageSize}",
                id => Delete(client, $"{Paths.OperationsPath}/{id}", where));

            await Delete(client, device, where);
        });
    }

    // Lists the ids on the first page and deletes each, until the list is empty.
    private static async Task DeleteAll(HttpClient client, string where, string listPath, Func<Guid, Task> delete)
    {
        for (var round = 0; round < MaxRounds; round++)
        {
            List<Guid> ids;
            using (var response = await client.GetAsync(listPath))
            {
                ids = (await ReadList(response, $"GET {listPath} of {where}"))
                    .Select(item => item["id"]!.GetValue<Guid>())
                    .ToList();
            }

            if (ids.Count == 0)
                return;

            foreach (var id in ids)
                await delete(id);
        }

        throw new InvalidOperationException($"Failed to sweep {where}: GET {listPath} still lists items after {MaxRounds} rounds.");
    }

    private static async Task Delete(HttpClient client, string path, string where)
    {
        using var response = await client.DeleteAsync(path);
        await EnsureStatus(response, HttpStatusCode.NoContent, where);
    }

    private static async Task EnsureStatus(HttpResponseMessage response, HttpStatusCode expected, string where)
    {
        if (response.StatusCode == expected)
            return;

        var body = await response.Content.ReadAsStringAsync();
        throw new InvalidOperationException(
            $"Failed to sweep {where}: {response.RequestMessage?.Method} {response.RequestMessage?.RequestUri} answered {(int)response.StatusCode} {body}");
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
