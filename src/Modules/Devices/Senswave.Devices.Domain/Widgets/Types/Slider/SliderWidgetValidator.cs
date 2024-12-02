using FluentValidation;
using Senswave.Devices.Domain.Operations.Enums;
using Senswave.Devices.Domain.Widgets.Types.Switch;

namespace Senswave.Devices.Domain.Widgets.Types.Slider;

public class SliderWidgetValidator(OperationType type) : BaseWidgetValidator<SliderWidget>(type);
