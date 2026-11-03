using System.Text.Json.Nodes;

namespace Senswave.Devices.Api.Dashboards.DisplayDashboardsV2;

internal sealed class DisplayDashboardsV2Response
{
    public List<DashboardV2Dto> Items { get; init; } = [];
    public int Page { get; init; }
    public int PageSize { get; init; }
    public int TotalCount { get; init; }
    public bool CanManage { get; init; }
    public bool IsOwner { get; init; }
}

internal sealed class DashboardV2Dto
{
    public Guid Id { get; init; }
    public string Name { get; init; } = string.Empty;
    public string Icon { get; init; } = string.Empty;
    public string Type { get; init; } = string.Empty;
    public int Rows { get; init; }
    public int Columns { get; init; }
    public JsonArray PositionedWidgets { get; init; } = [];
    public JsonArray CalculatedWidgets { get; init; } = [];
}
