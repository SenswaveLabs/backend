namespace Senswave.Devices.Application.Widgets.Features.DeleteWidgetV2;

public class DeleteWidgetV2Validator : AbstractValidator<DeleteWidgetV2Command>
{
    public DeleteWidgetV2Validator()
    {
        RuleFor(x => x.UserId)
            .NotEmpty();
        RuleFor(x => x.WidgetId)
            .NotEmpty();
    }
}
