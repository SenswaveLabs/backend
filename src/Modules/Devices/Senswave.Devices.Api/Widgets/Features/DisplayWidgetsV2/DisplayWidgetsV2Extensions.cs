using Senswave.Abstractions.Resulting;
using Senswave.Devices.Application.Widgets.Features.DisplayWidgetsV2;
using Senswave.Devices.Domain.Operations.Extensions;
using Senswave.Devices.Domain.Widgets.Extensions;

namespace Senswave.Devices.Api.Widgets.Features.DisplayWidgetsV2;

internal static class DisplayWidgetsV2Extensions
{
    internal static DisplayWidgetsV2Response ToResponse(this Result<WidgetsV2Model> result) => result.Data.ToResponse();

    internal static DisplayWidgetsV2Response ToResponse(this WidgetsV2Model model) => new()
    {
        Items = [.. model.Items.Select(x => x.ToDto())],
        Page = model.Page,
        PageSize = model.PageSize,
        TotalCount = model.TotalCount,
        Permissions = new PermissionsDto { Acts = model.CanAct, Manages = model.CanManage, Owns = model.IsOwner }
    };

    internal static WidgetV2Dto ToDto(this WidgetV2Model widget) => new()
    {
        Id = widget.Id,
        OperationId = widget.OperationId,
        OperationName = widget.OperationName,
        OperationType = widget.OperationType.FromOperationType(),
        Name = widget.Name,
        Type = widget.Type.FromWidgetType(),
        Enabled = widget.Enabled,
        Configuration = widget.Configuration
    };
}
