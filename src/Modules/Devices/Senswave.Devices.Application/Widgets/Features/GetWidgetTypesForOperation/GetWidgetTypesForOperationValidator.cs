namespace Senswave.Devices.Application.Widgets.Features.GetWidgetTypesForOperation;

public class GetWidgetTypesForOperationValidator : AbstractValidator<GetWidgetTypesForOperationQuery>
{
    public GetWidgetTypesForOperationValidator()
    {
        RuleFor(x => x.UserId)
            .NotEmpty();

        RuleFor(x => x.OperationId)
            .NotEmpty();
    }
}
