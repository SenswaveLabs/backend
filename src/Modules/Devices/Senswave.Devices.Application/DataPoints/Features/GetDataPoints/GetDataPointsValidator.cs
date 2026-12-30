namespace Senswave.Devices.Application.DataPoints.Features.GetDataPoints;

public class GetDataPointsValidator : AbstractValidator<GetDataPointsQuery>
{
    private const int MaxPageSize = 100;

    public GetDataPointsValidator()
    {
        RuleFor(x => x.UserId)
            .NotEmpty();

        RuleFor(x => x.HomeId)
            .NotEmpty();

        RuleFor(x => x.Page)
            .GreaterThanOrEqualTo(1);

        RuleFor(x => x.Size)
            .InclusiveBetween(1, MaxPageSize);
    }
}
