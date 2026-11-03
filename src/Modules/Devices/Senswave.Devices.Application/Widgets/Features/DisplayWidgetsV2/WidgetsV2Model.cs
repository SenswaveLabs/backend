using Senswave.Devices.Domain.Operations.Enums;
using Senswave.Devices.Domain.Widgets.Enums;
using System.Text.Json.Nodes;

namespace Senswave.Devices.Application.Widgets.Features.DisplayWidgetsV2;

public sealed class WidgetsV2Model
{
    public List<WidgetV2Model> Items { get; init; } = [];
    public int Page { get; init; }
    public int PageSize { get; init; }
    public int TotalCount { get; init; }
    public bool CanAct { get; init; }
    public bool CanManage { get; init; }
    public bool IsOwner { get; init; }
}

public sealed class WidgetV2Model
{
    public Guid Id { get; init; }
    public Guid OperationId { get; init; }
    public string OperationName { get; init; } = string.Empty;
    public OperationType OperationType { get; init; }
    public string Name { get; init; } = string.Empty;
    public WidgetType Type { get; init; }
    public bool Enabled { get; init; }
    public JsonObject Configuration { get; init; } = [];
}
