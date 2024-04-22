using FluentValidation;
using Microsoft.Extensions.DependencyInjection;

namespace Senswave.Devices.Application;

public static class DevicesExtensions
{
    public static IServiceCollection AddDevicesApplication(this IServiceCollection services)
    {
        var assembly = typeof(DevicesExtensions).Assembly;
        services.AddMediatR(config => config.RegisterServicesFromAssembly(assembly));
        services.AddValidatorsFromAssembly(assembly);

        return services;
    }
}
