using System.Net.Http.Headers;
using System.Text;

namespace Senswave.TestInfrastructure.Fixtures.MessageBus;

/// <summary>
/// Creates and deletes RabbitMQ virtual hosts through the management API.
/// Each test host gets its own virtual host, so hosts that run in parallel in one test process
/// do not consume each other's messages (issue 240).
/// </summary>
internal static class RabbitMqVirtualHosts
{
    private static readonly HttpClient Http = new() { Timeout = TimeSpan.FromSeconds(10) };

    public static async Task<string> CreateAsync(Uri managementUri, string username, string password)
    {
        var name = $"test-{Guid.NewGuid():N}";

        const string fullAccess = /*lang=json,strict*/ """{"configure":".*","write":".*","read":".*"}""";
        var permissionsPath = $"api/permissions/{name}/{Uri.EscapeDataString(username)}";

        await SendAsync(HttpMethod.Put, managementUri, $"api/vhosts/{name}", username, password, content: null);
        await SendAsync(HttpMethod.Put, managementUri, permissionsPath, username, password, fullAccess);

        return name;
    }

    public static Task DeleteAsync(Uri managementUri, string username, string password, string name)
        => SendAsync(HttpMethod.Delete, managementUri, $"api/vhosts/{name}", username, password, content: null);

    private static async Task SendAsync(HttpMethod method, Uri managementUri, string path, string username, string password, string? content)
    {
        using var request = new HttpRequestMessage(method, new Uri(managementUri, path));
        request.Headers.Authorization = new AuthenticationHeaderValue(
            "Basic", Convert.ToBase64String(Encoding.UTF8.GetBytes($"{username}:{password}")));

        if (content is not null)
            request.Content = new StringContent(content, Encoding.UTF8, "application/json");

        using var response = await Http.SendAsync(request);

        if (!response.IsSuccessStatusCode)
        {
            var body = await response.Content.ReadAsStringAsync();
            throw new InvalidOperationException($"RabbitMQ management call {method} {path} failed with {(int)response.StatusCode}: {body}");
        }
    }
}
