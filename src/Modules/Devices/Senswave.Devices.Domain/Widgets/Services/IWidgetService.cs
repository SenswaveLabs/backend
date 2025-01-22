using Senswave.Abstractions.Resulting;
using Senswave.Devices.Domain.Operations.Enums;
using Senswave.Devices.Domain.Widgets.Enums;

namespace Senswave.Devices.Domain.Widgets.Services;

public interface IWidgetService
{
    Task<Result<string>> AssembleValue(Guid widgetId, string value, CancellationToken cancellationToken);
    Task<Result<string>> Validate(WidgetType widgetType, string configuration, OperationType operationType);
}
