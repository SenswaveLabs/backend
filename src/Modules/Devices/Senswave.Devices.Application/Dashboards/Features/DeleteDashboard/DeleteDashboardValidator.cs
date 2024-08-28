using FluentValidation;

namespace Senswave.Devices.Application.Dashboards.Features.DeleteDashboard;

public class DeleteDashboardValidator: AbstractValidator<DeleteDashboardCommand>
{
    public DeleteDashboardValidator()
    {
        RuleFor(x => x.OwnerId)
            .NotEmpty();
        RuleFor(x => x.DashboardId)
            .NotEmpty();
    }
}