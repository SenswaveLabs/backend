namespace Senswave.Presentation.Api.EndTests.Infrastructure;

/// <summary>
/// Reads the messages that the API sent, from the API of smtp4dev.
/// <para>
/// <c>GET api/Messages?searchTerms={email}</c> answers
/// <c>{ "results": [ { "id", "to": [..], "receivedDate", "subject", .. } ], "rowCount", .. }</c>.
/// <c>GET api/Messages/{id}/html</c> answers the HTML body as text.
/// </para>
/// </summary>
public sealed class MailboxClient(Uri mailboxUrl)
{
    public async Task<(string UserId, string Code)> WaitForConfirmation(string email, TimeSpan timeout)
    {
        using var client = EnvironmentFixture.CreateHttpClient(mailboxUrl);

        var found = await Poll.Until(
            async () => await FindConfirmation(client, email),
            timeout,
            $"a confirmation message to {email} in {mailboxUrl}");

        return (found.UserId, found.Code);
    }

    private static async Task<Confirmation?> FindConfirmation(HttpClient client, string email)
    {
        var list = await client.GetFromJsonAsync<JsonObject>($"api/Messages?searchTerms={Uri.EscapeDataString(email)}");
        var messages = list?["results"]?.AsArray() ?? [];

        // The newest message first: every confirmation message of the account stays valid.
        var ids = messages
            .OfType<JsonObject>()
            .Where(message => message["to"]?.AsArray()
                .Any(to => string.Equals(to?.GetValue<string>(), email, StringComparison.OrdinalIgnoreCase)) == true)
            .OrderByDescending(message => message["receivedDate"]?.GetValue<DateTimeOffset>())
            .Select(message => message["id"]?.GetValue<string>())
            .OfType<string>();

        foreach (var id in ids)
        {
            var html = await client.GetStringAsync($"api/Messages/{id}/html");
            if (ConfirmationLink.Find(html) is { } link)
                return new Confirmation(link.UserId, link.Code);
        }

        return null;
    }

    private sealed record Confirmation(string UserId, string Code);
}
