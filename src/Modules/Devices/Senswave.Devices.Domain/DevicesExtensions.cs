 using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Senswave.Devices.Domain.Devices.Options;

namespace Senswave.Devices.Domain;

public static class DevicesExtensions
{
    public static IServiceCollection AddDevicesDomain(this IServiceCollection services, IConfiguration configuration)
    {
        services.Configure<DevicesOptions>(configuration.GetSection(DevicesOptions.SectionName));

        return services;
    }
}
