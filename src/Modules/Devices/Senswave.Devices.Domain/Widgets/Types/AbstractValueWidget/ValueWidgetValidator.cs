using Senswave.Devices.Domain.Operations.Enums;
using Senswave.Devices.Domain.Widgets.Types.Validators.ValueProperty;

namespace Senswave.Devices.Domain.Widgets.Types.AbstractValueWidget;

public class ValueWidgetValidator : BaseWidgetValidator<ValueWidget>
{
    public ValueWidgetValidator(OperationType type) : base(type)
    {
        RuleFor(x => x.Value)
            .SetValidator(new BooleanValuePropertyValidator<ValueWidget>(type))
            .SetValidator(new TextValuePropertyValidator<ValueWidget>(type))
            .SetValidator(new IntegerValuePropertyValidator<ValueWidget>(type))
            .SetValidator(new NumberValuePropertyValidator<ValueWidget>(type));
    }
}
