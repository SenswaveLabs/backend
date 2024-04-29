using FluentValidation;

namespace Senswave.Devices.Application.Dashboards.Features.GetWidget;

public class GetWidgetValidator: AbstractValidator<GetWidgetQuery>
{
    public GetWidgetValidator()
    {
        RuleFor(x => x.WidgetId)
            .NotEmpty();

        RuleFor(x => x.UserId)
            .NotEmpty();
    }
    
}