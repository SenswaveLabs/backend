using Senswave.Devices.Domain.Operations.Enums;
using Senswave.Devices.Domain.Widgets.Types.AbstractValueWidget;

namespace Senswave.Devices.Domain.Widgets.Types.Button;

public class ButtonValidator(OperationType type) : ValueWidgetValidator(type);