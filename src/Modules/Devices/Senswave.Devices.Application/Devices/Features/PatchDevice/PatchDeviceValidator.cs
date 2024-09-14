using FluentValidation;

namespace Senswave.Devices.Application.Devices.Features.PatchDevice;

public class PatchDeviceValidator: AbstractValidator<PatchDeviceCommand>
{
    public PatchDeviceValidator()
    {
        RuleFor(x => x.OwnerId)
            .NotEmpty();

        RuleFor(x => x.DeviceId)
            .NotEmpty();
        
        RuleFor(x => x.Name)
            .Empty()
            .When(x => string.IsNullOrWhiteSpace(x.Name))
            .Length(3, 64)
            .When(x => !string.IsNullOrWhiteSpace(x.Name));

        RuleFor(x => x.Icon)
            .Length(0, 128);

    }
}