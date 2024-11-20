using FluentValidation;

namespace Senswave.Devices.Application.ShareDevices.Features.PostDeviceSharings;

public class PostDeviceSharingsValidator : AbstractValidator<PostDeviceSharingsCommand>
{
    public PostDeviceSharingsValidator()
    {
        RuleFor(x => x.FriendEmail)
            .NotEmpty();

        RuleFor(x => x.UserId)
            .NotEmpty();

        RuleForEach(x => x.DeviceSharings)
            .NotEmpty()
            .ChildRules(deviceSharing =>
            {
                deviceSharing.RuleFor(x => x.DeviceId)
                    .NotEmpty();
                deviceSharing.RuleFor(x => x.SharingType)
                    .NotEmpty();
            });

    }
}