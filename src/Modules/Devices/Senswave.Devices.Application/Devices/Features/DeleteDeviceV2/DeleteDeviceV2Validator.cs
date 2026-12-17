namespace Senswave.Devices.Application.Devices.Features.DeleteDeviceV2;

public class DeleteDeviceV2Validator : AbstractValidator<DeleteDeviceV2Command>
{
    public DeleteDeviceV2Validator()
    {
        RuleFor(x => x.UserId)
            .NotEmpty();
        RuleFor(x => x.DeviceId)
            .NotEmpty();
    }
}
