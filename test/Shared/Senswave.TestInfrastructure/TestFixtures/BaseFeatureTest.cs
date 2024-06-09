using Senswave.TestInfrastructure.Extensions;
using Senswave.TestInfrastructure.TestEnvironments.Base;
using Senswave.TestInfrastructure.TestFixtures.Models;
using System.Net;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Text.Json;
using Xunit;

namespace Senswave.TestInfrastructure.TestFixtures;

public class BaseFeatureTest(BaseTestEnvironment factory) : IClassFixture<BaseTestEnvironment>
{
    protected readonly string _baseConnectionPath = "api/datasources/connections";
    protected readonly string _baseBrokersPath = "api/datasources/brokers";
    protected readonly string _baseHomesPath = "api/homes/homes";
    protected readonly string _baseDevicesPath = "api/devices";
    protected readonly string _baseOperationsPath = "api/operations";
    protected readonly string _baseDashboardsPath = "api/devices/dashboards";
    protected readonly string _baseWidgetsPath = "api/devices/widgets";
    protected readonly string _baseUsersPath = "api/user";

    protected BaseTestEnvironment Factory => factory;
    protected readonly HttpMessageHandler _handler = factory.Server.CreateHandler();

    protected static async Task AuthorizeClientAsAdmin(HttpClient client)
    {
        //Arrange
        var loginRequest = new
        {
            Email = "admin@gmail.com",
            Password = "Admin123!"
        };

        //Act
        var response = await client.PostAsJsonAsync("/api/auth/login", loginRequest);

        //Assert
        Assert.True(response.IsSuccessStatusCode);

        var responseContent = await response.Content.ReadAsStringAsync();
        var token = JsonSerializer.Deserialize<AuthResponse>(responseContent) ?? new();

        Assert.NotEmpty(token.AccessToken);

        client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token.AccessToken);
    }

    protected static async Task AuthorizeClientAsUser(HttpClient client)
    {
        //Arrange
        var loginRequest = new
        {
            Email = "user@gmail.com",
            Password = "User123!"
        };

        //Act
        var response = await client.PostAsJsonAsync("/api/auth/login", loginRequest);

        //Assert
        var responseContent = await response.Content.ReadAsStringAsync();
        Assert.True(response.IsSuccessStatusCode);
        var token = JsonSerializer.Deserialize<AuthResponse>(responseContent) ?? new();

        Assert.NotEmpty(token.AccessToken);

        client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token.AccessToken);
    }

    protected async Task<Guid> PostBroker()
    {
        //Arrange
        var client = Factory.CreateClient();

        Random random = new();
        var placeholder = Guid.NewGuid().ToString();

        var request = new PostBrokerRequest()
        {
            Name = placeholder[..29],
            Description = "Seed Connection",
            Username = "Seed",
            Password = placeholder[..29],
            Url = placeholder,
            ClientName = "Seed Connection",
            Port = (short)random.Next(5000, 10000),
            ProtocolVersion = "MqttV5"
        }.Serialize();

        //Act
        await AuthorizeClientAsUser(client);

        var response = await client.PostAsync(_baseBrokersPath, request);

        //Assert
        Assert.Equal(HttpStatusCode.Created, response.StatusCode);

        var responseContent = await response.Content.ReadAsStringAsync();
        var postResponse = JsonSerializer.Deserialize<IdResponse>(responseContent);
        Assert.NotNull(postResponse);
        Assert.False(postResponse!.Id == Guid.Empty);

        return postResponse!.Id;
    }

    protected Task<Guid> PostSubscribtion()
    {
        throw new NotImplementedException();
    }

    protected async Task<Guid> PostHome()
    {
        // Arrange
        var client = Factory.CreateClient();

        await AuthorizeClientAsUser(client);

        var request = new PostHomeRequest
        {
            Name = Guid.NewGuid().ToString()[..27],
            Description = "To jest testowy domek",
            Icon = "ikonka",
            Country = "Sri Lanka",
            City = "Sri Dźajawardanapura Kotte",
            Street = "St. Street",
            HouseNumber = "21",
            Latitude = 76,
            Longitude = 51
        }.Serialize();

        // Act
        await AuthorizeClientAsUser(client);
        var response = await client.PostAsync(_baseHomesPath, request);

        //Assert
        Assert.Equal(HttpStatusCode.Created, response.StatusCode);

        var responseContent = await response.Content.ReadAsStringAsync();
        var postResponse = JsonSerializer.Deserialize<IdResponse>(responseContent);
        Assert.NotNull(postResponse);
        Assert.False(postResponse!.Id == Guid.Empty);

        return postResponse!.Id;
    }

    protected async Task<Guid> PutBrokerForHome(Guid brokerId, Guid homeId)
    {
        // Arrange
        var client = Factory.CreateClient();
        var request = new PutHomeBrokerRequest
        {
            BrokerId = brokerId
        }.Serialize();

        // Act
        await AuthorizeClientAsUser(client);
        var response = await client.PutAsync($"{_baseHomesPath}/{homeId}/broker", request);

        //Assert
        Assert.Equal(HttpStatusCode.NoContent, response.StatusCode);

        return homeId;
    }

    protected async Task<Guid> PostRoom(Guid homeId)
    {
        // Arrange
        var client = Factory.CreateClient();

        var request = new PostRoomRequest
        {
            Name = "Testowy pokój",
        }.Serialize();

        // Act
        await AuthorizeClientAsUser(client);
        var response = await client.PostAsync($"{_baseHomesPath}/{homeId}/rooms", request);

        //Assert
        Assert.Equal(HttpStatusCode.Created, response.StatusCode);

        var responseContent = await response.Content.ReadAsStringAsync();
        var postResponse = JsonSerializer.Deserialize<IdResponse>(responseContent);
        Assert.NotNull(postResponse);
        Assert.False(postResponse!.Id == Guid.Empty);

        return postResponse!.Id;
    }

    protected async Task<Guid> PostDevice(Guid homeId)
    {
        // Arrange
        var admin = Factory.CreateClient();

        var uniquePostfix = Guid.NewGuid().ToString()[..20];

        var request = new PostDeviceRequest
        {
            HomeId = homeId,
            Icon = "default-icon",
            Name = uniquePostfix,
        };

        // Act
        await AuthorizeClientAsUser(admin);
        var response = await admin.PostAsync(_baseDevicesPath, request.Serialize());

        //Assert
        Assert.Equal(HttpStatusCode.Created, response.StatusCode);

        var responseContent = await response.Content.ReadAsStringAsync();
        var postResponse = JsonSerializer.Deserialize<IdResponse>(responseContent);
        Assert.NotNull(postResponse);
        Assert.False(postResponse!.Id == Guid.Empty);

        return postResponse!.Id;
    }

    protected async Task<Guid> PostBooleanOperation(Guid deviceId)
    {
        // Arrange
        var client = Factory.CreateClient();

        var request = new PostOperationRequest
        {
            DeviceId = deviceId,
            IsJsonMatch = true,
            Name = Guid.NewGuid().ToString().Substring(1, 20),
            OperationType = "BooleanValue",
            OperationConfiguration = "{\"jsonFieldName\": [\"value\"], \"treatAsString\": true, \"onValue\": \"1\", \"offValue\": \"0\"}",
            Topic = "home/example-topic"
        }.Serialize();

        // Act
        await AuthorizeClientAsUser(client);
        var response = await client.PostAsync(_baseOperationsPath, request);

        //Assert
        Assert.Equal(HttpStatusCode.Created, response.StatusCode);

        var responseContent = await response.Content.ReadAsStringAsync();
        var postResponse = JsonSerializer.Deserialize<IdResponse>(responseContent);
        Assert.NotNull(postResponse);
        Assert.False(postResponse!.Id == Guid.Empty);

        return postResponse!.Id;
    }

    protected async Task<Guid> PostDashboard(Guid deviceId)
    {
        // Arrange
        var client = Factory.CreateClient();

        var request = new PostDashboardRequest
        {
            DeviceId = deviceId,
            Name = Guid.NewGuid().ToString().Substring(1, 20),
            Columns = 4,
            Icon = "default-icon"
        }.Serialize();

        // Act
        await AuthorizeClientAsUser(client);
        var response = await client.PostAsync(_baseDashboardsPath, request);

        //Assert
        Assert.Equal(HttpStatusCode.Created, response.StatusCode);

        var responseContent = await response.Content.ReadAsStringAsync();
        var postResponse = JsonSerializer.Deserialize<IdResponse>(responseContent);
        Assert.NotNull(postResponse);
        Assert.False(postResponse!.Id == Guid.Empty);

        return postResponse!.Id;
    }

    protected async Task<Guid> PostSwitchWidget(Guid operationId, Guid dashboardId, int x = 0)
    {
        // Arrange
        var client = Factory.CreateClient();

        var request = new PostWidgetRequest
        {
            DashboardId = dashboardId,
            OperationId = operationId,

            Icon = "bandage-outline",
            Name = "Widget" + Guid.NewGuid(),
            WidgetType = "Switch",
            WidgetConfiguration = "{\"onValue\": \"on\",\"offValue\": \"off\"}",

            Position = new PositionRequestModel
            {
                X = x,
                Y = 0,
                Height = 1,
                Width = 1
            }
        }.Serialize();

        // Act
        await AuthorizeClientAsUser(client);
        var response = await client.PostAsync(_baseWidgetsPath, request);

        //Assert
        var responseContent = await response.Content.ReadAsStringAsync();
        Assert.Equal(HttpStatusCode.Created, response.StatusCode);

        var postResponse = JsonSerializer.Deserialize<IdResponse>(responseContent);
        Assert.NotNull(postResponse);
        Assert.False(postResponse!.Id == Guid.Empty);

        return postResponse!.Id;
    }
}
