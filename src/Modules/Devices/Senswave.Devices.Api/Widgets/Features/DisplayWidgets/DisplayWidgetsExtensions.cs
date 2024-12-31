using Senswave.Abstractions.Resulting;
using Senswave.Devices.Api.Widgets.Features.DisplayWidget;
using Senswave.Devices.Domain.Widgets.Models;

namespace Senswave.Devices.Api.Widgets.Features.DisplayWidgets;

internal static class DisplayWidgetsExtensions
{
    public static DisplayWidgetsResponse ToResponse(this Result<List<DisplayWidgetModel>> result) => new()
    {
        Items = result.Data.Select(x => x.ToDto()).ToList()
    };
}
