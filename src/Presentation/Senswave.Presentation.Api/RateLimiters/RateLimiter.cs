using Microsoft.AspNetCore.RateLimiting;
using Microsoft.Extensions.Options;
using System.Threading.RateLimiting;

namespace Senswave.Api.RateLimiters;

/// <summary>
/// Limits requests by the IP address of the client. Each policy has its own limit.
/// </summary>
public static class RateLimiter
{
    public const string ModulePolicy = "Module";
    public const string AuthPolicy = "Auth";
    public const string PublicPolicy = "Public";

    private const string UnknownAddress = "unknown";

    public static IServiceCollection AddRateLimiters(this IServiceCollection services, IConfiguration configuration)
    {
        services.Configure<RateLimitersOptions>(configuration.GetSection(RateLimitersOptions.Name));

        return services.AddRateLimiter(options =>
        {
            options.RejectionStatusCode = StatusCodes.Status429TooManyRequests;
            options.OnRejected = AddRetryAfter;

            options.AddPolicy(ModulePolicy, context => GetPartition(context, x => x.Module));
            options.AddPolicy(AuthPolicy, context => GetPartition(context, x => x.Auth));
            options.AddPolicy(PublicPolicy, context => GetPartition(context, x => x.Public));
        });
    }

    private static RateLimitPartition<string> GetPartition(
        HttpContext context, Func<RateLimitersOptions, TokenBucketRateLimiterOptions> getLimit)
    {
        var options = context.RequestServices.GetRequiredService<IOptions<RateLimitersOptions>>().Value;

        return RateLimitPartition.GetTokenBucketLimiter(
            context.GetClientAddress() ?? UnknownAddress, _ => getLimit(options));
    }

    private static ValueTask AddRetryAfter(OnRejectedContext context, CancellationToken cancellationToken)
    {
        if (context.Lease.TryGetMetadata(MetadataName.RetryAfter, out var retryAfter))
            context.HttpContext.Response.Headers.RetryAfter = ((int)retryAfter.TotalSeconds).ToString();

        return ValueTask.CompletedTask;
    }
}
