using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Options;
using Senswave.Api.RateLimiters.User;
using Senswave.TestInfrastructure.Helpers;
using Senswave.TestInfrastructure.TestEnvironments.Limit;

namespace Senswave.EndTests.Presentation.RateLimiter;

[Collection("Limits E2E Tests Collection")]
[Trait("Collection", "LimitsEndTests")]
public class UserRateLimiterTests(LimitTestEnvironment factory) : LimitFeatureTest(factory)
{
    [Fact]
    public async Task RateLimiterWorks()
    {
        // Arrange 
        var client = CreateClient();

        using var scope = Factory.Server.Services.CreateScope();
        var options = scope.ServiceProvider.GetRequiredService<IOptions<UserRateLimiterOptions>>();

        // Act
        await AuthorizeClientAsAdmin(client);
        // The rate limiter runs before the endpoint, so the broker does not have to exist.
        // Creating one would count against the broker limit that the other limit tests share.
        var brokerId = Guid.NewGuid();

        var response = await SendUntilRejected(client, brokerId, options.Value);

        // Assert
        Assert.Equal(HttpStatusCode.TooManyRequests, response.StatusCode);
    }

    [Fact]
    public async Task RateLimiterRefreshesTokens()
    {
        // Arrange 
        var client = CreateClient();

        using var scope = Factory.Server.Services.CreateScope();
        var options = scope.ServiceProvider.GetRequiredService<IOptions<UserRateLimiterOptions>>();

        // Act
        await AuthorizeClientAsAdmin(client);
        // The rate limiter runs before the endpoint, so the broker does not have to exist.
        // Creating one would count against the broker limit that the other limit tests share.
        var brokerId = Guid.NewGuid();

        var response = await SendUntilRejected(client, brokerId, options.Value);

        // Assert
        Assert.Equal(HttpStatusCode.TooManyRequests, response.StatusCode);

        // The first token comes back after a fraction of the period, so the test does not sleep
        // for the whole period.
        await Wait.Until(
            async token =>
            {
                var retry = await client.GetAsync(Paths.ClientsPath(brokerId), token);
                return retry.StatusCode != HttpStatusCode.TooManyRequests;
            },
            "the rate limiter to accept requests again",
            options.Value.ReplenishmentPeriod + TimeSpan.FromSeconds(5));
    }

    /// <summary>
    /// Sends bursts of requests until the rate limiter rejects one, and returns the rejected response.
    /// The bucket refills all the time, not once per period, so a fixed number of requests one
    /// after another is not enough on a slow run: tokens come back while the test sends.
    /// A burst of more requests than the bucket holds empties it faster than it refills.
    /// </summary>
    private static async Task<HttpResponseMessage> SendUntilRejected(
        HttpClient client, Guid brokerId, UserRateLimiterOptions options)
    {
        var path = Paths.ClientsPath(brokerId);

        return await Wait.For(
            async token =>
            {
                var burst = Enumerable.Range(0, options.TokenLimit + 1)
                    .Select(_ => client.GetAsync(path, token));

                var responses = await Task.WhenAll(burst);

                return responses.FirstOrDefault(x => x.StatusCode == HttpStatusCode.TooManyRequests);
            },
            "the rate limiter to reject a request",
            options.ReplenishmentPeriod);
    }
}
