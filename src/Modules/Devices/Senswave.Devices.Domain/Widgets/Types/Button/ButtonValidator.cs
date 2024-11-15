using Senswave.Devices.Domain.Operations.Enums;

namespace Senswave.Devices.Domain.Widgets.Types.Button;

public class ButtonValidator(OperationType type) : ValueWidgetValidator(type);