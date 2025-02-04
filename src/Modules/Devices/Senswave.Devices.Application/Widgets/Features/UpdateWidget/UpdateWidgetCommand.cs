using Senswave.Abstractions.Commands;
using System.Text.Json.Nodes;

namespace Senswave.Devices.Application.Widgets.Features.UpdateWidget;

public class UpdateWidgetCommand : ICommand
{
    public Guid WidgetId { get; set; } = Guid.Empty;
    public Guid OwnerId { get; set; } = Guid.Empty;

    public Guid OperationId { get; set; } = Guid.Empty;

    public string Name { get; set; } = string.Empty;

    public JsonObject Configuration { get; set; } = [];
}