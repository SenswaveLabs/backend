using FluentValidation;

namespace Senswave.Devices.Application.Dashboards.Features.CreateDashboard;

public class CreateDashboardValidator : AbstractValidator<CreateDashboardCommand>
{
    public CreateDashboardValidator()
    {
        RuleFor(x => x.UserId)
            .NotEmpty();
    }
}