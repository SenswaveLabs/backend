using Microsoft.AspNetCore.Builder;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Senswave.Abstractions.Modules;
using Senswave.Homes.Application;
using Senswave.Homes.Domain;
using Senswave.Homes.Infrastructure;

namespace Senswave.Homes.Api;

public class HomesModule : ISenswaveModule
{
    public string Name => "Homes";
    
    public void Use(IApplicationBuilder app)
    {
        
    }

    public void Register(IServiceCollection services, IConfiguration configuration)
    {
        services.AddHomesDomain(configuration);
        services.AddHomesApplication();
        services.AddHomesInfrastructure();
    }
}