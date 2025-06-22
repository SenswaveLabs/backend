using FluentValidation;
using Senswave.Devices.Domain.Widgets.Types.Radio.Model;

namespace Senswave.Devices.Domain.Widgets.Types.Radio;

public class RadioWidgetValidator : AbstractValidator<RadioWidget>
{
    public RadioWidgetValidator() : base()
    {
        RuleFor(x => x.Configuration.Options)
            .NotNull()
            .NotEmpty()
            .WithMessage("Options list must not be empty.")
            .Must(options => options.Count >= 2 && options.Count <= 10)
            .WithMessage("Options list must contain between 2 and 10 items.")
            .Must(HaveUniqueOptionNames)
            .WithMessage("OptionName must be unique across the list.")
            .Must(HaveUniqueDisplayNames)
            .WithMessage("DisplayName must be unique across the list.");

        RuleForEach(x => x.Configuration.Options).ChildRules(option =>
        {
            // DisplayName: 1-12 chars, unique, a-zA-Z0-9 and spaces
            option.RuleFor(x => x.DisplayName)
                .NotEmpty().WithMessage("DisplayName is required.")
                .Length(1, 12).WithMessage("DisplayName must be 1 to 12 characters.")
                .Matches(@"^[a-zA-Z0-9 -]+$").WithMessage("DisplayName must contain only a-zA-Z0-9 and spaces.");

            // OptionName: a-zA-Z0-9
            option.RuleFor(x => x.OptionName)
                .NotEmpty().WithMessage("OptionName is required.")
                .Matches(@"^[a-zA-Z0-9]+$").WithMessage("OptionName must contain only a-zA-Z0-9.");

            // Icon: max 30 chars, a-zA-Z0-9
            option.RuleFor(x => x.Icon)
                .MaximumLength(30).WithMessage("Icon must be at most 30 characters.")
                .Matches(@"^[a-zA-Z0-9-]*$").WithMessage("Icon must contain only a-zA-Z0-9.");
        });
    }

    private bool HaveUniqueOptionNames(List<RadioOption> options)
    {
        var names = options.Select(x => x.OptionName).ToList();
        return names.Distinct().Count() == names.Count;
    }

    private bool HaveUniqueDisplayNames(List<RadioOption> options)
    {
        var names = options.Select(x => x.DisplayName).ToList();
        return names.Distinct().Count() == names.Count;
    }
}

