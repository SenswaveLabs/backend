using FluentValidation;
using Microsoft.AspNetCore.Builder;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Senswave.Abstractions.Modules;
using Senswave.DataSources.Domain;

namespace Senswave.DataSources.Application;

internal class DataSourceModule : IModule
{
    public string Name => "DataSource";

    public void Register(IServiceCollection services, IConfiguration configuration)
    {
        services.AddDbContext<DataSourceContext>();

        var assembly = typeof(DataSourceContext).Assembly;
        services.AddMediatR(config => config.RegisterServicesFromAssembly(assembly));
        services.AddValidatorsFromAssembly(assembly);
    }

    public void Use(IApplicationBuilder app)
    {

    }
}