using Senswave.Devices.Domain.Operations.Enums;

namespace Senswave.Devices.Domain.Widgets.Types.Switch;

public class SwitchValidator(OperationType type) : BaseWidgetValidator<SwitchWidget>(type);