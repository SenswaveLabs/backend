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
        // TODO: Fix this
        //Id = result.Data.Id,
        //DashboardId = result.Data.Dashboard.Id,
        //Name = result.Data.Layout.Name,
        //Icon = result.Data.Layout.Icon,
        //WidgetType = result.Data.Type.FromWidgetType(),
        //WidgetConfiguration = result.Data.Configuration,

        //Width = result.Data.Position.Width,
        //Height = result.Data.Position.Height,
        //X = result.Data.Position.X,
        //Y = result.Data.Position.Y,
        //IsEnabled = result.Data.Enabled,
        //Operation = result.Data.Operation.ToDto()
    };

    internal static OperationDto ToDto(this Operation operation)
    {
        var lastOperationValue = operation?.Values
            .OrderBy(x => x.ProcessedAtUtc)
            .LastOrDefault();

        return new OperationDto
        {
            Id = operation!.Id,
            Type = operation.Type.FromOperationType(),
            //Value = lastOperationValue?.Value ?? null, //TODO: Fix this
            ProcessedAtUtc = lastOperationValue?.ProcessedAtUtc ?? DateTime.MinValue
        };
    }
}
