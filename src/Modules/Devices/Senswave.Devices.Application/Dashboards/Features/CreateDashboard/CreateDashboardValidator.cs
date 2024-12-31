using FluentValidation;

namespace Senswave.Devices.Application.Dashboards.Features.CreatedDashboard;

public class CreateDashboardValidator : AbstractValidator<CreateDashboardCommand>
{
    public CreateDashboardValidator()
    {
        RuleFor(x => x.UserId)
            .NotEmpty();

        RuleFor(x => x.DeviceId)
            .NotEmpty();

        RuleFor(x => x.Icon)
            .Length(0, 128);

        RuleFor(x => x.Name)
            .Length(3, 64);

        RuleFor(x => x.Columns)
            .InclusiveBetween(1, 6);

        RuleFor(x => x.Rows)
            .InclusiveBetween(1, 10);
    }
}