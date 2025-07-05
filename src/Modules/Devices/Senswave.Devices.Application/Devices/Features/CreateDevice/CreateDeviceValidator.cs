using FluentValidation;
using Senswave.Infrastructure.Validation;
using Senswave.Shared.Entities;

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
            .MaximumLength(AllowedLengths.Icons.MaxLength);

        RuleFor(x => x.Name)
            .NotEmpty()
            .StandardCharacterSetWithSpace()
            .Length(AllowedLengths.Names.MinLength, AllowedLengths.Names.MaxLength);
    }
}