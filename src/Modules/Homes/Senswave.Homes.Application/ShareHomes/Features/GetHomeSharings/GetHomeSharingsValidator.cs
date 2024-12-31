using FluentValidation;

namespace Senswave.Homes.Application.ShareHomes.Features.GetHomeSharings;

public class GetHomeSharingsValidator : AbstractValidator<GetHomeSharingsQuery>
{
    public GetHomeSharingsValidator()
    {
        RuleFor(x => x.HomeId)
            .NotEmpty();

        RuleFor(x => x.UserId)
            .NotEmpty();
    }
}