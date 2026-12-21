using Senswave.Automations.Domain.Runs;
using Senswave.Automations.Domain.Triggers;
using Senswave.Automations.Domain.Triggers.Types.Operation;

namespace Senswave.Automations.Domain.Entities;

public class Automation : AuditableEntity
{
    public Guid HomeReferenceId { get; set; } = Guid.Empty;
    public HomeReference HomesReference { get; set; } = new();

    [Required]
    [MinLength(AllowedLengths.Names.MinLength)]
    [MaxLength(AllowedLengths.Names.MaxLength)]
    public string Name { get; set; } = string.Empty;

    [MaxLength(AllowedLengths.Icons.MaxLength)]
    public string Icon { get; set; } = string.Empty;

    public bool IsEnabled { get; set; } = true;

    public AutomationRunState RunState { get; set; } = AutomationRunState.None;

    public IList<AutomationCondition> Conditions { get; set; } = [];

    public IList<AutomationTrigger> Triggers { get; set; } = [];

    public IList<AutomationResult> Results { get; set; } = [];

    public Result<OperationTrigger> GetTriggerToFire(Guid operationId, TriggerFactory triggerFactory)
    {
        if (!IsEnabled)
            return Result<OperationTrigger>.Failure(AutomationRunErrors.Disabled);

        // A loop, not a lambda: a lambda that uses operationId makes the compiler add a hidden class
        // to this namespace, and the architecture tests require every class here to be an entity.
        foreach (var entity in Triggers)
        {
            if (entity.OperationId != operationId)
                continue;

            var created = triggerFactory.Create(entity);

            return created.IsSuccess && created.Data is OperationTrigger trigger
                ? Result<OperationTrigger>.Success(trigger)
                : Result<OperationTrigger>.Failure(AutomationRunErrors.InvalidTrigger);
        }

        return Result<OperationTrigger>.Failure(AutomationRunErrors.NoTrigger);
    }
}
