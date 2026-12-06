using FluentValidation;

namespace Senswave.Devices.Domain.Devices.TileTypes.Options;

public class OptionsDeviceTileValidator : AbstractValidator<OptionsDeviceTile>
{
    public OptionsDeviceTileValidator()
    {
        RuleFor(x => x.Choices)
            .Must(choices => choices.Count is >= 2 and <= 10)
            .WithErrorCode("InvalidOptionsCount")
            .WithMessage("Options tile requires between 2 and 10 choices.");

        RuleFor(x => x.Choices)
            .Must(choices => choices.All(choice => !string.IsNullOrWhiteSpace(choice)) && choices.Distinct().Count() == choices.Count)
            .WithErrorCode("InvalidOptionsNames")
            .WithMessage("Options choices must have unique, non-empty names.");
    }
}
