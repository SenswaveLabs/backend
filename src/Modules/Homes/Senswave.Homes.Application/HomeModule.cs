using FluentValidation;
using Microsoft.AspNetCore.Builder;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Senswave.Abstractions.Modules;
using Senswave.Homes.Domain;


namespace Senswave.Homes.Application;

public class HomeModule: IModule
{
    public string Name => "Homes";
    
    public void Use(IApplicationBuilder app)
    {
        
    }

    public void Register(IServiceCollection services, IConfiguration configuration)
    {
        services.AddDbContext<HomeContext>();

        var assembly = typeof(HomeContext).Assembly;
        services.AddMediatR(config => config.RegisterServicesFromAssembly(assembly));
        services.AddValidatorsFromAssembly(assembly);
    }
}