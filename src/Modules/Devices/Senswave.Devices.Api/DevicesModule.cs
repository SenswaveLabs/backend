using Microsoft.AspNetCore.Builder;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Senswave.Abstractions.Modules;
using Senswave.Devices.Application;
using Senswave.Devices.Infrastructure;

namespace Senswave.Devices.Api;

public class DevicesModule : IModule
{
    public string Name => "Devices Module";

    public void Register(IServiceCollection services, IConfiguration configuration)
    {
        services.AddDevicesInfrastructure()
            .AddDevicesApplication();
    }

    public void Use(IApplicationBuilder app)
    {
        
    }
}
