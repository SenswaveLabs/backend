namespace Senswave.Devices.Application.Devices.Features.DisplayDevicesV2;

public class DisplayDevicesV2Validator : AbstractValidator<DisplayDevicesV2Query>
{
    public DisplayDevicesV2Validator()
    {
        RuleFor(x => x.HomeReferenceId)
            .NotEmpty()
            .When(x => x.HomeReferenceId.HasValue);

        RuleFor(x => x.UserId)
            .NotEmpty();

        RuleFor(x => x.Page)
            .GreaterThanOrEqualTo(1);

        RuleFor(x => x.Size)
            .GreaterThanOrEqualTo(1);
    }
}
