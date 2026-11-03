using Senswave.Devices.Domain.Dashboards.Enums;
using System.Text.Json.Nodes;

namespace Senswave.Devices.Application.Dashboards.Features.DisplayDashboardsV2;

public sealed class DashboardsV2Model
{
    public List<DashboardV2Model> Items { get; init; } = [];
    public int Page { get; init; }
    public int PageSize { get; init; }
    public int TotalCount { get; init; }
    public bool CanManage { get; init; }
    public bool IsOwner { get; init; }
}

public sealed class DashboardV2Model
{
    public Guid Id { get; init; }
    public string Name { get; init; } = string.Empty;
    public string Icon { get; init; } = string.Empty;
    public DashboardType Type { get; init; }
    public int Rows { get; init; }
    public int Columns { get; init; }
    public JsonArray PositionedWidgets { get; init; } = [];
    public JsonArray CalculatedWidgets { get; init; } = [];
}
