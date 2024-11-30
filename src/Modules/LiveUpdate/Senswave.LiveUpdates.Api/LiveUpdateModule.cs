using MassTransit.Configuration;
using Microsoft.AspNetCore.Builder;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Senswave.Abstractions.Modules;
using Senswave.LiveUpdates.Api.Consumers;
using Senswave.LiveUpdates.Api.Services;
using Senswave.LiveUpdates.Api.Services.Implementations;

namespace Senswave.LiveUpdates.Api;

public class LiveUpdateModule : ISenswaveModule
{
    public string Name => "Live Update";

    public void Register(IServiceCollection services, IConfiguration configuration)
    {
        services.AddSignalR();
        services.RegisterConsumer<DeviceTileActionEventConsumer>();
        services.RegisterConsumer<WidgetActionEventConsumer>();

        services.AddScoped<IDevicesUpdateService, DevicesUpdateService>();
    }

    public void Use(IApplicationBuilder app)
    {
        app.UseEndpoints(endpoints =>
        {
            endpoints.MapHub<LiveUpdatesHub>("signalr/liveupdates/live");
        });
    }
}
