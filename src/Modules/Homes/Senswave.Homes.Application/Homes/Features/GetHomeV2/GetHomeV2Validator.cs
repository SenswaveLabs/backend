namespace Senswave.Homes.Application.Homes.Features.GetHomeV2;

public class GetHomeV2Validator : AbstractValidator<GetHomeV2Query>
{
    public GetHomeV2Validator()
    {
        RuleFor(x => x.UserId)
            .NotEmpty();

        RuleFor(x => x.HomeId)
            .NotEmpty();
    }
}
