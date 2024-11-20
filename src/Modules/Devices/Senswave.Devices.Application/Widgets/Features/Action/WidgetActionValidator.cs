using FluentValidation;

namespace Senswave.Devices.Application.Widgets.Features.Action;

public class WidgetActionValidator : AbstractValidator<WidgetActionCommand>
{
    public WidgetActionValidator()
    {
        RuleFor(x => x.WidgetId)
            .NotEmpty();

        RuleFor(x => x.UserId)
            .NotEmpty();
    }
}
