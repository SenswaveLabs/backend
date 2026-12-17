namespace Senswave.Devices.Application.Dashboards.Features.DeleteDashboard;

public static class DeleteDashboardErrors
{
    public static readonly Error NoAccess = Error.NotFound("NoAccess", "Access to this dashboard is denied.");
}
