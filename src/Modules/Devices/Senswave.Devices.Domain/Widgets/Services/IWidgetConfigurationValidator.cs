using Senswave.Abstractions.Resulting;
using Senswave.Devices.Domain.Operations.Enums;
using Senswave.Devices.Domain.Widgets.Enums;

namespace Senswave.Devices.Domain.Widgets.Services;

public interface IWidgetConfigurationValidator
{
    Task<IResult<string>> Validate(WidgetType widgetType, string configuration, OperationType operationType);
}
