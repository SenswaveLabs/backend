using MassTransit.Testing;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Senswave.DataSources.BrokerConnection.Features.Start;
using Senswave.DataSources.BrokerConnection.Services;
using Senswave.DataSources.Infrastructure;
using Senswave.Homes.Infrastructure;
using Senswave.TestInfrastructure.ContainerFixtures;
using Senswave.TestInfrastructure.Extensions;
using Senswave.TestInfrastructure.TestEnvironments.Common;
using Senswave.TestInfrastructure.TestFixtures.Models;
using Senswave.TestInfrastructure.TestSetup.Models;
using System.Net;
using System.Text.Json;

namespace Senswave.TestInfrastructure.TestEnvironments.Mqtt;

public class MqttFeatureTest(MqttTestEnvironment factory) : IClassFixture<MqttTestEnvironment>
{
    #region Paths

    protected readonly string _baseConnectionPath = Paths.ConnectionPath;
    protected readonly string _baseBrokersPath = Paths.BrokersPath;
    protected readonly string _baseHomesPath = Paths.HomesPath;
    protected readonly string _baseDevicesPath = Paths.DevicesPath;
    protected readonly string _baseOperationsPath = Paths.OperationsPath;
    protected readonly string _baseDashboardsPath = Paths.DashboardsPath;
    protected readonly string _baseWidgetsPath = Paths.WidgetsPath;
    protected readonly string _baseUsersPath = Paths.UsersPath;

    #endregion

    protected MqttTestEnvironment Factory => factory;

    protected IServiceProvider Services => Factory.Server.Services;
    protected HttpClient CreateClient() => Factory.CreateClient();

    #region Authorization

    protected static async Task AuthorizeClientAsAdmin(HttpClient client)
        => await Tests.AuthorizeClientAsAdmin(client);

    protected static async Task AuthorizeClientAsUser(HttpClient client)
        => await Tests.AuthorizeClientAsUser(client);

    #endregion

    #region DataSource

    protected async Task<Guid> PostBroker()
    {
        //Arrange
        var client = Factory.CreateClient();
        using var scope = Factory.Services.CreateScope();
        var dataSourceContext = scope.ServiceProvider.GetRequiredService<DataSourceContext>();
        var name = "RabbitMqBroker";
        var port = MqttTestEnvironment.RabbitMqMqttPort;

        var broker = await dataSourceContext.Brokers
            .FirstOrDefaultAsync(x => x.Name == name && x.BrokerInfo.Port == port);

        if (broker is not null)
            return broker.Id;

        broker = await dataSourceContext.Brokers
                .FirstOrDefaultAsync(x => x.Name == name);

        if (broker is not null)
        {
            dataSourceContext.Brokers.Remove(broker);
            await dataSourceContext.SaveChangesAsync();
        }

        var request = new PostBrokerRequest()
        {
            Name = name,
            Description = "Seed Connection",
            Url = "localhost",
            ClientName = "Seed Connection",
            Port = port,
            ProtocolVersion = "MqttV310"
        }.Serialize();

        //Act
        await Tests.AuthorizeClientAsUser(client);
        var response = await client.PostAsync(_baseBrokersPath, request);

        //Assert
        Assert.Equal(HttpStatusCode.Created, response.StatusCode);

        var responseContent = await response.Content.ReadAsStringAsync();
        var postResponse = JsonSerializer.Deserialize<IdResponse>(responseContent);
        Assert.NotNull(postResponse);
        Assert.False(postResponse!.Id == Guid.Empty);

        return postResponse!.Id;
    }

    public async Task StartBrokerClient(Guid brokerId)
    {
        // Arrange
        var client = CreateClient();
        var clientService = Services.GetRequiredService<IClientService>();

        var request = new StartClientRequest()
        {
            Password = RabbitMqContainerFixture.Username,
            Username = RabbitMqContainerFixture.Password
        }.Serialize();

        // Act
        await AuthorizeClientAsUser(client);

        var response = await client.PostAsync($"{_baseConnectionPath}/{brokerId}", request);
        var clientResult = clientService.GetClient(brokerId);

        // Assert
        Assert.Equal(HttpStatusCode.NoContent, response.StatusCode);
        Assert.True(clientResult.IsSuccess);
    }

    public void StopBrokerClient(Guid brokerId)
    {
        var clientService = Services.GetRequiredService<IClientService>();
        clientService.StopClient(brokerId);
    }

    #endregion

    #region Homes

    protected async Task<Guid> PostAndPutBrokerForHome(Guid brokerId)
    {
        using var scope = Factory.Services.CreateScope();
        var homeContext = scope.ServiceProvider.GetRequiredService<HomeContext>();

        var home = await homeContext.Homes.FirstOrDefaultAsync(x => x.DefaultBrokerId == brokerId);

        if (home != null)
            return home.Id;

        var homeId = await Tests.PostHome(Factory.CreateClient());
        await Tests.PutBrokerForHome(Factory.CreateClient(), brokerId, homeId);
        return homeId;
    }

    protected async Task<Guid> PostRoom(Guid homeId)
        => await Tests.PostRoom(Factory.CreateClient(), homeId);

    #endregion

    #region Devices

    protected async Task<Guid> PostDevice(Guid homeId)
        => await Tests.PostDevice(Factory.CreateClient(), homeId);

    protected async Task<Guid> PostBooleanOperation(Guid deviceId)
        => await Tests.PostBooleanOperation(Factory.CreateClient(), deviceId);

    protected async Task<Guid> PostDashboard(Guid deviceId)
        => await Tests.PostDashboard(Factory.CreateClient(), deviceId);

    protected async Task<Guid> PostSwitchWidget(Guid operationId, Guid dashboardId, int x = 0)
        => await Tests.PostSwitchWidget(Factory.CreateClient(), operationId, dashboardId, x);
    #endregion
}