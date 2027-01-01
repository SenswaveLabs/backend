namespace Senswave.Presentation.Api.EndTests.Infrastructure;

/// <summary>
/// The MQTT client that the worker keeps for a broker, as <c>GET .../brokers/{id}/clients</c>
/// reports it in <c>connectionStatus</c>. The worker answers <c>Working</c> while the client is
/// connected and <c>NotStarted</c> when it has no client; <c>Restarting</c> and <c>Stopped</c> are
/// states in between.
/// </summary>
public static class BrokerClients
{
    public const string Connected = "Working";
    public const string NoClient = "NotStarted";

    // The worker still has the client, but it lost the connection and does not reconnect by itself.
    public const string ConnectionLost = "Stopped";

    public static readonly TimeSpan Timeout = TimeSpan.FromSeconds(60);

    /// <summary>
    /// Waits until the client of the broker reports <paramref name="expected"/>. The error names the
    /// last status it saw, and <paramref name="note"/> when given.
    /// </summary>
    public static async Task WaitForStatus(HttpClient client, Guid brokerId, string expected, string? note = null)
    {
        var last = "no answer yet";
        try
        {
            await Poll.Until(
                async () =>
                {
                    using var response = await client.GetAsync(Paths.ClientsPath(brokerId));
                    var body = await response.Content.ReadAsStringAsync();
                    if (response.StatusCode != HttpStatusCode.OK)
                    {
                        last = $"{(int)response.StatusCode} {body}";
                        return false;
                    }

                    last = JsonNode.Parse(body)?["connectionStatus"]?.GetValue<string>() ?? body;
                    return last == expected;
                },
                Timeout,
                $"the client of broker {brokerId} to report {expected}");
        }
        catch (TimeoutException exception)
        {
            throw new TimeoutException($"{exception.Message} The last status was: {last}.{note}", exception);
        }
    }

    /// <summary>
    /// Stops the client of the broker when one runs and waits until the worker no longer has it.
    /// Returns false when the broker is gone.
    /// </summary>
    public static async Task<bool> StopIfRunning(HttpClient client, Guid brokerId)
    {
        string? note = null;
        using (var stop = await client.DeleteAsync(Paths.ClientsPath(brokerId)))
        {
            // 204: stopped. 400: no client runs. 404: the broker is gone.
            if (stop.StatusCode == HttpStatusCode.NotFound)
                return false;

            var body = await stop.Content.ReadAsStringAsync();
            if (stop.StatusCode is not (HttpStatusCode.NoContent or HttpStatusCode.BadRequest))
            {
                throw new InvalidOperationException(
                    $"DELETE {Paths.ClientsPath(brokerId)} answered {(int)stop.StatusCode}: {body}");
            }

            // A 400 is taken as "no client runs"; its body shows the cause when it was not that.
            if (stop.StatusCode == HttpStatusCode.BadRequest)
                note = $" The stop request answered 400: {body}";
        }

        await WaitForStatus(client, brokerId, NoClient, note);
        return true;
    }

    /// <summary>
    /// Stops the client of the broker when one runs, then deletes the broker. A broker that is
    /// already gone is not an error. The API stops the client and detaches the home by itself; the
    /// stop here is for a published version that refuses such a delete, as the upgrade tests meet.
    /// </summary>
    public static async Task DeleteBroker(HttpClient client, Guid brokerId)
    {
        if (!await StopIfRunning(client, brokerId))
            return;

        var path = $"{Paths.BrokersPath}/{brokerId}";
        using var delete = await client.DeleteAsync(path);
        if (delete.StatusCode is HttpStatusCode.NoContent or HttpStatusCode.NotFound)
            return;

        var deleteBody = await delete.Content.ReadAsStringAsync();
        throw new InvalidOperationException($"DELETE {path} answered {(int)delete.StatusCode}: {deleteBody}");
    }
}
