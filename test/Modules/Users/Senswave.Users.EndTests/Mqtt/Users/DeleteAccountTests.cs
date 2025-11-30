using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Senswave.DataSources.Infrastructure;
using Senswave.Devices.Infrastructure;
using Senswave.TestInfrastructure.TestEnvironments.Mqtt;

namespace Senswave.Users.EndTests.Mqtt.Users;

[Collection("Mqtt E2E Tests Collection")]
[Trait("Collection", "MqttEndTest")]
public class DeleteAccountTests(MqttTestEnvironment factory) : MqttFeatureTest(factory)
{
    public async Task DataSourcesDataRemoved()
    {
        // Arrange
        var (client, _, _) = await CreateClientWithConsent();
        var scope = Factory.Server.Services.CreateScope();
        var context = scope.ServiceProvider.GetRequiredService<DataSourcesContext>();
        var devicesContext = scope.ServiceProvider.GetRequiredService<DevicesContext>();

        // Act
        var dataSourceId = await client.PostDataSourceBroker();
        var homeId = await client.PostHome();
        await client.PutDataSourceForHome(dataSourceId, homeId);
        var deviceId = await client.PostDevice(homeId, Guid.Empty);
        var operationId = await client.PostBooleanOperation(deviceId);
        var operation = await devicesContext.Operations
            .FirstAsync(x => x.Id == operationId);

        var subscribtion = await context.Subscribtions
            .FirstAsync(x => x.Id == operation.DataReference!.DataSourceDataReferenceId);

        var response = await client.DeleteAsync(Base.Users.DeleteAccountTests.Path);

        //todo subscribtions, session, session logs, stopping broker

        var doesNotExistAfter = await context.Brokers
            .AnyAsync(x => x.Id == dataSourceId);

        // Assert
        Assert.Equal(HttpStatusCode.NoContent, response.StatusCode);
        Assert.False(doesNotExistAfter);
    }
}
