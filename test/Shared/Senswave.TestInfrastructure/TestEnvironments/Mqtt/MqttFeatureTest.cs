using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using MQTTnet.Client;
using MQTTnet.Formatter;
using MQTTnet;
using Senswave.DataSources.BrokerConnection.Services;
using Senswave.DataSources.Infrastructure;
using Senswave.Homes.Infrastructure;
using Senswave.TestInfrastructure.Extensions;
using Senswave.TestInfrastructure.TestEnvironments.Common;
using Senswave.TestInfrastructure.TestSetup.Models;
using System.Net;
using System.Text.Json;
using Senswave.TestInfrastructure.Fixtures.Mqtt;

namespace Senswave.TestInfrastructure.TestEnvironments.Mqtt;

public class MqttFeatureTest(MqttTestEnvironment factory) : IClassFixture<MqttTestEnvironment>
{

    #region Sharings

    protected const string _getPrivilege = "Get";
    protected const string _managePrivilege = "Manage";
    protected const string _invokePrivilege = "Invoke";

    protected async Task PrepareDeviceSharings(PostDeviceSharingsRequest request)
        => await Tests.PrepareDeviceSharings(CreateClient(), request);

    #endregion
    
    #region Paths

    protected readonly string _baseClientsPath = Paths.ClientsPath;
    protected readonly string _baseBrokersPath = Paths.BrokersPath;
    protected readonly string _baseHomesPath = Paths.HomesPath;
    protected readonly string _baseDevicesPath = Paths.DevicesPath;
    protected readonly string _baseOperationsPath = Paths.OperationsPath;
    protected readonly string _baseDashboardsPath = Paths.DashboardsPath;
    protected readonly string _baseWidgetsPath = Paths.WidgetsPath;
    protected readonly string _baseUsersPath = Paths.UsersPath;

    #endregion

    protected MqttTestEnvironment Factory => factory;

    protected IMqttFixture MqttFixture => factory.GetMqttProvider();

    protected IServiceProvider Services => Factory.Server.Services;
    protected HttpClient CreateClient() => Factory.CreateClient();

    #region Authorization

    protected static async Task AuthorizeClientAsAdmin(HttpClient client)
        => await Tests.AuthorizeClientAsAdmin(client);

    protected static async Task AuthorizeClientAsUser(HttpClient client)
        => await Tests.AuthorizeClientAsUser(client);

    #endregion

    #region DataSource
    protected async Task<Guid> PostBroker() => await Tests.PostBroker(Factory.CreateClient());

    protected async Task<Guid> PostMqttBroker()
    {
        //Arrange
        var client = Factory.CreateClient();
        using var scope = Factory.Services.CreateScope();
        var dataSourceContext = scope.ServiceProvider.GetRequiredService<DataSourcesContext>();
        var name = "TestBroker";

        var broker = await dataSourceContext.Brokers
            .FirstOrDefaultAsync(x => x.Name == name && x.BrokerInfo.Port == Factory.GetMqttProvider().Port);

        if (broker is not null)
            return broker.Id;

        var request = new PostBrokerRequest()
        {
            Name = name,
            Description = "Seed Connection",
            ClientName = "Seed Connection",
            Url = Factory.GetMqttProvider().Hostname,
            Port = Factory.GetMqttProvider().Port,
            ProtocolVersion = Factory.GetMqttProvider().Version,
            UseTls = Factory.GetMqttProvider().UseTls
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
        await Task.Delay(1000);
        var client = CreateClient();
        var clientService = Services.GetRequiredService<IClientService>();

        var request = new StartClientRequest()
        {
            Password = Factory.GetMqttProvider().Password,
            Username = Factory.GetMqttProvider().Username
        }.Serialize();

        // Act
        var clientResult = clientService.GetClient(brokerId);

        if (clientResult.IsSuccess)
        {
            clientService.StopClient(brokerId);
        }

        await AuthorizeClientAsUser(client);

        for (int i = 0; i < 5; i++)
        {
            var response = await client.PostAsync($"{_baseClientsPath}/{brokerId}", request);
            clientResult = clientService.GetClient(brokerId);

            if (clientResult.IsSuccess)
            {
                Assert.Equal(HttpStatusCode.NoContent, response.StatusCode);
                Assert.True(clientResult.IsSuccess);
                return;
            }
        }

        Assert.Fail("Failed to connect with broker");
    }

    public async Task StopBrokerClientInternal(Guid brokerId)
    {
        // Arrange
        var clientService = Services.GetRequiredService<IClientService>();
        
        // Act
        clientService.StopClient(brokerId);
        await Task.Delay(2000);
    }

    #endregion

    #region Homes

    protected async Task<Guid> PostAndPutBrokerForHome(Guid brokerId)
    {
        using var scope = Factory.Services.CreateScope();
        var homeContext = scope.ServiceProvider.GetRequiredService<HomesContext>();

        var home = await homeContext.Homes.FirstOrDefaultAsync(x => x.DefaultBrokerId == brokerId);

        if (home != null)
            return home.Id;

        var homeId = await Tests.PostHome(Factory.CreateClient(), 75, 32);
        await Tests.PutBrokerForHome(Factory.CreateClient(), brokerId, homeId);
        return homeId;
    }

    protected async Task<Guid> PostRoom(Guid homeId)
        => await Tests.PostRoom(Factory.CreateClient(), homeId);

    #endregion

    #region Devices

    protected async Task<Guid> PostDevice(Guid homeId, Guid roomId=default)
        => await Tests.PostDevice(Factory.CreateClient(), homeId, roomId);

    protected async Task<Guid> PostBooleanOperation(Guid deviceId)
        => await Tests.PostBooleanOperation(Factory.CreateClient(), deviceId);

    protected async Task<Guid> PostDashboard(Guid deviceId)
        => await Tests.PostDashboard(Factory.CreateClient(), deviceId);

    protected async Task<Guid> PostSwitchWidget(Guid operationId, Guid dashboardId, int x = 0)
        => await Tests.PostSwitchWidget(Factory.CreateClient(), operationId, dashboardId, x);
    #endregion

    #region Mqtt 

    protected async Task<IMqttClient> StartObserverClient(string topic, CancellationToken cancellationToken)
    {
        // Arrange
        var mqttClient = new MqttFactory().CreateMqttClient();
        var mqttOptionsBuilder = new MqttClientOptionsBuilder()
            .WithCleanSession(true)
            .WithTcpServer(MqttFixture.Hostname, MqttFixture.Port)
            .WithKeepAlivePeriod(TimeSpan.FromSeconds(120))
            .WithProtocolVersion(MqttProtocolVersion.V500)
            .WithCredentials(MqttFixture.Username, MqttFixture.Password)
            .WithClientId($"TestClient{Guid.NewGuid()}")
            .WithTlsOptions(new MqttClientTlsOptions
            {
                UseTls = MqttFixture.UseTls
            });

        var topicBuilder = new MqttTopicFilterBuilder()
            .WithAtMostOnceQoS()
            .WithTopic(topic);

        // Act
        await mqttClient.ConnectAsync(mqttOptionsBuilder.Build(), cancellationToken);
        await mqttClient.SubscribeAsync(topicBuilder.Build(), cancellationToken);

        // Assert
        Assert.True(mqttClient.IsConnected);

        return mqttClient;
    }

    #endregion
}