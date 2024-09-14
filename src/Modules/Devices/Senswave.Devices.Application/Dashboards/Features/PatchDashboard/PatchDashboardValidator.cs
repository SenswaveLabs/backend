using FluentValidation;

namespace Senswave.Devices.Application.Dashboards.Features.PatchDashboard;

public class PatchDashboardValidator: AbstractValidator<PatchDashboardCommand>
{
    public PatchDashboardValidator()
    {
        RuleFor(x => x.DashboardId)
            .NotEmpty();

        RuleFor(x => x.OwnerId)
            .NotEmpty();

        RuleFor(x => x.Columns)
            .InclusiveBetween(0, 6);

        RuleFor(x => x.Name)
            .Empty()
            .When(x => string.IsNullOrWhiteSpace(x.Name))
            .Length(3, 64)
            .When(x => !string.IsNullOrWhiteSpace(x.Name));

        RuleFor(x => x.Icon)
            .Length(0, 128);
    }
    
}