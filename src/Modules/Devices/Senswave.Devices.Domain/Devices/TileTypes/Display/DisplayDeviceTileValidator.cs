using FluentValidation;

namespace Senswave.Devices.Domain.Devices.TileTypes.Display;

public class DisplayDeviceTileValidator : AbstractValidator<DisplayDeviceTile>
{
    private const int MaxReadings = 8;

    public DisplayDeviceTileValidator()
    {
        RuleFor(x => x.Configuration.Unit)
            .NotNull()
            .MaximumLength(5)
            .WithMessage("Unit must be at most 5 characters.")
            .WithErrorCode("UnitTooLong");

        RuleFor(x => x.Configuration.Label).MaximumLength(64);

        RuleFor(x => x.Configuration.Readings)
            .Must(readings => readings is { Count: <= MaxReadings } && readings.All(reading => reading is not null))
            .WithMessage($"Display supports at most {MaxReadings} additional readings.")
            .WithErrorCode("InvalidDisplayReadings");

        When(x => x.Configuration.Readings is not null && x.Configuration.Readings.All(reading => reading is not null), () =>
        {
            RuleForEach(x => x.Configuration.Readings).ChildRules(reading =>
            {
                reading.RuleFor(x => x.OperationId).NotEmpty();
                reading.RuleFor(x => x.Label).MaximumLength(64);
                reading.RuleFor(x => x.Unit).NotNull().MaximumLength(5);
            });

            RuleFor(x => x)
                .Must(HaveUniqueReadingsWithoutPrimary)
                .Must(UseSupportedDeviceOperations)
                .WithMessage("Additional readings must use unique Number, Integer or Boolean operations from this device and exclude the primary operation.")
                .WithErrorCode("InvalidDisplayReadings");
        });
    }

    private static bool HaveUniqueReadingsWithoutPrimary(DisplayDeviceTile tile)
    {
        var readingIds = tile.Configuration.Readings.Select(reading => reading.OperationId).ToList();
        return readingIds.Distinct().Count() == readingIds.Count && !readingIds.Contains(tile.PrimaryOperationId);
    }

    private static bool UseSupportedDeviceOperations(DisplayDeviceTile tile) =>
        tile.Configuration.Readings.All(reading =>
            tile.FindOperation(reading.OperationId) is { } operation &&
            DisplayDeviceTile.SupportedOperationTypes.Contains(operation.Type));
}
