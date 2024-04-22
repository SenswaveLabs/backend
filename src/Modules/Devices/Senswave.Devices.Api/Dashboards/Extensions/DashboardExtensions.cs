using Senswave.Devices.Api.Dashboards.Contracts.GetDashboard;
using Senswave.Devices.Api.Dashboards.Contracts.GetDashboards;
using Senswave.Devices.Domain.Dashboards.Entities;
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
            Icon = dashboard.Bar.IconReference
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
            Icon = dashboard.Bar.IconReference,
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
            Type = nameof(operation.OperationType),
            Value = lastOperationValue?.Value ?? string.Empty,
            ProcessedAtUtc = lastOperationValue?.ProcessedAtUtc ?? DateTime.MinValue
        };
    }
}
