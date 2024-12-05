using FluentValidation;
using Senswave.Devices.Domain.ShareDevices.Enums;

namespace Senswave.Devices.Application.ShareDevices.Features.PostDeviceSharings;

public class PostDeviceSharingsValidator : AbstractValidator<PostDeviceSharingsCommand>
{
    public PostDeviceSharingsValidator()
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