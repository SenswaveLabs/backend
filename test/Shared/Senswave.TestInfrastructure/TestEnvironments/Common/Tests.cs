using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Net;
using System.Text.Json;
using Senswave.TestInfrastructure.Extensions;
using Senswave.TestInfrastructure.TestSetup.Models;

namespace Senswave.TestInfrastructure.TestEnvironments.Common;

public class Tests
{
    #region Authorization

    public static async Task AuthorizeClientAsAdmin(HttpClient client)
    {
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

    public static async Task AuthorizeClientAsIntruder(HttpClient client)
    {
        var loginRequest = new
        {
            Email = "intruder@gmail.com",
            Password = "Intruder123!"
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

    public static async Task AuthorizeClientAsUser(HttpClient client)
    {
        var loginRequest = new
        {
            Email = "user@gmail.com",
            Password = "User123!"
        };

        //Act
        var response = await client.PostAsJsonAsync("/api/auth/login", loginRequest);

        //Assert
        var responseContent = await response.Content.ReadAsStringAsync();
        Assert.True(response.IsSuccessStatusCode, responseContent);
        var token = JsonSerializer.Deserialize<AuthResponse>(responseContent) ?? new();

        Assert.NotEmpty(token.AccessToken);

        client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token.AccessToken);
    }

    #endregion

    #region Base DataSource
    public static async Task<Guid> PostBroker(HttpClient client)
    {
        //Arrange
        Random random = new();
        var placeholder = Guid.NewGuid().ToString();

        var request = new PostBrokerRequest()
        {
            Name = placeholder[..29],
            Description = "Seed Connection",
            Url = placeholder,
            ClientName = Guid.NewGuid().ToString(),
            Port = (short)random.Next(5000, 10000),
            ProtocolVersion = "MqttV5"
        }.Serialize();

        //Act
        await AuthorizeClientAsUser(client);

        var response = await client.PostAsync(Paths.BrokersPath, request);

        //Assert
        Assert.Equal(HttpStatusCode.Created, response.StatusCode);

        var responseContent = await response.Content.ReadAsStringAsync();
        var postResponse = JsonSerializer.Deserialize<IdResponse>(responseContent);
        Assert.NotNull(postResponse);
        Assert.False(postResponse!.Id == Guid.Empty);

        return postResponse!.Id;
    }

    #endregion

    #region Base Homes

    public static async Task<Guid> PostHome(HttpClient client, int longitude, int latitude)
    {
        // Arrange
        var request = new PostHomeRequest
        {
            Name = Guid.NewGuid().ToString()[..27],
            Description = "To jest testowy domek",
            Icon = "ikonka",
            Latitude = latitude,
            Longitude = longitude
        }.Serialize();

        // Act
        await AuthorizeClientAsUser(client);
        var response = await client.PostAsync(Paths.HomesPath, request);

        //Assert
        Assert.Equal(HttpStatusCode.Created, response.StatusCode);

        var responseContent = await response.Content.ReadAsStringAsync();
        var postResponse = JsonSerializer.Deserialize<IdResponse>(responseContent);
        Assert.NotNull(postResponse);
        Assert.False(postResponse!.Id == Guid.Empty);

        return postResponse!.Id;
    }

    public static async Task<Guid> PostAdminHome(HttpClient client, int longitude, int latitude)
    {
        // Arrange
        var request = new PostHomeRequest
        {
            Name = Guid.NewGuid().ToString()[..27],
            Description = "To jest testowy domek",
            Icon = "ikonka",
            Latitude = latitude,
            Longitude = longitude
        }.Serialize();

        // Act
        await AuthorizeClientAsAdmin(client);
        var response = await client.PostAsync(Paths.HomesPath, request);

        //Assert
        Assert.Equal(HttpStatusCode.Created, response.StatusCode);

        var responseContent = await response.Content.ReadAsStringAsync();
        var postResponse = JsonSerializer.Deserialize<IdResponse>(responseContent);
        Assert.NotNull(postResponse);
        Assert.False(postResponse!.Id == Guid.Empty);

        return postResponse!.Id;
    }

    public static async Task<Guid> PutBrokerForHome(HttpClient client, Guid brokerId, Guid homeId)
    {
        // Arrange
        var request = new PutHomeBrokerRequest
        {
            BrokerId = brokerId
        }.Serialize();

        // Act
        await AuthorizeClientAsUser(client);
        var response = await client.PutAsync($"{Paths.HomesPath}/{homeId}/broker", request);

        //Assert
        Assert.Equal(HttpStatusCode.NoContent, response.StatusCode);

        return homeId;
    }

    public static async Task<Guid> PostRoom(HttpClient client, Guid homeId)
    {
        // Arrange
        var request = new PostRoomRequest
        {
            Name = "Testowy pokój" + Guid.NewGuid().ToString(),
        }.Serialize();

        // Act
        await AuthorizeClientAsUser(client);
        var response = await client.PostAsync($"{Paths.HomesPath}/{homeId}/rooms", request);

        //Assert
        Assert.Equal(HttpStatusCode.Created, response.StatusCode);

        var responseContent = await response.Content.ReadAsStringAsync();
        var postResponse = JsonSerializer.Deserialize<IdResponse>(responseContent);
        Assert.NotNull(postResponse);
        Assert.False(postResponse!.Id == Guid.Empty);

        return postResponse!.Id;
    }

    #endregion

    #region Base Devices

    public static async Task<Guid> PostDevice(HttpClient client, Guid homeId, Guid roomId)
    {
        // Arrange
        var uniqueName = RandomExtensions.RandomString(20);

        var request = new PostDeviceRequest
        {
            HomeId = homeId,
            Icon = "default-icon",
            Name = uniqueName,
        };

        if (roomId != Guid.Empty)
            request.RoomId = roomId;
        
        // Act
        await AuthorizeClientAsUser(client);
        HttpResponseMessage response = await client.PostAsync(Paths.DevicesPath, request.Serialize());

        //Assert
        var content = await response.Content.ReadAsStringAsync();
        Assert.True(HttpStatusCode.Created == response.StatusCode, $"{content} {client.BaseAddress} {Paths.DevicesPath} {request}");

        var responseContent = await response.Content.ReadAsStringAsync();
        var postResponse = JsonSerializer.Deserialize<IdResponse>(responseContent);
        Assert.NotNull(postResponse);
        Assert.False(postResponse!.Id == Guid.Empty);

        return postResponse!.Id;
    }

    public static async Task<Guid> PostBooleanOperation(HttpClient client,
        Guid deviceId, 
        string topic="home/example-topic",
        string operationType="BooleanValue",
        string operationConfig="{\"jsonFieldName\": [\"value\"], \"isJson\": true, \"treatAsString\": true}")
    {
        // Arrange
        var request = new PostOperationRequest
        {
            DeviceId = deviceId,
            Name = Guid.NewGuid().ToString().Substring(1, 20),
            OperationType = operationType,
            OperationConfiguration = operationConfig,
            Topic = Guid.NewGuid().ToString()
        }.Serialize();

        // Act
        await AuthorizeClientAsUser(client);
        var response = await client.PostAsync(Paths.OperationsPath, request);

        //Assert
        Assert.Equal(HttpStatusCode.Created, response.StatusCode);

        var responseContent = await response.Content.ReadAsStringAsync();
        var postResponse = JsonSerializer.Deserialize<IdResponse>(responseContent);
        Assert.NotNull(postResponse);
        Assert.False(postResponse!.Id == Guid.Empty);

        return postResponse!.Id;
    }

    public static async Task AssingSwitchTile(HttpClient client, Guid deviceId, Guid operationId)
    {
        await AuthorizeClientAsUser(client);

        var request = new AssignOperationToDeviceRequest
        {
            Type = "Switch",
            OperationId = operationId.ToString(),
            Configuration = "{}"
        };

        // Act
        var response = await client.PatchAsync($"{Paths.DevicesPath}/{deviceId}", request.Serialize());

        // Assert
        Assert.Equal(HttpStatusCode.NoContent, response.StatusCode);
    }

    public static async Task<Guid> PostDashboard(HttpClient client, Guid deviceId)
    {
        // Arrange
        var request = new PostDashboardRequest
        {
            DeviceId = deviceId,
            Name = Guid.NewGuid().ToString().Substring(1, 20),
            Columns = 4,
            Rows = 6,
            Icon = "default-icon"
        }.Serialize();

        // Act
        await AuthorizeClientAsUser(client);
        var response = await client.PostAsync(Paths.DashboardsPath, request);

        //Assert
        Assert.Equal(HttpStatusCode.Created, response.StatusCode);

        var responseContent = await response.Content.ReadAsStringAsync();
        var postResponse = JsonSerializer.Deserialize<IdResponse>(responseContent);
        Assert.NotNull(postResponse);
        Assert.False(postResponse!.Id == Guid.Empty);

        return postResponse!.Id;
    }

    public static async Task<Guid> PostSwitchWidget(HttpClient client, Guid operationId, Guid dashboardId, int x = 0)
    {
        // Arrange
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
        var response = await client.PostAsync(Paths.WidgetsPath, request);

        //Assert
        var responseContent = await response.Content.ReadAsStringAsync();
        Assert.Equal(HttpStatusCode.Created, response.StatusCode);

        var postResponse = JsonSerializer.Deserialize<IdResponse>(responseContent);
        Assert.NotNull(postResponse);
        Assert.False(postResponse!.Id == Guid.Empty);

        return postResponse!.Id;
    }

    #endregion

    #region Sharing

    public static async Task<InviteFriendResponse> InviteFriends(HttpClient client, InviteFriendRequest request)
    {
        // Act
        await AuthorizeClientAsUser(client);
        var response = await client.PostAsync($"{Paths.HomesPath}/sharings", request.Serialize());

        var responseDto = JsonSerializer.Deserialize<InviteFriendResponse>(await response.Content.ReadAsStringAsync());

        // Assert
        Assert.Equal(HttpStatusCode.Created, response.StatusCode);
        Assert.NotNull(responseDto);
        Assert.NotNull(responseDto.Password);
        Assert.False(responseDto.InvitationId == Guid.Empty);

        return responseDto;
    }

    public static async Task AcceptInvitation(HttpClient acceptor, string password)
    {
        // Arrange
        var request = new AcceptInvitationRequest { Password = password };

        // Act
        var response = await acceptor.PutAsync($"{Paths.HomesPath}/sharings", request.Serialize());
        
        // Assert
        Assert.Equal(HttpStatusCode.NoContent, response.StatusCode);
    }

    public static async Task PrepareDeviceSharings(HttpClient client, string email, string shraingType, Guid deviceId)
    {
        // Arrange
        var request = new PostDeviceSharingsRequest
        {
            FriendEmail = email,
            SharingType = shraingType,
            DeviceId = deviceId
        };

        // Act
        await AuthorizeClientAsUser(client);
        var response = await client.PutAsync($"{Paths.DevicesPath}/sharings", request.Serialize());
        
        // Assert
        Assert.Equal(HttpStatusCode.NoContent, response.StatusCode);
    }

    public static async Task<IList<Guid>> GetDeviceSharings(HttpClient client, Guid device)
    {
        // Act
        await AuthorizeClientAsUser(client);
        var getResponse = await client.GetAsync($"{Paths.DevicesPath}/sharings?deviceId={device}");
        var content = await getResponse.Content.ReadAsStringAsync();
        var getResponseDto = JsonSerializer.Deserialize<GetDeviceTestResponse>(content);
        
        // Assert
        Assert.Equal(HttpStatusCode.OK, getResponse.StatusCode);
        Assert.NotNull(getResponseDto);
        
        return getResponseDto.Items
            .Where(x => x.SharingId is not null)
            .Select(x => x.SharingId!.Value)
            .ToList();
    }
    #endregion

    #region Automations

    public static async Task<Guid> PostAutomation(HttpClient client, Guid homeId, IList<PostConditionItemRequest> conditions,
        IList<PostResultItemRequest> results, string name="Automation-Test")
    {
        await AuthorizeClientAsUser(client);

        var request = new PostAutomationRequest
        {
            HomeId = homeId,
            Name = name,
            Description = "This is test automation",
            Icon = "gear",
            ConditionConnector = "And",
            Conditions = conditions,
            Results = results
        };

        // Act
        var response = await client.PostAsync(Paths.AutomationPath, request.Serialize());
        var responseDto = JsonSerializer.Deserialize<IdResponse>(await response.Content.ReadAsStringAsync());
        
        // Assert
        Assert.Equal(HttpStatusCode.Created, response.StatusCode);
        Assert.NotNull(responseDto);

        return responseDto.Id;
    }

    #endregion
}
