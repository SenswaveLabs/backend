using FluentValidation;

namespace Senswave.Devices.Application.Widgets.Features.DisplayWidgets;

public class DisplayWidgetsValidator : AbstractValidator<DisplayWidgetsQuery>
{
    public DisplayWidgetsValidator()
    {
        RuleFor(x => x.DashboardId)
            .NotEmpty();

        RuleFor(x => x.UserId)
            .NotEmpty();
    }
}
