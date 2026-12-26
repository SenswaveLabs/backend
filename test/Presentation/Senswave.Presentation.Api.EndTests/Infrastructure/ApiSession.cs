using System.Net.Http.Headers;
using Senswave.TestInfrastructure.TestSetup.Models.Common;

namespace Senswave.Presentation.Api.EndTests.Infrastructure;

/// <summary>
/// An HTTP client signed in as one account.
/// </summary>
public sealed class ApiSession : IDisposable
{
    // An access token is valid for 5 minutes. A test must have enough time left to finish with it.
    private static readonly TimeSpan MaxTokenAge = TimeSpan.FromMinutes(2);

    private DateTime _tokensReceivedAt;

    private ApiSession(HttpClient client, TestAccount account, AuthResponse tokens)
    {
        Client = client;
        Account = account;
        Use(tokens);
    }

    public HttpClient Client { get; }
    public TestAccount Account { get; }
    public string RefreshToken { get; private set; } = string.Empty;

    /// <summary>
    /// The current access token, for clients that do not send through <see cref="Client"/>, such as
    /// the live updates hub.
    /// </summary>
    public string AccessToken { get; private set; } = string.Empty;

    /// <summary>
    /// Signs in and accepts the current terms. Returns null when the API answers 401, for example
    /// when the account does not exist or its email is not confirmed.
    /// </summary>
    public static async Task<ApiSession?> TrySignIn(EnvironmentSettings settings, TestAccount account)
    {
        var client = EnvironmentFixture.CreateHttpClient(settings.ApiUrl);
        try
        {
            using var response = await client.PostAsJsonAsync(
                $"{Paths.AuthPath}/login",
                new { email = account.Email, password = account.Password });

            if (response.StatusCode == HttpStatusCode.Unauthorized)
            {
                client.Dispose();
                return null;
            }

            await EnsureSuccess(response, $"sign in as {account.Email}");
            var tokens = await ReadTokens(response);
            var session = new ApiSession(client, account, tokens);

            // Without consents the API refuses the other endpoints. A repeated call answers 204 too.
            using var consents = await client.PostAsync($"{Paths.UsersPath}/consents", null);
            await EnsureSuccess(consents, $"accept the terms as {account.Email}");

            return session;
        }
        catch
        {
            client.Dispose();
            throw;
        }
    }

    public async Task Refresh()
    {
        using var response = await Client.PostAsJsonAsync(
            $"{Paths.AuthPath}/refresh",
            new { refreshToken = RefreshToken });

        await EnsureSuccess(response, $"refresh the token of {Account.Email}");
        Use(await ReadTokens(response));
    }

    /// <summary>
    /// Refreshes the token when it is old. A run is longer than the lifetime of one token.
    /// </summary>
    public Task RefreshWhenOld() =>
        DateTime.UtcNow - _tokensReceivedAt < MaxTokenAge ? Task.CompletedTask : Refresh();

    public void Dispose() => Client.Dispose();

    private void Use(AuthResponse tokens)
    {
        Client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", tokens.AccessToken);
        AccessToken = tokens.AccessToken;
        RefreshToken = tokens.RefreshToken;
        _tokensReceivedAt = DateTime.UtcNow;
    }

    private static async Task<AuthResponse> ReadTokens(HttpResponseMessage response)
    {
        var tokens = await response.Content.ReadFromJsonAsync<AuthResponse>();
        if (tokens is null || string.IsNullOrEmpty(tokens.AccessToken) || string.IsNullOrEmpty(tokens.RefreshToken))
            throw new InvalidOperationException("The API answered without tokens.");

        return tokens;
    }

    private static async Task EnsureSuccess(HttpResponseMessage response, string what)
    {
        if (response.IsSuccessStatusCode)
            return;

        var body = await response.Content.ReadAsStringAsync();
        throw new InvalidOperationException($"Failed to {what}: {(int)response.StatusCode} {body}");
    }
}
