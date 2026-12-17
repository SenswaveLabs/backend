using Senswave.Devices.Domain.Dashboards.Entities;
using Senswave.Devices.Domain.Dashboards.Enums;
using Senswave.Devices.Domain.Dashboards.Extensions;
using System.Text.Json.Nodes;

namespace Senswave.Devices.UnitTests.Dashboards;

[Trait("Collection", "UnitTests")]
public class DashboardWidgetsExtensionsTests
{
    [Fact]
    public void RemovesOnlyPositionsOfGivenWidgets()
    {
        // Arrange
        var removed = Guid.NewGuid();
        var kept = Guid.NewGuid();
        var dashboard = new Dashboard
        {
            Type = DashboardType.Grid,
            Configuration = new JsonObject
            {
                ["rows"] = 6,
                ["columns"] = 4,
                ["positionedWidgets"] = new JsonArray(
                    Position(removed, row: 0),
                    Position(kept, row: 1))
            }
        };

        // Act
        var changed = dashboard.RemoveWidgets([removed]);
        var unchanged = dashboard.RemoveWidgets([Guid.NewGuid()]);

        // Assert
        Assert.True(changed);
        Assert.False(unchanged);
        Assert.Equal(6, dashboard.Configuration["rows"]!.GetValue<int>());
        var positions = dashboard.Configuration["positionedWidgets"]!.AsArray();
        Assert.Single(positions);
        Assert.Equal(kept, positions[0]!["widgetId"]!.GetValue<Guid>());
        Assert.Equal(1, positions[0]!["row"]!.GetValue<int>());
    }

    private static JsonObject Position(Guid widgetId, int row) => new()
    {
        ["widgetId"] = widgetId,
        ["row"] = row,
        ["rowSpan"] = 1,
        ["column"] = 0,
        ["columnSpan"] = 2
    };
}
