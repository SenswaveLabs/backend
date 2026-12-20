using Senswave.Abstractions.Entities;
using Senswave.Automations.Application.Services;
using Senswave.Automations.Domain.Enums;
using Senswave.Infrastructure.Validation;

namespace Senswave.Automations.Application.Features.CreateAutomation;

public class CreateAutomationValidator : AbstractValidator<CreateAutomationCommand>
{
    public CreateAutomationValidator()
    {
        RuleFor(x => x.UserId)
            .NotEmpty();

        RuleFor(x => x.Name)
            .StandardCharacterSetWithSpace()
            .MinimumLength(AllowedLengths.Names.MinLength)
            .MaximumLength(AllowedLengths.Names.MaxLength);

        RuleFor(x => x.Icon)
            .StandardCharacterSet()
            .MaximumLength(AllowedLengths.Icons.MaxLength);

        RuleFor(x => x.HomeId)
            .NotEmpty();

        RuleFor(x => x.Triggers.Count)
            .GreaterThan(0)
            .LessThanOrEqualTo(7);

        RuleFor(x => x.Triggers)
            .Must(TriggerOperations.AreUnique)
            .WithErrorCode(CreateAutomationErrors.DuplicateTrigger.Code)
            .WithMessage(CreateAutomationErrors.DuplicateTrigger.Description);

        // No conditions means the automation runs every time a trigger fires.
        RuleFor(x => x.Conditions.Count)
            .LessThanOrEqualTo(7);

        RuleFor(x => x.Results.Count)
            .GreaterThan(0)
            .LessThanOrEqualTo(7);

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
