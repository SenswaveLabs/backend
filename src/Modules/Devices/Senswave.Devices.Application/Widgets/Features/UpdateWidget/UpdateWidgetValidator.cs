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

        RuleFor(x => x.OperationId)
            .NotEmpty();

        RuleFor(x => x.Name)
            .Empty()
            .When(x => string.IsNullOrWhiteSpace(x.Name))
            .Length(3, 64)
            .When(x => !string.IsNullOrWhiteSpace(x.Name));

        RuleFor(x => x.Icon)
            .Length(0, 128);

        RuleFor(x => x.Position.X)
            .InclusiveBetween(-1, 5); // -1 means that it should not be changed

        RuleFor(x => x.Position.Y)
            .GreaterThanOrEqualTo(-1); // -1 means that it should not be changed

        RuleFor(x => x.Position.Height)
            .GreaterThanOrEqualTo(0); // 0 means that it should not be changed

        RuleFor(x => x.Position.Width)
            .InclusiveBetween(0, 6); // 0 means that is should not be changed
    }
}