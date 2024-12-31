using Senswave.Abstractions.Resulting;
using Senswave.Devices.Domain.Widgets.Extensions;
using Senswave.Devices.Domain.Widgets.Models;

namespace Senswave.Devices.Api.Widgets.Features.DisplayWidget;

internal static class DisplayWidgetExtensions
{
    internal static DisplayWidgetDto ToDto(this DisplayWidgetModel model) => new()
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

    internal static DisplayWidgetDto ToDto(this Result<DisplayWidgetModel> result) => new()
    {
        Id = result.Data.Id,
        Name = result.Data.Name,
        Icon = result.Data.Icon,
        Type = result.Data.Type.FromWidgetType(),
        Position = result.Data.Position,
        Display = result.Data.Display,
        Enabled = result.Data.Enabled,
        CreatedAtUtc = result.Data.CreatedAtUtc,
        UpdatedAtUtc = result.Data.UpdatedAtUtc
    };
}
