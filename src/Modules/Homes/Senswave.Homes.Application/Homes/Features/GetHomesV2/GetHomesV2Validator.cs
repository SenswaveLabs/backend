namespace Senswave.Homes.Application.Homes.Features.GetHomesV2;

public class GetHomesV2Validator : AbstractValidator<GetHomesV2Query>
{
    public GetHomesV2Validator()
    {
        RuleFor(x => x.Page)
            .GreaterThanOrEqualTo(1);

        RuleFor(x => x.Size)
            .GreaterThanOrEqualTo(1);

        RuleFor(x => x.UserId)
            .NotEmpty();
    }
}
