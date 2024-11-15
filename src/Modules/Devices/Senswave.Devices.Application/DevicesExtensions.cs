using FluentValidation;
using Microsoft.Extensions.DependencyInjection;
using Senswave.Devices.Application.Devices.Services;
using Senswave.Devices.Application.Operations.Services;
using Senswave.Devices.Application.Widgets.Services;
using Senswave.Devices.Domain.Devices.Services;
using Senswave.Devices.Domain.Operations.Services;
using Senswave.Devices.Domain.Widgets.Services;

namespace Senswave.Devices.Application;

public static class DevicesExtensions
{
    public static IServiceCollection AddDevicesApplication(this IServiceCollection services)
    {
        var assembly = typeof(DevicesExtensions).Assembly;
        services.AddMediatR(config => config.RegisterServicesFromAssembly(assembly));
        services.AddValidatorsFromAssembly(assembly);

        services.AddTransient<IOperationMessageAssembler, OperationMessageAssembler>();
        services.AddTransient<IOperationMessageProcessor, OperationMessageProcessor>();
        services.AddTransient<IOperationValidator, OperationValidator>();

        services.AddTransient<IDeviceTileValidator, DeviceTileValidator>();
        services.AddTransient<IDeviceTileDataAssembler, DeviceTileDataAssembler>();
        services.AddTransient<ISharingService, SharingService>();

        services.AddTransient<IWidgetConfigurationValidator, WidgetConfigurationValidator>();

        return services;
    }
}
