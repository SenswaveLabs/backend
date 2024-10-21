using FluentValidation;

namespace Senswave.Homes.Application.Homes.Features.PostHomeInvitation;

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
            .NotNull();
    }
}