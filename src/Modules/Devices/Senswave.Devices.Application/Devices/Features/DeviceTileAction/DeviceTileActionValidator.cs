using FluentValidation;

namespace Senswave.Devices.Application.Devices.Features.DeviceTileAction;

public class DeviceTileActionValidator : AbstractValidator<DeviceTileActionCommand>
{
    public DeviceTileActionValidator()
    {
        RuleFor(x => x.DeviceId)
            .NotEmpty();

        RuleFor(x => x.UserId)
            .NotEmpty();
    }
}
