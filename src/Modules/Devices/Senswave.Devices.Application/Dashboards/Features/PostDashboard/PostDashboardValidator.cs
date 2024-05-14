using FluentValidation;

namespace Senswave.Devices.Application.Dashboards.Features.PostDashboard;

public class PostDashboardValidator: AbstractValidator<PostDashboardCommand>
{
    public PostDashboardValidator()
    {
        RuleFor(x => x.OwnerId)
            .NotEmpty();

        RuleFor(x => x.DeviceId)
            .NotEmpty();

        RuleFor(x => x.Icon)
            .Length(1, 100);

        RuleFor(x => x.Name)
            .Length(1, 100);
        
        RuleFor(x => x.Columns)
            .InclusiveBetween(1, 6);
    }
}