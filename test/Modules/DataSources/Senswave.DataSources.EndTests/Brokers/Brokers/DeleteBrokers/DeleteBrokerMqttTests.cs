using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Senswave.DataSources.BrokerConnection.Services;
using Senswave.DataSources.Infrastructure;
using Senswave.Devices.Infrastructure;
using Senswave.Homes.Infrastructure;
using Senswave.TestInfrastructure.TestEnvironments.Mqtt;
using System.Net;
using Xunit;

namespace Senswave.DataSources.EndTests.Brokers.Brokers.DeleteBrokers;

[Collection("Mqtt E2E Tests Collection")]
[Trait("Collection", "MqttEndTest")]
public class DeleteBrokerMqttTests(MqttTestEnvironment factory) : MqttFeatureTest(factory)
{
    [Fact]
    public async Task BrokerDeletionDoesNotAffectBrokerServicesIfNotWorking()
    {
        // Arrange
        var client = CreateClient();
        var connectionService = Services.GetRequiredService<IClientService>();

        // Act
        var id_default = await PostBroker();
        var id = await PostMqttBroker();

        await StartBrokerClient(id);

        await AuthorizeClientAsUser(client);
        var firstConnectionResult = connectionService!.GetClient(id);
        var secondConnectionResult = connectionService!.GetClient(id_default);
        var response = await client.DeleteAsync($"{_baseBrokersPath}/{id_default}");

        var thirdConnectionResult = connectionService!.GetClient(id);
        var fourthConnectionResult = connectionService!.GetClient(id_default);
        var getResponse = await client.GetAsync($"{_baseBrokersPath}/{id_default}");

        // Assert
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, getResponse.StatusCode);

        Assert.True(firstConnectionResult.IsSuccess);
        Assert.True(secondConnectionResult.IsFailure);

        Assert.True(thirdConnectionResult.IsSuccess);
        Assert.True(fourthConnectionResult.IsFailure);

        await StopBrokerClientInternal(id);
    }

    [Fact]
    public async Task CannotRemoveBrokerWhenWorking()
    {
        // Arrange
        var client = CreateClient();
        var connectionService = Services.GetRequiredService<IClientService>();

        // Act
        var id = await PostMqttBroker();
        await RemoveHomes(id);
        await StartBrokerClient(id);

        await AuthorizeClientAsUser(client);
        var firstConnectionResult = connectionService!.GetClient(id);
        var response = await client.DeleteAsync($"{_baseBrokersPath}/{id}");

        var secondConnectionResult = connectionService!.GetClient(id);

        // Assert
        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
        Assert.True(firstConnectionResult.IsSuccess);
        Assert.True(secondConnectionResult.IsSuccess);

        await StopBrokerClientInternal(id);
    }

    private async Task RemoveHomes(Guid brokerId)
    {
        var scope = Factory.Services.CreateScope();
        var context = scope.ServiceProvider.GetRequiredService<HomesContext>();
        var homes = await context.Homes
            .Where(x => x.DefaultBrokerId == brokerId)
            .ToListAsync();

        homes.ForEach(x => x.DefaultBrokerId = Guid.Empty);

        await context.SaveChangesAsync();

        scope.Dispose();
    }
}
