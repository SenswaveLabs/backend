using System.Collections;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.Extensions.DependencyInjection;
using Senswave.Api;
using Senswave.DataSources.Domain.Brokers.Sessions.Entities;
using Senswave.DataSources.Domain.Brokers.Sessions.Enums;
using Senswave.DataSources.Infrastructure;
using Senswave.Homes.Domain.Homes.Entities;
using Senswave.TestInfrastructure.TestEnvironments.Common;
using Senswave.TestInfrastructure.TestSetup.Models;

namespace Senswave.TestInfrastructure.TestEnvironments.Base;

public class BaseFeatureTest(WebApplicationFactory<Program> factory) : IClassFixture<BaseTestEnvironment>
{
    #region Paths

    protected readonly string _baseClientsPath = Paths.ClientsPath;
    protected readonly string _baseBrokersPath = Paths.BrokersPath;
    protected readonly string _baseHomesPath = Paths.HomesPath;
    protected static string BaseRoomsPath(Guid homeId) => Paths.RoomsPath(homeId);
    protected readonly string _baseDevicesPath = Paths.DevicesPath;
    protected readonly string _baseOperationsPath = Paths.OperationsPath;
    protected readonly string _baseDashboardsPath = Paths.DashboardsPath;
    protected readonly string _baseWidgetsPath = Paths.WidgetsPath;
    protected readonly string _baseUsersPath = Paths.UsersPath;
    protected readonly string _baseAutomationsPath = Paths.AutomationPath;

    
    protected static string BaseSessionsPath(Guid brokerId) => Paths.SessionsPath(brokerId);

    #endregion

    #region Privileges

    public static readonly List<object[]> HomePriviliges =
    [
        ["Manage"],
        ["Display"]
    ];

    public static readonly List<object[]> DevicePrivileges =
    [
        ["Display"],
        ["Action"],
        ["Manage"]
    ];

    public static IEnumerable<object[]> NotManageDevicePrivileges =>
    [
        [_displayPrivilege],
        [_invokePrivilege],
    ];

    public static IEnumerable<object[]> GetDevicePrivileges => DevicePrivileges.GetRange(0, 3);
    public static IEnumerable<object[]> InvokeDevicePrivileges => DevicePrivileges.GetRange(1, 2);
    public static IEnumerable<object[]> ManageDevicePrivileges => DevicePrivileges.GetRange(2, 1);
    
    protected const string _managePrivilege = "Manage";
    protected const string _displayPrivilege = "Display";
    protected const string _invokePrivilege = "Action";

    #endregion

    protected WebApplicationFactory<Program> Factory => factory;

    protected IServiceProvider Services => Factory.Server.Services;
    protected HttpClient CreateClient() => Factory.CreateClient();
    protected HttpMessageHandler CreateHandler() => Factory.Server.CreateHandler();

    #region BaseEntitiesTest

    protected async Task<IDictionary<string, Guid>> BaseGuidsAutomation(bool createAutomation=true)
    {
        var home = await PostHome();
        var broker = await PostBroker();
        await PutBrokerForHome(broker, home);
        var device = await PostDevice(home);
        var conditionOperation = await PostBooleanOperation(device);
        var resultOperation = await PostBooleanOperation(device);
        
        var guids =  new Dictionary<string, Guid>
        {
            { "home", home }, { "device", device }, {"conditionOperation", conditionOperation},
            {"resultOperation", resultOperation}
        };

        if (createAutomation)
        {
            var conditions = new List<PostConditionItemRequest>()
            {
                CreateCondition(conditionOperation)
            };

            var results = new List<PostResultItemRequest>()
            {
                CreateResult(resultOperation)
            };
            var automation = await PostAutomation(home, conditions, results);
            guids["automation"] = automation;
        }

        return guids;

    }

    #endregion
    
    
    #region Authorization

    protected static async Task AuthorizeClientAsAdmin(HttpClient client)
        => await Tests.AuthorizeClientAsAdmin(client);

    protected static async Task AuthorizeClientAsIntruder(HttpClient client)
        => await Tests.AuthorizeClientAsIntruder(client);
    
    protected static async Task AuthorizeClientAsUser(HttpClient client)
        => await Tests.AuthorizeClientAsUser(client);

    #endregion

    #region DataSource
    protected async Task<Guid> PostBroker() => await Tests.PostBroker(Factory.CreateClient());

    /// <summary>
    /// Sessions are created internally and cannot be posted (starting with client starting).
    /// So it can be created only with mqtt tests.
    /// </summary>
    /// <returns></returns>
    protected async Task<Guid> PrepareSessionWithLogs(Guid brokerId)
    {
        using var scope = Factory.Server.Services.CreateScope();

        var context = scope.ServiceProvider.GetRequiredService<DataSourcesContext>();

        var broker = await context.Brokers.FindAsync(brokerId);

        var session = new Session
        {
            Broker = broker!,
            Logs = [],
            Finished = false,

            UpdatedAtUtc = DateTime.UtcNow,
            CreatedAtUtc = DateTime.UtcNow,
        };

        context.Sessions.Add(session);
        var added = await context.SaveChangesAsync();

        Assert.True(added > 0);

        var logs = new List<Log>
        {
            new()
            {
                Session = session,

                Type = SessionEventType.Connected,
                Data = string.Empty,

                CreatedAtUtc = DateTime.UtcNow,
                UpdatedAtUtc = DateTime.UtcNow,
            },
            new()
            {
                Session = session,

                Type = SessionEventType.Reconnecting,
                Data = "{\"Reason\":\"ServerBusy\"}",

                CreatedAtUtc = DateTime.UtcNow,
                UpdatedAtUtc = DateTime.UtcNow,
            }
        };

        foreach (var log in logs)
            session.Logs.Add(log);

        context.Sessions.Update(session);
        added = await context.SaveChangesAsync();

        Assert.True(added > 0);

        return session.Id;
    }

    protected async Task<Guid> FinishSession(Guid sessionId)
    {
        using var scope = Factory.Server.Services.CreateScope();

        var context = scope.ServiceProvider.GetRequiredService<DataSourcesContext>();

        var session = await context.Sessions.FindAsync(sessionId);

        var logs = new Log()
        {
            Session = session!,

            Type = SessionEventType.Disconnected,
            Data = "{\"Reason\":\"ServerBusy\"}",

            CreatedAtUtc = DateTime.UtcNow,
            UpdatedAtUtc = DateTime.UtcNow,
        };

        session!.Logs.Add(logs);
        session.Finished = true;
        context.Sessions.Update(session);
        var added = await context.SaveChangesAsync();

        Assert.True(added > 0);

        return session.Id;
    }

    #endregion

    #region Homes

    protected async Task<Guid> PostHome(int longitude=76, int latitude=51)
        => await Tests.PostHome(Factory.CreateClient(), longitude, latitude);

    protected async Task<Guid> PostAdminHome(int longitude = 76, int latitude = 51)
    => await Tests.PostAdminHome(Factory.CreateClient(), longitude, latitude);

    protected async Task<Guid> PutBrokerForHome(Guid brokerId, Guid homeId)
        => await Tests.PutBrokerForHome(Factory.CreateClient(), brokerId, homeId);


    protected async Task<Guid> PutBrokerForHome(Guid homeId)
    {
        var brokerId = await PostBroker();
        return await Tests.PutBrokerForHome(Factory.CreateClient(), brokerId, homeId);
    }

    protected async Task<Guid> PostRoom(Guid homeId)
        => await Tests.PostRoom(Factory.CreateClient(), homeId);

    #endregion

    #region Devices

    protected async Task<Guid> PostDevice(Guid homeId, Guid roomId=default)
        => await Tests.PostDevice(Factory.CreateClient(), homeId, roomId);

    protected async Task<Guid> PostBooleanOperation(Guid deviceId)
        => await Tests.PostBooleanOperation(Factory.CreateClient(), deviceId);

    protected async Task PatchDeviceWithSwitchTile(Guid deviceId, Guid operationId)
        => await Tests.AssingSwitchTile(Factory.CreateClient(), deviceId, operationId);

    protected async Task<Guid> PostDashboard(Guid deviceId)
        => await Tests.PostDashboard(Factory.CreateClient(), deviceId);

    protected async Task<Guid> PostSwitchWidget(Guid operationId, Guid dashboardId, int x = 0)
        => await Tests.PostSwitchWidget(Factory.CreateClient(), operationId, dashboardId, x);
    #endregion
    
    #region Sharing

    protected async Task<InviteFriendResponse> InviteFriend(Guid homeId, string friendEmail = "admin@gmail.com",
        string sharingType = "Manage")
        => await Tests.InviteFriends(Factory.CreateClient(), new InviteFriendRequest
        {
            FriendEmail = friendEmail,
            SharingType = sharingType,
            HomeId = homeId
        });

    protected static async Task AcceptInvitation(HttpClient acceptor, string password)
        => await Tests.AcceptInvitation(acceptor, password);

    protected async Task PrepareHomeSharing(Guid homeId, string sharingType="Manage")
    {
        var passwordResponse = await InviteFriend(homeId, "admin@gmail.com", sharingType);
        var friend = CreateClient();
        await AuthorizeClientAsAdmin(friend);
        await AcceptInvitation(friend, passwordResponse.Password);
    }

    protected async Task PrepareDeviceSharing(string shraingType, Guid deviceId)
        => await Tests.PrepareDeviceSharings(CreateClient(), "admin@gmail.com", shraingType, deviceId);

    protected static async Task<IList<Guid>> GetDeviceSharings(HttpClient authorizedClient, Guid device)
        => await Tests.GetDeviceSharings(authorizedClient, device);

    #endregion

    #region Automations

    protected async Task<Guid> PostAutomation(Guid homeId, IList<PostConditionItemRequest> conditions,
        IList<PostResultItemRequest> results)
        => await Tests.PostAutomation(Factory.CreateClient(), homeId, conditions, results);

    protected PostConditionItemRequest CreateCondition(
        Guid operationId, 
        string conditionType="BooleanCondition",
        string conditionConfig="{\"isOn\":  true}")
        => new PostConditionItemRequest
        {
            OperationId = operationId,
            ConditionType = conditionType,
            ConditionConfiguration = conditionConfig
        };

    protected PostResultItemRequest CreateResult(Guid operationId, string valueToSend="1")
        => new PostResultItemRequest
        {
            OperationId = operationId,
            ValueToSend = valueToSend
        };
    
    #endregion
}
