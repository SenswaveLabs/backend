using Senswave.Devices.Api.Dashboards.Features.Shared;
using Senswave.Devices.Api.Widgets.Features.Action;
using Senswave.Devices.Api.Widgets.Features.DisplayWidgets;
using Senswave.Devices.Api.Widgets.Features.GetWidget;
using Senswave.Devices.Api.Widgets.Features.PatchWidget;
using Senswave.Devices.Api.Widgets.Features.PostWidget;
using Senswave.Devices.Api.Widgets.Features.Shared;
using Senswave.Devices.Application.Operations.Extensions;
using Senswave.Devices.Application.Widgets.Features.Action;
using Senswave.Devices.Application.Widgets.Features.PatchWidget;
using Senswave.Devices.Application.Widgets.Features.PostWidget;
using Senswave.Devices.Domain.Operations.Entities;
using Senswave.Devices.Domain.Widgets.Entities;
using Senswave.Devices.Domain.Widgets.Extensions;
using Senswave.Devices.Domain.Widgets.Models;
using Senswave.Devices.Domain.Widgets.ValueObjects;

namespace Senswave.Devices.Api.Widgets.Extensions;

internal static class WidgetExtensions
{
    public static DisplayWidgetListDto ToResponse(this List<DisplayWidgetModel> widgets) => new()
    {
        Items = widgets.Select(x => x.ToDto()).ToList()
    };

    public static DisplayWidgetDto ToDto(this DisplayWidgetModel model) => new()
    {
        Id = model.Id,
        Name = model.Name,
        Icon = model.Icon,
        Type = model.Type.FromWidgetType(),
        Position = model.Position,
        Display = model.Display,
        Enabled = model.Enabled,
        CreatedAtUtc = model.CreatedAtUtc,
        UpdatedAtUtc = model.UpdatedAtUtc
    };

    public static WidgetActionCommand ToCommand(this WidgetActionDto dto, Guid userId, Guid deviceId) => new()
    {
        WidgetId = deviceId,
        UserId = userId,
        Value = dto.Value
    };

    public static WidgetDto ToDto(this Widget widget) => new()
    {
        Id = widget.Id,
        Name = widget.Layout.Name,
        Icon = widget.Layout.Icon,
        Width = widget.Position.Width,
        Height = widget.Position.Height,
        X = widget.Position.X,
        Y = widget.Position.Y,
        WidgetType = widget.Type.FromWidgetType(),
        IsEnabled = widget.WidgetEnabled,
        Operation = widget.Operation.ToDto()
    };

    public static OperationDTO ToDto(this Operation operation)
    {
        var lastOperationValue = operation?.OperationValues
            .OrderBy(x => x.ProcessedAtUtc)
            .LastOrDefault();

        return new OperationDTO
        {
            Id = operation!.Id,
            Type = operation.OperationType.FromOperationType(),
            Value = lastOperationValue?.Value ?? string.Empty,
            ProcessedAtUtc = lastOperationValue?.ProcessedAtUtc ?? DateTime.MinValue
        };
    }

    public static FullWidgetDto ToResponse(this Widget widget) => new()
    {
        Id = widget.Id,
        DashboardId = widget.Dashboard.Id,
        Name = widget.Layout.Name,
        Icon = widget.Layout.Icon,
        WidgetType = widget.Type.FromWidgetType(),
        WidgetConfiguration = widget.WidgetConfiguration,

        Width = widget.Position.Width,
        Height = widget.Position.Height,
        X = widget.Position.X,
        Y = widget.Position.Y,
        IsEnabled = widget.WidgetEnabled,
        Operation = widget.Operation.ToDto()
    };

    public static PostWidgetCommand? ToCommand(this PostWidgetDto dto, Guid ownerId) => new()
    {
        OwnerId = ownerId,
        DashboardId = dto.DashboardId,
        OperationId = dto.OperationId,

        Icon = dto.Icon,
        Name = dto.Name,
        Position = dto.Position.ToWidgetPosition(),
        WidgetConfiguration = dto.WidgetConfiguration,
        WidgetType = dto.WidgetType.ToWidgetType()
    };

    public static WidgetPosition ToWidgetPosition(this PositionDto dto) => new()
    {
        X = dto.X,
        Y = dto.Y,
        Width = dto.Width,
        Height = dto.Height
    };

    public static PatchWidgetCommand ToCommand(this PatchWidgetDto dto, Guid userId, Guid widgetId) => new()
    {
        WidgetId = widgetId,
        OwnerId = userId,

        DashboardId = dto.DashboardId,
        OperationId = dto.OperationId,

        Name = dto.Name,
        Icon = dto.Icon,

        Position = dto.Position.ToWidgetPosition(),
        WidgetConfiguration = dto.WidgetConfiguration,

        WidgetType = dto.WidgetType.ToWidgetType()
    };
}