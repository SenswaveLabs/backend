using FluentValidation;

namespace Senswave.Devices.Domain.Devices.TileTypes.Slider;

public class SliderDeviceTileValidator : AbstractValidator<SliderDeviceTile>
{
    // shortcut: native slider 5.0.1 allocates one entry per step; revisit this cap after upgrading it.
    private const int MaxSteps = 10_000;

    public SliderDeviceTileValidator()
    {
        RuleFor(x => x)
            .Must(x => double.IsFinite(x.Min) && double.IsFinite(x.Max) && double.IsFinite(x.Max - x.Min) && x.Max > x.Min)
            .WithErrorCode("InvalidSliderRange")
            .WithMessage("Slider requires a finite numeric range.");

        RuleFor(x => x.Configuration.Step)
            .Must((tile, step) => double.IsFinite(step) && step >= 0 && step <= tile.Max - tile.Min)
            .WithErrorCode("InvalidSliderStep")
            .WithMessage("Step must be between 0 and the slider range.");

        RuleFor(x => x.Configuration.Step)
            .Must((tile, step) => step == 0 || (tile.Max - tile.Min) / step <= MaxSteps)
            .WithErrorCode("InvalidSliderStep")
            .WithMessage($"Slider supports at most {MaxSteps} steps.");

        RuleFor(x => x.Configuration.Step)
            .Must(step => step >= 1 && step == Math.Truncate(step))
            .When(x => x.IsInteger)
            .WithErrorCode("InvalidSliderStep")
            .WithMessage("Integer slider step must be a whole number of at least 1.");

        RuleFor(x => x.Configuration.Unit)
            .NotNull()
            .MaximumLength(5)
            .WithErrorCode("UnitTooLong");
    }
}
