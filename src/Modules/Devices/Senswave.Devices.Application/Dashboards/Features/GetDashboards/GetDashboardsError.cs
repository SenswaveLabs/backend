namespace Senswave.Devices.Application.Dashboards.Features.GetDashboards;

internal class GetDashboardsError
{
    public static Error DashboardsNotFound => Error.NotFound("DashboardsNotFound", "Dashboards not found.");
}
