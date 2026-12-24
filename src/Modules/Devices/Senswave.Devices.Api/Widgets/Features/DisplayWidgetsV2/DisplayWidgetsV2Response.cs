using System.Text.Json.Nodes;

namespace Senswave.Devices.Api.Widgets.Features.DisplayWidgetsV2;

internal sealed class DisplayWidgetsV2Response
{
    public List<WidgetV2Dto> Items { get; init; } = [];

    /// <summary>
    /// All operations of the device, also those without widgets. The same on every page.
    /// </summary>
    public List<WidgetOperationV2Dto> Operations { get; init; } = [];
    public int Page { get; init; }
    public int PageSize { get; init; }
    public int TotalCount { get; init; }
    public PermissionsDto Permissions { get; init; } = new();
}

internal sealed class WidgetV2Dto
{
    public Guid Id { get; init; }
    public Guid OperationId { get; init; }
    public string OperationName { get; init; } = string.Empty;
    public string OperationType { get; init; } = string.Empty;
    public string Name { get; init; } = string.Empty;
    public string Type { get; init; } = string.Empty;
    public bool Enabled { get; init; }
    public JsonObject Configuration { get; init; } = [];
}
