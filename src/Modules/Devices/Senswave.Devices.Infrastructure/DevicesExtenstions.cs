using MassTransit.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Senswave.Devices.Domain.Dashboards.Repositories;
using Senswave.Devices.Domain.Devices.Repositories;
using Senswave.Devices.Domain.Devices.Services;
using Senswave.Devices.Domain.Operations.Repositories;
using Senswave.Devices.Domain.ShareDevices.Repositories;
using Senswave.Devices.Domain.Widgets.Repositories;
using Senswave.Devices.Infrastructure.Dashboards.Repositories;
using Senswave.Devices.Infrastructure.Devices.Consumers;
using Senswave.Devices.Infrastructure.Devices.Repositories;
using Senswave.Devices.Infrastructure.Operations.Consumers;
using Senswave.Devices.Infrastructure.Operations.Repositories;
using Senswave.Devices.Infrastructure.ShareDevices.Repositories;
using Senswave.Devices.Infrastructure.Widgets.Repositories;

namespace Senswave.Devices.Infrastructure;

public static class DevicesExtenstions
{
    public static IServiceCollection AddDevicesInfrastructure(this IServiceCollection services)
    {
        services.AddDbContext<DevicesContext>();

        services.AddScoped<IDashboardsQueryRespository, DashboardsQueryRepository>();
        services.AddScoped<IWidgetQueryRepository, WidgetQueryRepository>();
        services.AddScoped<IDevicesQueryRepository, DevicesQueryRepository>();
        services.AddScoped<IDeviceCommandRepository, DevicesCommandRepository>();
        services.AddScoped<IOperationCommandRepository, OperationCommandRepository>();
        services.AddScoped<IDashboardCommandRepository, DashboardCommandRepository>();
        services.AddScoped<IWidgetCommandRepository, WidgetCommandRepository>();
        services.AddScoped<IOperationQueryRepository, OperationRepository>();
        services.AddScoped<IOperationCleanupRepository, OperationValueClenaupRepository>();
        services.AddScoped<IDeviceSharingRepository, DeviceSharingRepository>();

        services.RegisterConsumer<LastOperationValueConsumer>();
        services.RegisterConsumer<MessageForProcessingConsumer>();
        services.RegisterConsumer<DevicesInHomeConsumer>();
        services.RegisterConsumer<OperationAccessConsumer>();
        services.RegisterConsumer<DevicesConsumer>();
        services.RegisterConsumer<OperationNameByIdConsumer>();

        return services;
    }
}
