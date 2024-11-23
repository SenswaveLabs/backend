using FluentValidation;
using Senswave.Devices.Domain.Operations.Enums;
using Senswave.Devices.Domain.Widgets.Types.Validators.ValueProperty;

namespace Senswave.Devices.Domain.Widgets.Types.RadioButton;

public class RadioButtonValidator : BaseWidgetValidator<RadioButtonWidget>
{
    public RadioButtonValidator(OperationType type) : base(type)
    {
        RuleFor(x => x.Options)
            .NotNull()
            .NotEmpty()
            .Must(x => x.Count > 1)
            .Must(x => x.Count < 6);

        RuleForEach(x => x.Options)
            .NotNull()
            .NotEmpty()
            .ChildRules(y =>
            {
                y.RuleFor(z => z.Icon)
                    .MinimumLength(1)
                    .MaximumLength(256);


                y.RuleFor(z => z.Name)
                    .MinimumLength(1)
                    .MaximumLength(16);

                y.RuleFor(z => z.Value)
                    .SetValidator(new TextValuePropertyValidator<RadioButtonOption>(type))
                    .SetValidator(new NumberValuePropertyValidator<RadioButtonOption>(type))
                    .SetValidator(new IntegerValuePropertyValidator<RadioButtonOption>(type));

                y.RuleFor(z => z.Order)
                    .GreaterThanOrEqualTo(0);
            });

        RuleFor(widget => widget.Options)
            .NotNull()
            .Must(options => options.Select(option => option.Value).Distinct().Count() == options.Count)
            .WithMessage("Duplicate values are not allowed.");

        RuleFor(widget => widget.Options)
            .NotNull()
            .Must(options => options.Select(option => option.Name).Distinct().Count() == options.Count)
            .WithMessage("Duplicate names are not allowed.");

        RuleFor(widget => widget.Options)
            .NotNull()
            .Must(options => options.Select(option => option.Order).Distinct().Count() == options.Count)
            .WithMessage("Duplicate order is not allowed.");
    }
}