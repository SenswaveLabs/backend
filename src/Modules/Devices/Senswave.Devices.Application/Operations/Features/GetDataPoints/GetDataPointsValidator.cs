namespace Senswave.Devices.Application.Operations.Features.GetDataPoints;

public class GetDataPointsValidator : AbstractValidator<GetDataPointsQuery>
{
    public GetDataPointsValidator()
    {
        RuleFor(x => x.UserId)
            .NotEmpty();

        RuleFor(x => x.DeviceId)
            .NotEmpty();
    }
}
