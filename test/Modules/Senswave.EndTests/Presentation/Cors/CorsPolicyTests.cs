using Microsoft.AspNetCore.Cors.Infrastructure;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Options;
using Senswave.Api.Cors;

namespace Senswave.EndTests.Presentation.Cors;

[Trait("Collection", "UnitTests")]
public sealed class CorsPolicyTests
{
    [Fact]
    public void SignalRPreflight_AllowsCredentialsFromConfiguredOrigin()
    {
        const string origin = "https://next-dev-web.senswave.net";
        var configuration = new ConfigurationBuilder().AddInMemoryCollection(new Dictionary<string, string?>
        {
            ["Cors:Enabled"] = "true",
            ["Cors:AllowedOrigins:0"] = origin
        }).Build();
        var services = new ServiceCollection();
        services.AddLogging();
        CorsExtensions.AddCors(services, configuration);

        using var provider = services.BuildServiceProvider();
        var policy = provider.GetRequiredService<IOptions<CorsOptions>>().Value.GetPolicy("SenswaveWebsitePolicy");
        Assert.NotNull(policy);
        Assert.Contains("X-Correlation-Id", policy.ExposedHeaders);

        var context = new DefaultHttpContext();
        context.Request.Method = "OPTIONS";
        context.Request.Headers["Origin"] = origin;
        context.Request.Headers["Access-Control-Request-Method"] = "POST";
        context.Request.Headers["Access-Control-Request-Headers"] = "authorization,x-requested-with,x-signalr-user-agent";

        var cors = provider.GetRequiredService<ICorsService>();
        var result = cors.EvaluatePolicy(context, policy);
        cors.ApplyResult(result, context.Response);

        Assert.Equal(origin, context.Response.Headers["Access-Control-Allow-Origin"].ToString());
        Assert.Equal("true", context.Response.Headers["Access-Control-Allow-Credentials"].ToString());
        Assert.Contains("POST", context.Response.Headers["Access-Control-Allow-Methods"].ToString());
        Assert.Contains("authorization", context.Response.Headers["Access-Control-Allow-Headers"].ToString());
    }
}
