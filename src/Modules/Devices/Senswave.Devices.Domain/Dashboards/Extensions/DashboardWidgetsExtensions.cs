using Senswave.Devices.Domain.Dashboards.Entities;
using Senswave.Devices.Domain.Dashboards.Enums;
using Senswave.Devices.Domain.Dashboards.Types.Gird;
using System.Text.Json;

namespace Senswave.Devices.Domain.Dashboards.Extensions;

public static class DashboardWidgetsExtensions
{
    /// <summary>
    /// Removes the positions of the given widgets from the dashboard, so that their places can be used again.
    /// Returns true when the dashboard changed.
    /// </summary>
    public static bool RemoveWidgets(this Dashboard dashboard, IReadOnlyCollection<Guid> widgetIds)
    {
        if (dashboard.Type != DashboardType.Grid || widgetIds.Count == 0)
            return false;

        var configuration = JsonSerializer.Deserialize<GridDashboardConfiguration>(dashboard.Configuration)
            ?? new GridDashboardConfiguration();

        var removed = configuration.PositionedWidgets.RemoveAll(widget => widgetIds.Contains(widget.WidgetId));

        if (removed == 0)
            return false;

        // A new object is assigned, because the database tracks the configuration by reference.
        dashboard.Configuration = JsonSerializer.SerializeToNode(configuration)!.AsObject();

        return true;
    }
}
