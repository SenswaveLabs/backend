namespace Senswave.Devices.Application.Dashboards.Features.DisplayDashboard;

internal class GetDashboardErrors
{
    public static Error DashboardNotFound => Error.NotFound("DashboardNotFound", "Dashboard not found.");
}
