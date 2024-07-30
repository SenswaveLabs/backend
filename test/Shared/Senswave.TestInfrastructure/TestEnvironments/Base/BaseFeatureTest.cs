using Microsoft.AspNetCore.Mvc.Testing;
using Senswave.Api;
using Senswave.TestInfrastructure.TestEnvironments.Common;

namespace Senswave.TestInfrastructure.TestEnvironments.Base;

public class BaseFeatureTest(WebApplicationFactory<Program> factory) : IClassFixture<BaseTestEnvironment>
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

    protected WebApplicationFactory<Program> Factory => factory;

    protected IServiceProvider Services => Factory.Server.Services;
    protected HttpClient CreateClient() => Factory.CreateClient();
    protected HttpMessageHandler CreateHandler() => Factory.Server.CreateHandler();

    #region Authorization

    protected static async Task AuthorizeClientAsAdmin(HttpClient client) 
        => await Tests.AuthorizeClientAsAdmin(client);

    protected static async Task AuthorizeClientAsUser(HttpClient client) 
        => await Tests.AuthorizeClientAsUser(client);

    #endregion

    #region DataSource
    protected async Task<Guid> PostBroker() => await Tests.PostBroker(Factory.CreateClient());

    #endregion

    #region Homes

    protected async Task<Guid> PostHome() 
        => await Tests.PostHome(Factory.CreateClient());

    protected async Task<Guid> PutBrokerForHome(Guid brokerId, Guid homeId) 
        => await Tests.PutBrokerForHome(Factory.CreateClient(), brokerId, homeId);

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
