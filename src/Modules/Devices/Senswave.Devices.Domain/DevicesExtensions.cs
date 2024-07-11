using FluentValidation;
using Microsoft.Extensions.DependencyInjection;

namespace Senswave.Devices.Domain;

public static class DevicesExtensions
{
    public static IServiceCollection AddDevicesDomain(this IServiceCollection services)
    {
        var assembly = typeof(DevicesExtensions).Assembly;
        services.AddValidatorsFromAssembly(assembly);

        return services;
    }
}
