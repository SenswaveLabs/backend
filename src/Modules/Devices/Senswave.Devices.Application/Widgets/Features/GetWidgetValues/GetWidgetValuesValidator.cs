namespace Senswave.Devices.Application.Widgets.Features.GetWidgetValues;

public class GetWidgetValuesValidator : AbstractValidator<GetWidgetValuesQuery>
{
    public GetWidgetValuesValidator()
    {
        RuleFor(x => x.UserId)
            .NotEmpty();

        RuleFor(x => x.WidgetId)
            .NotEmpty();

        RuleFor(x => x.Page)
            .InclusiveBetween(1, 1_000_000);

        RuleFor(x => x.PageSize)
            .InclusiveBetween(1, 1000);
    }
}
