using MassTransit.Configuration;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Senswave.Abstractions.Modules;
using Senswave.LiveUpdates.Api.Consumers;
using Senswave.LiveUpdates.Api.Services;
using Senswave.LiveUpdates.Api.Services.Implementations;

namespace Senswave.LiveUpdates.Api;

public class LiveUpdatesModule : ISenswaveModule
{
    public const string ModuleName = "Live Update";

    public const string InitializationTag = $"{ModuleName} - Initialization";
    public const string LiveUpdatesTag = $"{ModuleName} - Live Updtes";

    public const string GroupName = "live update";

    public string Name => ModuleName;

    public void Register(IServiceCollection services, IConfiguration configuration)
    {
        services.AddSignalR();

        services.RegisterConsumer<DeviceTileActionEventConsumer>();
        services.RegisterConsumer<WidgetActionEventConsumer>();
        services.RegisterConsumer<DataSourceStateConsumer>();

        services.AddScoped<IDevicesUpdateService, DevicesUpdateService>();
        services.AddScoped<IDataSourcesUpdateService, DataSourcesUpdateService>();  
    }
}
