using FluentValidation;
using Senswave.Devices.Domain.ShareDevices.Enums;

namespace Senswave.Devices.Application.ShareDevices.Features.PutDeviceSharings;

public class PutDeviceSharingsValidator : AbstractValidator<PutDeviceSharingsCommand>
{
    public PutDeviceSharingsValidator()
    {
        RuleFor(x => x.FriendEmail)
            .NotEmpty();

        RuleFor(x => x.UserId)
            .NotEmpty();

        RuleFor(x => x.SharingType)
            .NotEqual(DeviceSharingType.Invalid)
            .NotEqual(DeviceSharingType.Empty);
    }
}