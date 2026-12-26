using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Options;
using Senswave.Api.RateLimiters;
using Senswave.TestInfrastructure.Helpers;
using Senswave.TestInfrastructure.TestEnvironments.Limit;
using System.Threading.RateLimiting;

namespace Senswave.EndTests.Presentation.RateLimiter;

[Collection("Limits E2E Tests Collection")]
[Trait("Collection", "LimitsEndTests")]
public class ModuleRateLimiterTests(LimitTestEnvironment factory) : LimitFeatureTest(factory)
{
    [Fact]
    public async Task RateLimiterWorks()
    {
        // Arrange 
        using var host = CreateHostWithDefaultRateLimits();
        var client = host.CreateClient();

        using var scope = host.Services.CreateScope();
        var options = scope.ServiceProvider.GetRequiredService<IOptions<RateLimitersOptions>>().Value.Module;

        // Act
        await AuthorizeClientAsAdmin(client);
        // The rate limiter runs before the endpoint, so the broker does not have to exist.
        // Creating one would count against the broker limit that the other limit tests share.
        var brokerId = Guid.NewGuid();

        var response = await SendUntilRejected(client, brokerId, options);

        // Assert
        Assert.Equal(HttpStatusCode.TooManyRequests, response.StatusCode);
    }

    [Fact]
    public async Task RateLimiterRefreshesTokens()
    {
        // Arrange 
        using var host = CreateHostWithDefaultRateLimits();
        var client = host.CreateClient();

        using var scope = host.Services.CreateScope();
        var options = scope.ServiceProvider.GetRequiredService<IOptions<RateLimitersOptions>>().Value.Module;

        // Act
        await AuthorizeClientAsAdmin(client);
        // The rate limiter runs before the endpoint, so the broker does not have to exist.
        // Creating one would count against the broker limit that the other limit tests share.
        var brokerId = Guid.NewGuid();

        var response = await SendUntilRejected(client, brokerId, options);

        // Assert
        Assert.Equal(HttpStatusCode.TooManyRequests, response.StatusCode);

        await Wait.Until(
            async token =>
            {
                var retry = await client.GetAsync(Paths.ClientsPath(brokerId), token);
                return retry.StatusCode != HttpStatusCode.TooManyRequests;
            },
            "the rate limiter to accept requests again",
            options.ReplenishmentPeriod + TimeSpan.FromSeconds(5));
    }

    /// <summary>
    /// The bucket refills all the time, not once per period, so a fixed number of requests one
    /// after another is not enough on a slow run: tokens come back while the test sends.
    /// </summary>
    private static async Task<HttpResponseMessage> SendUntilRejected(
        HttpClient client, Guid brokerId, TokenBucketRateLimiterOptions options)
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
