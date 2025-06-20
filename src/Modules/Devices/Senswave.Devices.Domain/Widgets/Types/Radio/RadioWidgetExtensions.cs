using Microsoft.Extensions.Logging;
using Senswave.Devices.Domain.Operations.Factory;
using Senswave.Devices.Domain.Widgets.Entities;
using System.Text.Json;

namespace Senswave.Devices.Domain.Widgets.Types.Radio;

internal static class RadioWidgetExtensions
{
    internal static RadioWidget ToRadioWidget(this Widget widget, OperationFactory operationFactory, ILogger<IWidget> logger)
    {
        var configuration = JsonSerializer
            .Deserialize<RadioWidgetConfiguration>(widget.Configuration)!;

        return new RadioWidget(widget, configuration, operationFactory, logger);
    }
}
