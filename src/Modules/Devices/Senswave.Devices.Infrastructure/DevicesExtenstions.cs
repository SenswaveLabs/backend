using MassTransit.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Senswave.Devices.Domain.Dashboards.Repositories;
using Senswave.Devices.Domain.Devices.Repositories;
using Senswave.Devices.Domain.Devices.Services;
using Senswave.Devices.Domain.Operations.Repositories;
using Senswave.Devices.Domain.Widgets.Repositories;
using Senswave.Devices.Infrastructure.Dashboards.Repositories;
using Senswave.Devices.Infrastructure.Devices.Consumers;
using Senswave.Devices.Infrastructure.Devices.Repositories;
using Senswave.Devices.Infrastructure.Operations.Consumers;
using Senswave.Devices.Infrastructure.Operations.Repositories;

namespace Senswave.Devices.Infrastructure;

public static class DevicesExtenstions
{
    public static IServiceCollection AddDevicesInfrastructure(this IServiceCollection services)
    {
        services.AddDbContext<DevicesContext>();

        services.AddScoped<IDashboardsQueryRespository, DashboardsQueryRepository>();
        services.AddScoped<IWidgetQueryRepository, WidgetQueryRepository>();
        services.AddScoped<IDevicesQueryRepository, DevicesQueryRepository>();
        services.AddScoped<IConsumersOperationRepository, ConsumerOperationRepository>();
        services.AddScoped<IDeviceCommandRepository, DevicesCommandRepository>();
        services.AddScoped<IOperationCommandRepository, OperationCommandRepository>();
        services.AddScoped<IDashboardCommandRepository, DashboardCommandRepository>();
        services.AddScoped<IWidgetCommandRepository, WidgetCommandRepository>();
        services.AddScoped<IOperationQueryRepository, OperationRepository>();
        services.AddScoped<IOperationValueCleanupRepository, OperationValueClenaupRepository>();
        services.AddScoped<IDeviceSharingRepository, DeviceSharingRepository>();
            
        services.RegisterConsumer<MessageForProcessingConsumer>();
        services.RegisterConsumer<DevicesInHomeConsumer>();

        return services;
    }
}
