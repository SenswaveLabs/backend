using FluentValidation;
using Senswave.Devices.Domain.Widgets.Enums;

namespace Senswave.Devices.Application.Widgets.Features.CreateWidget;

public class CreateWidgetValidator : AbstractValidator<CreateWidgetCommand>
{
    public CreateWidgetValidator()
    {
        RuleFor(x => x.UserId)
            .NotEmpty();

        RuleFor(x => x.OperationId)
            .NotEmpty();

        RuleFor(x => x.Name)
            .Length(3, 64);

        RuleFor(x => x.Type)
            .NotEqual(WidgetType.Invalid)
            .NotEqual(WidgetType.Empty);
    }
}