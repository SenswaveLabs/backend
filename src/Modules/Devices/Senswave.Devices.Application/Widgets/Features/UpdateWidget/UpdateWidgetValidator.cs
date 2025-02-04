using FluentValidation;

namespace Senswave.Devices.Application.Widgets.Features.UpdateWidget;

public class UpdateWidgetValidator : AbstractValidator<UpdateWidgetCommand>
{
    public UpdateWidgetValidator()
    {
        RuleFor(x => x.WidgetId)
            .NotEmpty();

        RuleFor(x => x.OwnerId)
            .NotEmpty();
    }
}