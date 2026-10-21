using FluentValidation;

namespace Senswave.Devices.Domain.Devices.TileTypes.Display;

public class DisplayDeviceTileValidator : AbstractValidator<DisplayDeviceTile>
{
    public DisplayDeviceTileValidator()
    {
        RuleFor(x => x.Configuration.Unit)
            .NotNull()
            .MaximumLength(5)
            .WithMessage("Unit must be at most 5 characters.")
            .WithErrorCode("UnitTooLong");

        RuleFor(x => x.Configuration.Label).MaximumLength(64);

        RuleFor(x => x.Configuration.Readings)
            .Must(readings => readings is { Count: <= 8 } && readings.All(reading => reading is not null))
            .WithMessage("Display supports at most 8 additional readings.")
            .WithErrorCode("InvalidDisplayReadings");

        When(x => x.Configuration.Readings is not null && x.Configuration.Readings.All(reading => reading is not null), () =>
        {
            RuleForEach(x => x.Configuration.Readings).ChildRules(reading =>
            {
                reading.RuleFor(x => x.OperationId).NotEmpty();
                reading.RuleFor(x => x.Label).MaximumLength(64);
                reading.RuleFor(x => x.Unit).NotNull().MaximumLength(5);
            });
        });
    }
}
