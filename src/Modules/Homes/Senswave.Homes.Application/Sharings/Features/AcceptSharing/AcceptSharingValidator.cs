using FluentValidation;

namespace Senswave.Homes.Application.Sharings.Features.AcceptSharing;

public class AcceptSharingValidator : AbstractValidator<AcceptSharingCommand>
{
    public AcceptSharingValidator()
    {
        RuleFor(x => x.UserId)
            .NotEmpty();

        RuleFor(x => x.Password)
            .NotEmpty();
    }
}