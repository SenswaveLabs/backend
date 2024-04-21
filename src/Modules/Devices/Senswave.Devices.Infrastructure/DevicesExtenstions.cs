using Microsoft.Extensions.DependencyInjection;

namespace Senswave.Devices.Infrastructure;

public static class DevicesExtenstions
{
    public static IServiceCollection AddDevicesInfrastructure(this IServiceCollection services)
    {
        services.AddDbContext<DevicesContext>();

        return services;
    }
}
