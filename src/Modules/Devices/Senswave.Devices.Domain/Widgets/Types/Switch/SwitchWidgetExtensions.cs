using Microsoft.Extensions.Logging;
using Senswave.Devices.Domain.Widgets.Entities;
using System.Text.Json;

namespace Senswave.Devices.Domain.Widgets.Types.Switch;

internal static class SwitchWidgetExtensions
{
    internal static SwitchWidget ToSwitchWidget(this Widget widget, ILogger<IWidget> logger)
    {
        var configuration = JsonSerializer
            .Deserialize<SwitchWidgetConfiguration>(widget.Configuration)!;

        return new SwitchWidget(widget, configuration, logger);
    }
}
