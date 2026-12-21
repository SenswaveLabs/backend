namespace Senswave.Presentation.Api.EndTests.Infrastructure;

/// <summary>
/// Waits until the environment is ready and signs in the three fixed accounts. When an account
/// cannot sign in and a mailbox is set, it registers the account and confirms its email first.
/// The three accounts take the roles owner, guest and intruder in turn, a test class at a time,
/// because the API limits the requests of each account and most requests come from the owner.
/// </summary>
public sealed class EnvironmentFixture : IAsyncLifetime
{
    private static readonly TimeSpan ConfirmationTimeout = TimeSpan.FromSeconds(60);

    public EnvironmentSettings Settings { get; private set; } = null!;
    public ApiSession Owner { get; private set; } = null!;
    public ApiSession Guest { get; private set; } = null!;
    public ApiSession Intruder { get; private set; } = null!;

    private readonly Dictionary<Type, TestRoles> _roles = [];

    // The time a request may take on top of the waits of RateLimitHandler, for the sends themselves.
    private static readonly TimeSpan SendAllowance = TimeSpan.FromSeconds(60);

    /// <summary>
    /// The one way to build an HTTP client in this project: it retries on 429 and does not follow
    /// redirects, because <c>confirmEmail</c> can answer 302. The timeout covers all the waits of
    /// <see cref="RateLimitHandler"/>; the default of 100 s would cancel them and hide the last 429.
    /// </summary>
    public static HttpClient CreateHttpClient(Uri baseAddress) =>
        new(new RateLimitHandler(new SocketsHttpHandler { AllowAutoRedirect = false }))
        {
            BaseAddress = baseAddress,
            Timeout = RateLimitHandler.MaxTotalWait + SendAllowance,
        };

    public HttpClient CreateAnonymousClient() => CreateHttpClient(Settings.ApiUrl);

    /// <summary>
    /// The roles as the settings name them. For a test that needs the same account in the same
    /// role in every run, such as the two phases of the upgrade test.
    /// </summary>
    public TestRoles FixedRoles => new(Owner, Guest, Intruder);

    /// <summary>
    /// The roles for the tests of <paramref name="testClass"/>. Each new class gets the next
    /// rotation of the three accounts, and all tests of a class share it.
    /// </summary>
    public TestRoles RolesFor(Type testClass)
    {
        if (_roles.TryGetValue(testClass, out var roles))
            return roles;

        ApiSession[] sessions = [Owner, Guest, Intruder];
        var shift = _roles.Count % sessions.Length;
        roles = new TestRoles(
            sessions[shift],
            sessions[(shift + 1) % sessions.Length],
            sessions[(shift + 2) % sessions.Length]);

        _roles.Add(testClass, roles);
        return roles;
    }

    public async Task InitializeAsync()
    {
        Settings = EnvironmentSettings.Load();

        await WaitUntilReady();

        Owner = await SignIn(Settings.Owner);
        Guest = await SignIn(Settings.Guest);
        Intruder = await SignIn(Settings.Intruder);

        // Homes and brokers that a stopped run left behind. Each account can own such homes,
        // because the roles rotate. The upgrade tests keep their own prefix and data.
        foreach (var session in new[] { Owner, Guest, Intruder })
            await Sweeper.DeleteByPrefix(session.Client, Settings.RunPrefix);
    }

    public Task DisposeAsync()
    {
        Owner?.Dispose();
        Guest?.Dispose();
        Intruder?.Dispose();

        return Task.CompletedTask;
    }

    public async Task RegisterAndConfirm(TestAccount account)
    {
        if (Settings.MailboxUrl is null)
            throw new InvalidOperationException($"Cannot register {account.Email}: SENSWAVE_MAILBOX_URL is not set.");

        using var client = CreateAnonymousClient();
        var mailbox = new MailboxClient(Settings.MailboxUrl);

        // A new registration sends a new message: only a message newer than this one counts.
        var latestBefore = await mailbox.LatestReceivedDate(account.Email);

        using var register = await client.PostAsJsonAsync(
            $"{Paths.AuthPathV2}/register",
            new { email = account.Email, password = account.Password });

        // An account that a run registered but did not confirm already has a message in the mailbox.
        var body = await register.Content.ReadAsStringAsync();
        var alreadyRegistered = register.StatusCode == HttpStatusCode.BadRequest
            && body.Contains("DuplicateUserName", StringComparison.Ordinal);

        if (!register.IsSuccessStatusCode && !alreadyRegistered)
            throw new InvalidOperationException($"Failed to register {account.Email}: {(int)register.StatusCode} {body}");

        var (userId, code) = await mailbox.WaitForConfirmation(
            account.Email,
            ConfirmationTimeout,
            alreadyRegistered ? null : latestBefore ?? DateTimeOffset.MinValue);

        using var confirm = await client.GetAsync(
            $"{Paths.AuthPathV2}/confirmEmail?userId={Uri.EscapeDataString(userId)}&code={Uri.EscapeDataString(code)}");

        if (confirm.StatusCode is not (HttpStatusCode.OK or HttpStatusCode.Found))
        {
            var confirmBody = await confirm.Content.ReadAsStringAsync();
            throw new InvalidOperationException(
                $"Failed to confirm {account.Email}: {(int)confirm.StatusCode} {confirmBody}");
        }
    }

    private async Task WaitUntilReady()
    {
        using var client = CreateHttpClient(Settings.ApiUrl);

        if (Settings.HealthUrl is { } healthUrl)
        {
            await Poll.Until(
                () => IsHealthy(client, healthUrl),
                Settings.ReadyTimeout,
                $"{healthUrl} to report Healthy");
        }
        else
        {
            await Poll.Until(
                () => Answers200(client, new Uri(Settings.ApiUrl, "api/version")),
                Settings.ReadyTimeout,
                $"{Settings.ApiUrl}api/version to answer 200");
        }
    }

    private static async Task<bool> IsHealthy(HttpClient client, Uri healthUrl)
    {
        try
        {
            using var response = await client.GetAsync(healthUrl);
            if (response.StatusCode != HttpStatusCode.OK)
                return false;

            var body = await response.Content.ReadFromJsonAsync<JsonObject>();
            return body?["status"]?.GetValue<string>() == "Healthy";
        }
        catch (Exception exception) when (exception is HttpRequestException or TaskCanceledException or JsonException)
        {
            return false;
        }
    }

    private static async Task<bool> Answers200(HttpClient client, Uri url)
    {
        try
        {
            using var response = await client.GetAsync(url);
            return response.StatusCode == HttpStatusCode.OK;
        }
        catch (Exception exception) when (exception is HttpRequestException or TaskCanceledException)
        {
            return false;
        }
    }

    private async Task<ApiSession> SignIn(TestAccount account)
    {
        var session = await ApiSession.TrySignIn(Settings, account);
        if (session is not null)
            return session;

        if (Settings.MailboxUrl is null)
            throw new InvalidOperationException($"Account {account.Email} cannot sign in and SENSWAVE_MAILBOX_URL is not set.");

        await RegisterAndConfirm(account);

        return await ApiSession.TrySignIn(Settings, account)
            ?? throw new InvalidOperationException($"Account {account.Email} cannot sign in after it was registered and confirmed.");
    }
}
