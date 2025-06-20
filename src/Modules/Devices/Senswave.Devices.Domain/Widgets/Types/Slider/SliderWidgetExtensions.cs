using Microsoft.Extensions.Logging;
using Senswave.Devices.Domain.Operations.Factory;
using Senswave.Devices.Domain.Widgets.Entities;
using System.Text.Json;

namespace Senswave.Devices.Domain.Widgets.Types.Slider;

internal static class SliderWidgetExtensions
{
    internal static SliderWidget ToSliderWidget(this Widget widget, OperationFactory operationFactory, ILogger<IWidget> logger)
    {
        var configuration = JsonSerializer
            .Deserialize<SliderWidgetConfiguration>(widget.Configuration)!;

        return new SliderWidget(widget, configuration, operationFactory, logger);
    }
}
