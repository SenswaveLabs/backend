namespace Senswave.TestInfrastructure.TestEnvironments.Common;

public class Paths
{
    public const string ConnectionPath = "api/datasources/clients";
    public const string BrokersPath = "api/datasources/brokers";
    public const string HomesPath = "api/homes/homes";
    public const string DevicesPath = "api/devices";
    public const string OperationsPath = "api/operations";
    public const string DashboardsPath = "api/devices/dashboards";
    public const string WidgetsPath = "api/devices/widgets";
    public const string UsersPath = "api/user";
    public static string SessionsPath(Guid brokerId) => $"api/datasources/brokers/{brokerId}/sessions/"; 
}
