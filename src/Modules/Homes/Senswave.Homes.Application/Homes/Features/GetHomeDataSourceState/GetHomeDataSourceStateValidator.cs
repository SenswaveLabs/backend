namespace Senswave.Homes.Application.Homes.Features.GetHomeDataSourceState;

public class GetHomeDataSourceStateValidator : AbstractValidator<GetHomeDataSourceStateQuery>
{
    public GetHomeDataSourceStateValidator()
    {
        RuleFor(x => x.UserId)
            .NotEmpty();

        RuleFor(x => x.HomeId)
            .NotEmpty();
    }
}
