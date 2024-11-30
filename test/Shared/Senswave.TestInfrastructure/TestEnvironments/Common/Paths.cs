namespace Senswave.TestInfrastructure.TestEnvironments.Common;

public class Paths
{
    public const string ClientsPath = "api/datasources/clients";
    public const string BrokersPath = "api/datasources/brokers";
    public const string HomesPath = "api/homes/homes";
    public const string DevicesPath = "api/devices";
    public const string OperationsPath = "api/operations";
    public const string DashboardsPath = "api/devices/dashboards";
    public const string WidgetsPath = "api/devices/widgets";
    public const string UsersPath = "api/user";
    public const string AutomationPath = "api/automations";
    public const string LiveUpdatePath = "signalr/liveupdates/live";


    public static string RoomsPath(Guid homeId) => $"api/homes/homes/{homeId}/rooms";
    public static string SessionsPath(Guid brokerId) => $"api/datasources/brokers/{brokerId}/sessions"; 
}
