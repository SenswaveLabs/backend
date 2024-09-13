using Microsoft.AspNetCore.Builder;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Senswave.Abstractions.Modules;
using Senswave.Devices.Application;
using Senswave.Devices.Domain;
using Senswave.Devices.Infrastructure;

namespace Senswave.Devices.Api;

public class DevicesModule : ISenswaveModule
{
    public string Name => "Devices";

    public void Register(IServiceCollection services, IConfiguration configuration)
    {
        services.AddDevicesInfrastructure()
            .AddDevicesApplication()
            .AddDevicesDomain(configuration);
    }

    public void Use(IApplicationBuilder app)
    {
        
    }
}
