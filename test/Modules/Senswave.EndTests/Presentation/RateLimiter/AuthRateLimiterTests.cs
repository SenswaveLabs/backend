using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Options;
using Senswave.Api.RateLimiters;
using Senswave.TestInfrastructure.TestEnvironments.Limit;
using System.Text.Json.Nodes;

namespace Senswave.EndTests.Presentation.RateLimiter;

[Collection("Limits E2E Tests Collection")]
[Trait("Collection", "LimitsEndTests")]
public class AuthRateLimiterTests(LimitTestEnvironment factory) : LimitFeatureTest(factory)
{
    [Fact]
    public async Task RateLimiterWorks()
    {
        // Arrange 
        var path = "api/v1/auth/login";
        var content = new JsonObject
        {
            ["email"] = "email@gmail.com",
            ["password"] = "Valid123!234234",
        }.Serialize();

        using var host = CreateHostWithDefaultRateLimits();
        var client = host.CreateClient();
        using var scope = host.Services.CreateScope();
        var options = scope.ServiceProvider.GetRequiredService<IOptions<RateLimitersOptions>>().Value.Auth;

        // Act
        var response = await client.PostAsync(path, content);
        var ctt = await response.Content.ReadAsStringAsync();

        for (var i = 0; i < options.TokenLimit * 5; i++)
        {
            response = await client.PostAsync(path, content);
        }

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
        var options = scope.ServiceProvider.GetRequiredService<IOptions<RateLimitersOptions>>().Value.Auth;

        var path = "api/v1/auth/login";
        var content = new JsonObject
        {
            ["email"] = "email@gmail.com",
            ["password"] = "Valid123!234234",
        }.Serialize();

        // Act
        var blockResponse = await client.PostAsync(path, content);
        var ctt = await blockResponse.Content.ReadAsStringAsync();

        for (var i = 0; i < options.TokenLimit * 5; i++)
        {
            blockResponse = await client.PostAsync(path, content);
        }

        var sleepTime = options.ReplenishmentPeriod + TimeSpan.FromSeconds(1);
        await Task.Delay(sleepTime);

        var workingResponse = await client.PostAsync(path, content);

        // Assert
        Assert.Equal(HttpStatusCode.TooManyRequests, blockResponse.StatusCode);
        Assert.NotEqual(HttpStatusCode.TooManyRequests, workingResponse.StatusCode);
    }
}
