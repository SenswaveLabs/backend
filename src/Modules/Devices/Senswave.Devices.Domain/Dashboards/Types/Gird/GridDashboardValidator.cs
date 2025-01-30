using FluentValidation;
using Senswave.Devices.Domain.Dashboards.Enums;

namespace Senswave.Devices.Domain.Dashboards.Types.Gird;

public sealed class GridDashboardValidator : AbstractValidator<GridDashboard>
{
    public GridDashboardValidator()
    {
        RuleFor(x => x.DeviceId)
            .NotEmpty();

        RuleFor(x => x.Icon)
            .Length(0, 128);

        RuleFor(x => x.Name)
            .Length(3, 64);

        RuleFor(x => x.Type)
            .NotEqual(DashboardType.Empty)
            .NotEqual(DashboardType.Invalid);

        RuleFor(x => x.Configuration.Rows)
            .InclusiveBetween(1, 10);

        RuleFor(x => x.Configuration.Columns)
            .InclusiveBetween(1, 5);

        RuleFor(x => x.Configuration.PositionedWidgets)
            .Must(x => x.Count <= 20);
    }
}
