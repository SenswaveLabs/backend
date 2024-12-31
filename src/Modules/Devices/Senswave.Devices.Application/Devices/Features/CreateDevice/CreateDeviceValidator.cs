using FluentValidation;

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
            .Length(0, 128);

        RuleFor(x => x.Name)
            .NotEmpty()
            .Length(3, 64);
    }
}