using FluentValidation;
using Microsoft.Extensions.DependencyInjection;
using Senswave.Devices.Application.Dashboards.Services;
using Senswave.Devices.Application.Devices.Services;
using Senswave.Devices.Application.Operations.Services;
using Senswave.Devices.Application.Widgets.Services;
using Senswave.Devices.Domain.Dashboards.Services;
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

        services.AddScoped<IOperationMessageAssembler, OperationMessageAssembler>();
        services.AddScoped<IOperationMessageProcessor, OperationMessageProcessor>();
        services.AddScoped<IOperationConfigurationValidator, OperationConfigurationValidator>();
        services.AddScoped<IOperationAccessService, OperationAccessService>();
        services.AddScoped<IOperationService, OperationService>();

        services.AddScoped<IDeviceTileValidator, DeviceTileValidator>();
        services.AddScoped<IDeviceTileValueAssembler, DeviceTileValueAssembler>();
        services.AddScoped<IDeviceTileInterpreter, DeviceTileInterpreter>();
        services.AddScoped<IDeviceAccessService, DeviceAccessService>();
        services.AddScoped<IDeviceService, DeviceService>();

        services.AddScoped<IDashboardAccessService, DashboardAccessService>();

        services.AddScoped<IWidgetConfigurationValidator, WidgetConfigurationValidator>();
        services.AddScoped<IWidgetActionService, WidgetActionService>();
        services.AddScoped<IWidgetInterpreter, WidgetInterpreter>();
        services.AddScoped<IWidgetAccessService, WidgetAccessService>();
        services.AddScoped<IWidgetService, WidgetService>();

        return services;
    }
}
