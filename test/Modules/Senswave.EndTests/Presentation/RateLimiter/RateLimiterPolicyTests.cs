using Microsoft.AspNetCore.RateLimiting;
using Microsoft.AspNetCore.Routing;
using Microsoft.Extensions.DependencyInjection;
using Senswave.TestInfrastructure.TestEnvironments.Limit;
using Policies = Senswave.Api.RateLimiters.RateLimiter;

namespace Senswave.EndTests.Presentation.RateLimiter;

[Collection("Limits E2E Tests Collection")]
[Trait("Collection", "LimitsEndTests")]
public class RateLimiterPolicyTests(LimitTestEnvironment factory) : LimitFeatureTest(factory)
{
    [Theory]
    [InlineData("/auth/login", Policies.AuthPolicy)]
    [InlineData("/auth/login/google", Policies.AuthPolicy)]
    [InlineData("/auth/register", Policies.AuthPolicy)]
    [InlineData("/auth/confirmEmail", Policies.AuthPolicy)]
    [InlineData("/auth/forgotPassword", Policies.AuthPolicy)]
    [InlineData("api/version", Policies.PublicPolicy)]
    [InlineData("/legal/terms", Policies.PublicPolicy)]
    [InlineData("/users/settings", Policies.ModulePolicy)]
    public void Endpoint_UsesPolicyOfItsGroup(string path, string policy)
    {
        // Act
        var policies = Factory.Services.GetRequiredService<EndpointDataSource>().Endpoints
            .OfType<RouteEndpoint>()
            .Where(x => x.RoutePattern.RawText!.EndsWith(path, StringComparison.OrdinalIgnoreCase))
            .Select(x => x.Metadata.GetMetadata<EnableRateLimitingAttribute>()?.PolicyName)
            .ToList();

        // Assert
        Assert.NotEmpty(policies);
        Assert.All(policies, x => Assert.Equal(policy, x));
    }
}
