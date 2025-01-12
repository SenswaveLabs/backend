namespace Senswave.TestInfrastructure.TestEnvironments.Common;

public class Paths
{
    #region Automations

    public const string AutomationPath = "api/automations";

    #endregion

    #region DataSources

    public const string BrokersPath = "api/datasources/brokers";
    public static string ClientsPath(Guid brokerId) => $"api/datasources/brokers/{brokerId}/clients";
    public static string SessionsPath(Guid brokerId) => $"api/datasources/brokers/{brokerId}/sessions";

    #endregion

    #region Devices

    public const string DevicesPath = "api/devices";
    public const string OperationsPath = "api/devices/operations";
    public const string DashboardsPath = "api/devices/dashboards";
    public const string WidgetsPath = "api/devices/widgets";

    #endregion

    #region Homes

    public const string HomesPath = "api/homes";
    public static string RoomsPath(Guid homeId) => $"api/homes/{homeId}/rooms";
    public static string HomeSharingsPath(Guid homeId) => $"api/homes/{homeId}/rooms";

    #endregion

    #region LiveUpdaes

    public const string LiveUpdatePath = "signalr/liveupdates/live";

    #endregion

    #region Users

    public const string UsersPath = "api/users";

    #endregion
}
