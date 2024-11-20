using FluentValidation;

namespace Senswave.Devices.Application.Devices.Features.TileAction;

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
