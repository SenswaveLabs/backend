using FluentValidation;

namespace Senswave.Homes.Application.ShareHomes.Features.HomeSharings;

public class HomeSharingsValidator : AbstractValidator<HomeSharingsQuery>
{
    public HomeSharingsValidator()
    {
        RuleFor(x => x.HomeId)
            .NotEmpty();

        RuleFor(x => x.UserId)
            .NotEmpty();
    }
}