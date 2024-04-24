using FluentValidation;
using Microsoft.Extensions.DependencyInjection;
using Senswave.Devices.Application.Operations.Services.Interpreters;
using Senswave.Devices.Domain.Operations.Services;

namespace Senswave.Devices.Application;

public static class DevicesExtensions
{
    public static IServiceCollection AddDevicesApplication(this IServiceCollection services)
    {
        var assembly = typeof(DevicesExtensions).Assembly;
        services.AddMediatR(config => config.RegisterServicesFromAssembly(assembly));
        services.AddValidatorsFromAssembly(assembly);

        services.AddTransient<IOperationInterpreter, OperationInterpreter>();
        services.AddTransient<IMessageProcessor, SimpleMessageProcessor>();

        return services;
    }
}
