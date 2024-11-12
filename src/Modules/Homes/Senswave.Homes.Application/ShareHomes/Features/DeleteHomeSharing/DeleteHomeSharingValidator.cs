using System.Data;
using FluentValidation;

namespace Senswave.Homes.Application.ShareHomes.Features.DeleteHomeSharing;

public class DeleteHomeSharingValidator : AbstractValidator<DeleteHomeSharingCommand>
{
    public DeleteHomeSharingValidator()
    {
        RuleFor(x => x.UserId)
           .NotEmpty();

        RuleFor(x => x.HomeSharingId)
           .NotEmpty();
    }
}