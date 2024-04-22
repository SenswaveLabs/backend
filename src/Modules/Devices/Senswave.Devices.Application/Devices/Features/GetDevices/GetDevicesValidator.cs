using FluentValidation;

namespace Senswave.Devices.Application.Devices.Features.GetDevices;

public class GetDevicesValidator : AbstractValidator<GetDevicesQuery>
{
    public GetDevicesValidator()
    {
        RuleFor(x => x.UserId)
            .NotEmpty();

        RuleFor(x => x.HomeId)
            .NotEmpty();

        RuleFor(x => x.Page)
            .GreaterThanOrEqualTo(1);

        RuleFor(x => x.Size)
            .GreaterThanOrEqualTo(1);
    }
}
