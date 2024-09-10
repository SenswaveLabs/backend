using FluentValidation;

namespace Senswave.Devices.Application.Devices.Features.DeleteDevice;

public class DeleteDeviceValidator : AbstractValidator<DeleteDeviceCommand>
{
    public DeleteDeviceValidator()
    {
        RuleFor(x => x.OwnerId)
            .NotEmpty();
        RuleFor(x => x.DeviceId)
            .NotEmpty();
    }
}