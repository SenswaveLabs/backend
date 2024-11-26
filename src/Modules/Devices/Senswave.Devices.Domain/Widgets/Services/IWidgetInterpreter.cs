using Senswave.Abstractions.Resulting;
using Senswave.Devices.Domain.Widgets.Entities;
using Senswave.Devices.Domain.Widgets.Models;

namespace Senswave.Devices.Domain.Widgets.Services;

public interface IWidgetInterpreter
{
    Task<Result<DisplayWidgetModel>> Interpret(Guid widgetId, CancellationToken cancellationToken);
    Task<Result<DisplayWidgetModel>> Interpret(Widget widget);
}
