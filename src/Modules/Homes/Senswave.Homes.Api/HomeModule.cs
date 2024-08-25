using Microsoft.AspNetCore.Builder;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Senswave.Abstractions.Modules;
using Senswave.Homes.Application;
using Senswave.Homes.Infrastructure;

namespace Senswave.Homes.Api;

public class HomeModule : ISenswaveModule
{
    public string Name => "Homes";
    
    public void Use(IApplicationBuilder app)
    {
        
    }

    public void Register(IServiceCollection services, IConfiguration configuration)
    {
        services.AddHomesApplication();
        services.AddHomesInfrastructure();
    }
}