using FluentValidation;

namespace Senswave.Devices.Application.Dashboards.Features.DisplayDashboards;

public class DisplayDashboardsValidator : AbstractValidator<DisplayDashboardsQuery>
{
    public DisplayDashboardsValidator()
    {
        RuleFor(x => x.UserId)
            .NotEmpty();

        RuleFor(x => x.DeviceId)
            .NotEmpty();
    }
}
