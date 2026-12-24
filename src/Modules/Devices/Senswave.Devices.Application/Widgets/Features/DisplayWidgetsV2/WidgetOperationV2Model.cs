using Senswave.Devices.Domain.Operations.Enums;

namespace Senswave.Devices.Application.Widgets.Features.DisplayWidgetsV2;

public sealed class WidgetOperationV2Model
{
    public Guid Id { get; init; }

    public string Name { get; init; } = string.Empty;

    public OperationType Type { get; init; }
}
