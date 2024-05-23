using Senswave.Devices.Api.Dashboards.Contracts.GetWidget;
using Senswave.Devices.Api.Dashboards.Contracts.PatchWidget;
using Senswave.Devices.Api.Dashboards.Contracts.PostWidget;
using Senswave.Devices.Api.Dashboards.Contracts.Shared;
using Senswave.Devices.Application.Dashboards.Features.PatchWidget;
using Senswave.Devices.Application.Dashboards.Features.PostWidget;
using Senswave.Devices.Domain.Dashboards.Entities;
using Senswave.Devices.Domain.Dashboards.ValueObjects;
using Senswave.Devices.Domain.Enums;
using Senswave.Devices.Domain.Operations.Entities;

namespace Senswave.Devices.Api.Dashboards.Extensions;

internal static class WidgetExtensions
{
    public static WidgetDTO ToDto(this Widget widget)
    {
        return new WidgetDTO
        {
            Id = widget.Id,
            Name = widget.Layout.Name,
            Icon = widget.Layout.Icon,
            Width = widget.Position.Width,
            Height = widget.Position.Height,
            X = widget.Position.X,
            Y = widget.Position.Y,
            IsEnabled = widget.WidgetEnabled,
            Operation = widget.Operation.ToDto()
        };
    }
    
    public static OperationDTO ToDto(this Operation operation)
    {
        var lastOperationValue = operation?.OperationValues
            .OrderBy(x => x.ProcessedAtUtc)
            .LastOrDefault();

        return new OperationDTO
        {
            Id = operation!.Id,
            Type = Enum.GetName(typeof(OperationType), operation.OperationType)!,
            Value = lastOperationValue?.Value ?? string.Empty,
            ProcessedAtUtc = lastOperationValue?.ProcessedAtUtc ?? DateTime.MinValue
        };
    }
    
    public static WidgetResponse ToResponse(this Widget widget)
    {
        return new WidgetResponse
        {
            Id = widget.Id,
            DashboardId = widget.Dashboard.Id,
            Name = widget.Layout.Name,
            Icon = widget.Layout.Icon,
            WidgetType = Enum.GetName(typeof(WidgetType), widget.Type)!,
            WidgetConfiguration = widget.WidgetConfiguration,

            Width = widget.Position.Width,
            Height = widget.Position.Height,
            X = widget.Position.X,
            Y = widget.Position.Y,
            IsEnabled = widget.WidgetEnabled,
            Operation = widget.Operation.ToDto()
        };
    }
    
    public static PostWidgetCommand? ToCommand(this PostWidgetDto dto, Guid ownerId)
    {
        var command =  new PostWidgetCommand
        {
            OwnerId = ownerId,
            DashboardId = dto.DashboardId,
            OperationId = dto.OperationId,

            Icon = dto.Icon,
            Name = dto.Name,
            Position = dto.Position.ToWidgetPosition(),
            WidgetConfiguration = dto.WidgetConfiguration,
            WidgetType = null
        };

        try
        {
            command.WidgetType = (WidgetType) Enum.Parse(typeof(WidgetType), dto.WidgetType);
        }
        catch (Exception ex) when (ex is ArgumentNullException || ex is ArgumentException || ex is OverflowException || ex is InvalidOperationException)
        {}

        return command;
    }

    public static WidgetPosition ToWidgetPosition(this PositionDto dto)
        => new WidgetPosition
        {
            X = dto.X,
            Y = dto.Y,
            Width = dto.Width,
            Height = dto.Height
        };

    public static PatchWidgetCommand ToCommand(this PatchWidgetDto dto, Guid userId, Guid widgetId)
    {
        var command = new PatchWidgetCommand
        {
            WidgetId = widgetId,
            OwnerId = userId,

            DashboardId = dto.DashboardId,
            OperationId = dto.OperationId,

            Name = dto.Name,
            Icon = dto.Icon,

            Position = dto.Position.ToWidgetPosition(),
            WidgetConfiguration = dto.WidgetConfiguration,

            WidgetType = null
        };

        try
        {
            command.WidgetType = (WidgetType)Enum.Parse(typeof(WidgetType), dto.WidgetType);
        }
        catch (Exception ex) when (ex is ArgumentNullException || ex is ArgumentException || ex is OverflowException ||
                                   ex is InvalidOperationException){}

        return command;
    }
}