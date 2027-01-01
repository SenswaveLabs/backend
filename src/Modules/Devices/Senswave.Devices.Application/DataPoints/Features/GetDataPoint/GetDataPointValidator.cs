namespace Senswave.Devices.Application.DataPoints.Features.GetDataPoint;

public class GetDataPointValidator : AbstractValidator<GetDataPointQuery>
{
    public GetDataPointValidator()
    {
        RuleFor(x => x.UserId)
            .NotEmpty();

        RuleFor(x => x.DataPointId)
            .NotEmpty();
    }
}
