using FluentValidation;

namespace Senswave.Devices.Application.Dashboards.Features.CreatedDashboard;

public class CreateDashboardValidator : AbstractValidator<CreateDashboardCommand>
{
    public CreateDashboardValidator()
    {
        RuleFor(x => x.UserId)
            .NotEmpty();
    }
}