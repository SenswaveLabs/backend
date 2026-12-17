using Senswave.Abstractions.Entities;
using Senswave.Devices.Domain.Devices;
using Senswave.Infrastructure.Validation;

namespace Senswave.Devices.Application.Devices.Features.CreateDevice;

public class CreateDeviceValidator : AbstractValidator<CreateDeviceCommand>
{

    public CreateDeviceValidator()
    {
        RuleFor(x => x.UserId)
            .NotEmpty();

        RuleFor(x => x.HomeId)
            .NotEmpty();

        RuleFor(x => x.Icon)
            .StandardCharacterSet()
            .NotEmpty()
            .MaximumLength(AllowedLengths.Icons.MaxLength)
            .Must(icon => DeviceIconCatalog.Keys.Contains(icon))
            .WithMessage("The icon key is not supported for devices.")
            .WithErrorCode("UnsupportedDeviceIcon");

        RuleFor(x => x.Name)
            .NotEmpty()
            .StandardCharacterSetWithSpace()
            .Length(AllowedLengths.Names.MinLength, AllowedLengths.Names.MaxLength);
    }
}
