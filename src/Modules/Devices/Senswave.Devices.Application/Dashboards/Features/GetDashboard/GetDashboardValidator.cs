using FluentValidation;

namespace Senswave.Devices.Application.Dashboards.Features.DisplayDashboard;

public class GetDashboardValidator : AbstractValidator<GetDashboardQuery>
{
    public GetDashboardValidator()
    {
        RuleFor(x => x.UserId)
            .NotEmpty();

        RuleFor(x => x.DashboardId)
            .NotEmpty();
    }
}
