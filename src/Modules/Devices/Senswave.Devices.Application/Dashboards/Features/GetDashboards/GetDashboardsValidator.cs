using FluentValidation;

namespace Senswave.Devices.Application.Dashboards.Features.GetDashboards;

public class GetDashboardsValidator : AbstractValidator<GetDashboardsQuery>
{
    public GetDashboardsValidator()
    {
        RuleFor(x => x.UserId)
            .NotEmpty();

        RuleFor(x => x.DeviceId)
            .NotEmpty();
    }
}
