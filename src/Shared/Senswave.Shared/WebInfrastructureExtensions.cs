using Microsoft.Extensions.DependencyInjection;
using Senswave.Abstractions.Cryptography;
using Senswave.Shared.Cryptography;

namespace Senswave.Shared;

public static class WebInfrastructureExtensions
{
    public static IServiceCollection AddWebInfrastructure(this IServiceCollection services)
    {
        services.AddScoped<IPasswordHashingService, SimplePasswordHasherService>();

        return services;
    }
}
