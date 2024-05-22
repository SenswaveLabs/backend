using Senswave.Devices.Api.Dashboards.Contracts.GetDashboards;
using Senswave.Devices.Api.Dashboards.Contracts.GetWidget;
using Senswave.Devices.Api.Dashboards.Contracts.PatchDashboard;
using Senswave.Devices.Api.Dashboards.Contracts.PostDashboard;
using Senswave.Devices.Api.Dashboards.Contracts.PostWidget;
using Senswave.Devices.Api.Dashboards.Contracts.Shared;
using Senswave.Devices.Application.Dashboards.Features.PatchDashboard;
using Senswave.Devices.Application.Dashboards.Features.PostDashboard;
using Senswave.Devices.Application.Dashboards.Features.PostWidget;
using Senswave.Devices.Domain.Dashboards.Entities;
using Senswave.Devices.Domain.Dashboards.ValueObjects;
using Senswave.Devices.Domain.Enums;
using Senswave.Devices.Domain.Operations.Entities;

namespace Senswave.Devices.Api.Dashboards.Extensions;

internal static class DashboardExtensions
{
    public static DashboardListItemDTO ToListDto(this Dashboard dashboard)
    {
        return new DashboardListItemDTO
        {
            Id = dashboard.Id,
            Name = dashboard.Bar.Name,
            Icon = dashboard.Bar.Icon
        };
    }

    public static DashboardDTO ToDto(this Dashboard dashboard)
    {
        var widgetDtos = dashboard.Widgets
            .Select(x => x.ToDto())
            .ToList();

        return new DashboardDTO
        {
            Id = dashboard.Id,
            Name = dashboard.Bar.Name,
            Icon = dashboard.Bar.Icon,
            Columns = dashboard.Layout.Columns,
            Rows = dashboard.Layout.Rows,
            Widgets = widgetDtos
        };
    }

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

    public static PostDashboardCommand ToCommand(this PostDashboardDto dto, Guid ownerId)
    {
        return new PostDashboardCommand
        {
            OwnerId = ownerId,
            DeviceId = dto.DeviceId,

            Name = dto.Name,
            Icon = dto.Icon,

            Columns = dto.Columns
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
            Position = new WidgetPosition
            {
                X = dto.Position.X,
                Y = dto.Position.Y,
                Height = dto.Position.Height,
                Width = dto.Position.Width
            },
            
            WidgetConfiguration = dto.WidgetConfiguration
        };

        try
        {
            command.WidgetType = (WidgetType) Enum.Parse(typeof(WidgetType), dto.WidgetType);
        }
        catch (Exception ex) when (ex is ArgumentNullException || ex is ArgumentException || ex is OverflowException || ex is InvalidOperationException)
        {
            return null;
        }

        return command;
    }

    public static PatchDashboardCommand ToCommand(this PatchDashboardDto dto, Guid userId, Guid dashboardId)
        => new PatchDashboardCommand
        {
            DashboardId = dashboardId,
            OwnerId = userId,

            DeviceId = dto.DeviceId,
            Name = dto.Name,
            Icon = dto.Icon,

            Columns = dto.Columns
        };

}
