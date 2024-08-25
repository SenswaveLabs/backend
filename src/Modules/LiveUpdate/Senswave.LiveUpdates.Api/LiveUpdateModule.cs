using MassTransit.Configuration;
using Microsoft.AspNetCore.Builder;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Senswave.Abstractions.Modules;
using Senswave.LiveUpdates.Api.Operations.Consumer;
using Senswave.LiveUpdates.Api.Operations.Hub;

namespace Senswave.LiveUpdates.Api;

public class LiveUpdateModule : ISenswaveModule
{
    public string Name => "Live Update";

    public void Register(IServiceCollection services, IConfiguration configuration)
    {
        services.AddSignalR();
        services.RegisterConsumer<ProcessedOperationConsumer>();
    }

    public void Use(IApplicationBuilder app)
    {
        app.UseEndpoints(endpoints =>
        {
            endpoints.MapHub<OperationvValueNotificationHub>("operation-values-notifications");
        });
    }
}
