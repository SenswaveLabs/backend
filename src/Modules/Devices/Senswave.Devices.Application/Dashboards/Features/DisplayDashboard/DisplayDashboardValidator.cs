using FluentValidation;

namespace Senswave.Devices.Application.Dashboards.Features.DisplayDashboard;

public class DisplayDashboardValidator : AbstractValidator<DisplayDashboardQuery>
{
    public DisplayDashboardValidator()
    {
        RuleFor(x => x.UserId)
            .NotEmpty();

        RuleFor(x => x.DashboardId)
            .NotEmpty();
    }
}
