using FluentValidation;

namespace Senswave.Devices.Domain.Widgets.Types.DisplayNumber;

public sealed class DisplayNumberWidgetValidator : BaseWidgetValidator<DisplayNumberWidget>
{
    public DisplayNumberWidgetValidator() : base()
    {
        RuleFor(x => x.Configuration.Unit)
            .Matches(@"^([a-zA-Z0-9°µΩ‰%±+\-?℃℉]{1,10})?$");
    }
}
