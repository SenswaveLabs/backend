using FluentValidation;

namespace Senswave.Devices.Application.ShareDevices.Features.DeviceSharings;

public class DeviceSharingsValidator : AbstractValidator<DeviceSharingsQuery>
{
    public DeviceSharingsValidator()
    {
        RuleFor(x => x.UserId)
            .NotEmpty();

        RuleFor(x => x.DeviceId)
            .NotEmpty();
    }
}