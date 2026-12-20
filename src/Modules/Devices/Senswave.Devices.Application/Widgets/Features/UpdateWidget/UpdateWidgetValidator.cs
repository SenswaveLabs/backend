using Senswave.Abstractions.Entities;
using Senswave.Infrastructure.Validation;

namespace Senswave.Devices.Application.Widgets.Features.UpdateWidget;

public class UpdateWidgetValidator : AbstractValidator<UpdateWidgetCommand>
{
    public UpdateWidgetValidator()
    {
        RuleFor(x => x.UserId)
            .NotEmpty();

        RuleFor(x => x.WidgetId)
            .NotEmpty();

        When(x => x.Name is not null, () =>
        {
            RuleFor(x => x.Name!)
                .StandardCharacterSetWithSpace()
                .Length(AllowedLengths.Names.MinLength, AllowedLengths.Names.MaxLength);
        });
    }
}
