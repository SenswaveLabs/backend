using Senswave.Abstractions.Resulting;
using Senswave.Devices.Domain.Operations.Entities;
using Senswave.Devices.Domain.Operations.Extensions;
using Senswave.Devices.Domain.Widgets.Entities;
using Senswave.Devices.Domain.Widgets.Extensions;

namespace Senswave.Devices.Api.Widgets.Features.GetWidget;

internal static class GetWidgetExtensions
{
    public static GetWidgetResponse ToResponse(this Result<Widget> result) => new()
    {
        Id = result.Data.Id,
        DashboardId = result.Data.Dashboard.Id,
        Name = result.Data.Layout.Name,
        Icon = result.Data.Layout.Icon,
        WidgetType = result.Data.Type.FromWidgetType(),
        WidgetConfiguration = result.Data.WidgetConfiguration,

        Width = result.Data.Position.Width,
        Height = result.Data.Position.Height,
        X = result.Data.Position.X,
        Y = result.Data.Position.Y,
        IsEnabled = result.Data.WidgetEnabled,
        Operation = result.Data.Operation.ToDto()
    };

    internal static OperationDto ToDto(this Operation operation)
    {
        var lastOperationValue = operation?.OperationValues
            .OrderBy(x => x.ProcessedAtUtc)
            .LastOrDefault();

        return new OperationDto
        {
            Id = operation!.Id,
            Type = operation.OperationType.FromOperationType(),
            Value = lastOperationValue?.Value ?? string.Empty,
            ProcessedAtUtc = lastOperationValue?.ProcessedAtUtc ?? DateTime.MinValue
        };
    }
}
