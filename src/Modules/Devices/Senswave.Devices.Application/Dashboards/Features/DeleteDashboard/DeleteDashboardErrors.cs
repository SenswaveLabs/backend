namespace Senswave.Devices.Application.Dashboards.Features.DeleteDashboard;

public static class DeleteDashboardErrors
{
    public static Error DashboardNotFound =>
        Error.NotFound("DashboardNotFound", "Dashboard with provided id not found in the database");
}