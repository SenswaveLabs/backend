using Microsoft.Extensions.Logging;
using Senswave.Devices.Domain.Widgets.Entities;
using System.Text.Json;

namespace Senswave.Devices.Domain.Widgets.Types.Color;

internal static class ColorWidgetExtensions
{
    public static ColorWidget ToColorWidget(this Widget widget, ILogger<IWidget> logger)
    {
        var configuration = JsonSerializer
            .Deserialize<ColorWidgetConfiguration>(widget.Configuration)!;

        return new ColorWidget(widget, configuration, logger);
    }
}
