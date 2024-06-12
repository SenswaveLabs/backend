using Microsoft.AspNetCore.Builder;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Senswave.Abstractions.Modules;
using Senswave.DataSources.Infrastructure;
using Senswave.DataSources.Domain;
using Senswave.DataSources.Application;

namespace Senswave.DataSources.Api;

internal class DataSourcesModule : IModule
{
    public string Name => "Data Sources";

    public void Register(IServiceCollection services, IConfiguration configuration)
    {
        services.AddDataSourcesDomain()
            .AddDataSourcesInfrastructure()
            .AddDataSourcesApplication(configuration);
    }

    public void Use(IApplicationBuilder app)
    {
       
    }
}
