using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.TestHost;
using Senswave.DataSources.Domain.Brokers.Brokers.Options;
using Senswave.TestInfrastructure.TestEnvironments.Mqtt;

namespace Senswave.MqttEndTests.DataSources.Addresses;

public class PublicOnlyMqttTestEnvironment : MqttTestEnvironment
{
    private static readonly BrokerOptions ProductionLikeOptions = new()
    {
        Limits = new()
        {
            Brokers = 10000
        }
    };

    protected override void ConfigureWebHost(IWebHostBuilder builder)
    {
        base.ConfigureWebHost(builder);

        builder.ConfigureTestServices(services => services.ReplaceOptions(ProductionLikeOptions));
    }
}
