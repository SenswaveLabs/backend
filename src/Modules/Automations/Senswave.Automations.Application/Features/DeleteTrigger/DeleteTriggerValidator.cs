namespace Senswave.Automations.Application.Features.DeleteTrigger;

public class DeleteTriggerValidator : AbstractValidator<DeleteTriggerCommand>
{
    public DeleteTriggerValidator()
    {
        RuleFor(x => x.TriggerId)
            .NotEmpty();
        RuleFor(x => x.UserId)
            .NotEmpty();
    }
}
