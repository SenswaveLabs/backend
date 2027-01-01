using Senswave.Abstractions.Entities;
using Senswave.Automations.Domain.Extensions;
using Senswave.Automations.Domain.Enums;
using Senswave.Automations.Domain.Options;
using Senswave.Infrastructure.Validation;

namespace Senswave.Automations.Application.Features.CreateAutomation;

public class CreateAutomationValidator : AbstractValidator<CreateAutomationCommand>
{
    public CreateAutomationValidator(IOptions<AutomationOptions> options)
    {
        var limits = options.Value.Limits;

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
            .LessThanOrEqualTo(limits.TriggersPerAutomation);

        RuleFor(x => x.Triggers)
            .Must(triggers => triggers.HaveUniqueOperations())
            .WithErrorCode(CreateAutomationErrors.DuplicateTrigger.Code)
            .WithMessage(CreateAutomationErrors.DuplicateTrigger.Description);

        RuleFor(x => x.Conditions.Count)
            .LessThanOrEqualTo(limits.ConditionsPerAutomation);

        RuleFor(x => x.Results.Count)
            .GreaterThan(0)
            .LessThanOrEqualTo(limits.ResultsPerAutomation);

        RuleForEach(x => x.Triggers)
            .ChildRules(trigger =>
            {
                trigger.RuleFor(x => x.Type).NotEqual(TriggerType.Empty).NotEqual(TriggerType.Invalid);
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
