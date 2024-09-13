using FluentValidation;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Senswave.Devices.Domain.Operations.Options;

namespace Senswave.Devices.Domain;

public static class DevicesExtensions
{
    public static IServiceCollection AddDevicesDomain(this IServiceCollection services, IConfiguration configuration)
    {
        var assembly = typeof(DevicesExtensions).Assembly;
        services.AddValidatorsFromAssembly(assembly);

        services.Configure<OperationOptions>(configuration.GetSection(OperationOptions.SectionName));

        return services;
    }
}
