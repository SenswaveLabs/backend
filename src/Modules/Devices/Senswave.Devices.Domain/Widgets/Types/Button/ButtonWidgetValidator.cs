using Senswave.Devices.Domain.Widgets.Types.Base;
using Senswave.Devices.Domain.Widgets.Types.Validators;

namespace Senswave.Devices.Domain.Widgets.Types.Button;

public class ButtonWidgetValidator : BaseWidgetValidator<ButtonWidget>
{
    public ButtonWidgetValidator() : base()
    {
        RuleFor(x => x.Configuration.Value)
            .SetValidator(new BooleanValuePropertyValidator<ButtonWidget>())
            .SetValidator(new IntegerValuePropertyValidator<ButtonWidget>())
            .SetValidator(new NumberValuePropertyValidator<ButtonWidget>());
    }
}