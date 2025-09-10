using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Options;
using Senswave.Abstractions.Modules;
using Senswave.DataSources.Application;
using Senswave.DataSources.BrokerConnection;
using Senswave.DataSources.Domain;
using Senswave.DataSources.Domain.Brokers.Brokers.Options;
using Senswave.DataSources.Domain.Diagnostics;
using Senswave.DataSources.Infrastructure;

namespace Senswave.DataSources.Api;

public class DataSourcesModule : ISenswaveModule
{
    public const string DefaultListenerName = DataSourcesActivityProvider.DefaultListenerName;

    public const string BrokersTag = $"{ModuleName} - Brokers";
    public const string BrokerClientTag = $"{ModuleName} - Broker Clients";
    public const string BrokerSessionsTag = $"{ModuleName} - Broker Sessions";

    public static string GroupName => ModuleName.ToLower();

    public const string ModuleName = "Data Sources";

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
