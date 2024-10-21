using FluentValidation;

namespace Senswave.Homes.Application.Homes.Features.AcceptHomeInvitation;

public class AcceptHomeInvitationValidator : AbstractValidator<AcceptHomeInvitationCommand>
{
    public AcceptHomeInvitationValidator()
    {
        RuleFor(x => x.UserId)
            .NotEmpty();

        RuleFor(x => x.Password)
            .NotEmpty();
    }
}