using Microsoft.AspNetCore.Builder;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Senswave.Abstractions.Modules;
using Senswave.DataSources.Infrastructure;
using Senswave.DataSources.Domain;
using Senswave.DataSources.Application;
using Senswave.DataSources.BrokerConnection;
using Microsoft.Extensions.Options;
using Senswave.DataSources.Domain.Brokers.Brokers.Options;

namespace Senswave.DataSources.Api;

internal class DataSourcesModule : ISenswaveModule
{
    public string Name => "Data Sources";

    public void Register(IServiceCollection services, IConfiguration configuration)
    {
        services.AddDataSourcesDomain(configuration)
            .AddDataSourcesInfrastructure()
            .AddDataSourcesApplication(configuration);

        using var serviceProvider = services.BuildServiceProvider();

        var options = serviceProvider.GetRequiredService<IOptions<BrokerOptions>>().Value;

        if (options.IsCluster)
        {
            throw new NotImplementedException("This options is not yet available");
        }

        services.AddBrokerClientServices(configuration);
    }

    public void Use(IApplicationBuilder app)
    {
       
    }
}
