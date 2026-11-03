namespace Senswave.Devices.Application.Devices.Features.GetDevices;

public sealed class GetDevicesValidator : AbstractValidator<GetDevicesQuery>
{
    public GetDevicesValidator()
    {
        RuleFor(query => query.UserId)
            .NotEmpty();

        RuleFor(query => query.HomeId)
            .NotEmpty()
            .When(query => query.HomeId.HasValue);

        RuleFor(query => query.RoomId)
            .NotEmpty()
            .When(query => query.RoomId.HasValue);

        RuleFor(query => query.Page)
            .GreaterThanOrEqualTo(1);

        RuleFor(query => query.Size)
            .GreaterThanOrEqualTo(1);
    }
}
