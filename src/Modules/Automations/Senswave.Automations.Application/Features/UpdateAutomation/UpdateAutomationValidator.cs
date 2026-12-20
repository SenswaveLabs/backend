using Senswave.Abstractions.Entities;
using Senswave.Automations.Application.Services;
using Senswave.Automations.Domain.Enums;

namespace Senswave.Automations.Application.Features.UpdateAutomation;

public class UpdateAutomationValidator : AbstractValidator<UpdateAutomationCommand>
{
    public UpdateAutomationValidator()
    {
        RuleFor(x => x.AutomationId)
            .NotEmpty();

        RuleFor(x => x.UserId)
            .NotEmpty();

        RuleFor(x => x.Name)
            .Empty()
            .When(x => string.IsNullOrWhiteSpace(x.Name))
            .Length(AllowedLengths.Names.MinLength, AllowedLengths.Names.MaxLength)
            .When(x => !string.IsNullOrWhiteSpace(x.Name));

        RuleFor(x => x.Icon)
            .MaximumLength(AllowedLengths.Icons.MaxLength);

        RuleFor(x => x.Triggers.Count)
            .LessThanOrEqualTo(7);

        RuleFor(x => x.Triggers)
            .Must(TriggerOperations.AreUnique)
            .WithErrorCode(UpdateAutomationErrors.DuplicateTrigger.Code)
            .WithMessage(UpdateAutomationErrors.DuplicateTrigger.Description);

        RuleForEach(x => x.Triggers)
            .ChildRules(trigger =>
            {
                trigger.RuleFor(x => x.Type).NotEqual(TriggerType.Empty).NotEqual(TriggerType.Invalid);
                // An operation trigger without an operation is a bad request, not a missing operation.
                // NotEmpty would accept Guid.Empty here, because the default of Guid? is null.
                trigger.RuleFor(x => x.OperationId).NotNull().NotEqual(Guid.Empty).When(x => x.Type == TriggerType.Operation);
                trigger.RuleFor(x => x.Configuration).NotNull();
            });

        RuleForEach(x => x.Conditions)
            .ChildRules(condition =>
            {
                condition.RuleFor(x => x.OperationId).NotEmpty();
                condition.RuleFor(x => x.Type).NotEqual(ConditionType.Empty).NotEqual(ConditionType.Invalid);
                condition.RuleFor(x => x.Configuration).NotNull();
            });

        RuleForEach(x => x.Results)
            .ChildRules(result =>
            {
                result.RuleFor(x => x.Type).NotEqual(ResultType.Empty).NotEqual(ResultType.Invalid);
                result.RuleFor(x => x.Configuration).NotNull();
            });
    }
}
