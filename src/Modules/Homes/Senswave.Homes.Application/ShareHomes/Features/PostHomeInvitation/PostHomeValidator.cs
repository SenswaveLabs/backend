using FluentValidation;
using Senswave.Homes.Domain.ShareHomes.Enums;

namespace Senswave.Homes.Application.ShareHomes.Features.PostHomeInvitation;

public class PostHomeValidator : AbstractValidator<PostHomeInvitationCommand>
{
    public PostHomeValidator()
    {
        RuleFor(x => x.OwnerId)
            .NotEmpty();

        RuleFor(x => x.FriendEmail)
            .NotEmpty();

        RuleFor(x => x.HomeId)
            .NotEmpty();

        RuleFor(x => x.SharingType)
            .NotEqual(HomeSharingType.Invalid)
            .NotEqual(HomeSharingType.Empty);
    }
}