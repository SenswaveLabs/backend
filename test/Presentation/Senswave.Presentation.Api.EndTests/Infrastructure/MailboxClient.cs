namespace Senswave.Presentation.Api.EndTests.Infrastructure;

/// <summary>
/// Reads the messages that the API sent, from the API of smtp4dev.
/// <para>
/// <c>GET api/Messages?searchTerms={email}</c> answers
/// <c>{ "results": [ { "id", "to": [..], "receivedDate", "subject", .. } ], "rowCount", .. }</c>.
/// <c>GET api/Messages/{id}/html</c> answers the HTML body as text.
/// </para>
/// Times are compared with <c>receivedDate</c>, the clock of smtp4dev, so the clock of the test
/// machine does not matter.
/// </summary>
public sealed class MailboxClient(Uri mailboxUrl)
{
    /// <summary>
    /// The time smtp4dev received the newest message to <paramref name="email"/>, or null when there is none.
    /// </summary>
    public async Task<DateTimeOffset?> LatestReceivedDate(string email)
    {
        using var client = EnvironmentFixture.CreateHttpClient(mailboxUrl);

        var messages = await MessagesTo(client, email);
        return messages.Count == 0 ? null : messages[0].ReceivedDate;
    }

    /// <summary>
    /// Waits for a confirmation message to <paramref name="email"/>. When <paramref name="receivedAfter"/>
    /// is set, only messages received after it count, so an older message cannot be taken by mistake.
    /// </summary>
    public async Task<(string UserId, string Code)> WaitForConfirmation(
        string email,
        TimeSpan timeout,
        DateTimeOffset? receivedAfter = null)
    {
        using var client = EnvironmentFixture.CreateHttpClient(mailboxUrl);

        var found = await Poll.Until(
            async () => await FindConfirmation(client, email, receivedAfter),
            timeout,
            $"a confirmation message to {email} in {mailboxUrl}");

        return (found.UserId, found.Code);
    }

    private static async Task<Confirmation?> FindConfirmation(HttpClient client, string email, DateTimeOffset? receivedAfter)
    {
        var messages = await MessagesTo(client, email);

        foreach (var message in messages.Where(message => receivedAfter is null || message.ReceivedDate > receivedAfter))
        {
            var html = await client.GetStringAsync($"api/Messages/{message.Id}/html");
            if (ConfirmationLink.Find(html) is { } link)
                return new Confirmation(link.UserId, link.Code);
        }

        return null;
    }

    // The messages to exactly this address, the newest first. searchTerms also matches parts of addresses.
    private static async Task<List<Message>> MessagesTo(HttpClient client, string email)
    {
        var list = await client.GetFromJsonAsync<JsonObject>($"api/Messages?searchTerms={Uri.EscapeDataString(email)}");
        var results = list?["results"]?.AsArray() ?? [];

        return results
            .OfType<JsonObject>()
            .Where(message => message["to"]?.AsArray()
                .Any(to => string.Equals(to?.GetValue<string>(), email, StringComparison.OrdinalIgnoreCase)) == true)
            .Select(message => new Message(
                message["id"]?.GetValue<string>() ?? string.Empty,
                message["receivedDate"]?.GetValue<DateTimeOffset>() ?? DateTimeOffset.MinValue))
            .Where(message => message.Id.Length > 0)
            .OrderByDescending(message => message.ReceivedDate)
            .ToList();
    }

    private sealed record Message(string Id, DateTimeOffset ReceivedDate);

    private sealed record Confirmation(string UserId, string Code);
}
