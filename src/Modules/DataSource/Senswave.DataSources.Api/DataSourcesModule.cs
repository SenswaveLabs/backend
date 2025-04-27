using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Senswave.Abstractions.Modules;
using Senswave.DataSources.Infrastructure;
using Senswave.DataSources.Domain;
using Senswave.DataSources.Application;
using Senswave.DataSources.BrokerConnection;
using Microsoft.Extensions.Options;
using Senswave.DataSources.Domain.Brokers.Brokers.Options;
using Senswave.Infrastructure.Endpoints;

namespace Senswave.DataSources.Api;

public class DataSourcesModule : ISenswaveModule
{
    public const string ModuleName = "Data Sources";

    public const string BrokersTag = $"{ModuleName} - Brokers";
    public const string BrokerClientTag = $"{ModuleName} - Broker Clients";
    public const string BrokerSessionsTag = $"{ModuleName} - Broker Sessions";

    public static string GroupName => ModuleName.ToLower();

    public string Name => ModuleName;

    public void Register(IServiceCollection services, IConfiguration configuration)
    {
        services.AddDataSourcesDomain(configuration)
            .AddDataSourcesInfrastructure()
            .AddDataSourcesApplication(configuration);

        var assembly = typeof(DataSourcesModule).Assembly;

        services.AddMinimalApiEndpoints(assembly);

        using var serviceProvider = services.BuildServiceProvider();

        var options = serviceProvider.GetRequiredService<IOptions<BrokerOptions>>().Value;

        if (options.IsCluster)
        {
            throw new NotImplementedException("This options is not yet available");
        }

        services.AddBrokerClientServices(configuration);
    }
}
