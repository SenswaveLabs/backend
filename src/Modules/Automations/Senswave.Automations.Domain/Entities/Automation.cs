using Senswave.Automations.Domain.Reviews;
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

    public AutomationReview Review { get; set; } = AutomationReview.None;

    public AutomationRunState RunState { get; set; } = AutomationRunState.None;

    public IList<AutomationCondition> Conditions { get; set; } = [];

    public IList<AutomationTrigger> Triggers { get; set; } = [];

    public IList<AutomationResult> Results { get; set; } = [];

    public Result<OperationTrigger> GetTrigger(Guid operationId, TriggerFactory triggerFactory)
    {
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

    public Result SetEnabled(bool isEnabled)
    {
        if (isEnabled && (Triggers.Count == 0 || Results.Count == 0))
            return Result.Failure(AutomationRunErrors.Incomplete);

        IsEnabled = isEnabled;

        if (isEnabled)
            Review = AutomationReview.None;

        return Result.Success();
    }

    public bool RemoveOperations(IReadOnlyDictionary<Guid, string> deletedOperations)
    {
        var used = new HashSet<Guid>();

        for (var index = Triggers.Count - 1; index >= 0; index--)
        {
            if (Triggers[index].OperationId is { } operationId && deletedOperations.ContainsKey(operationId))
            {
                used.Add(operationId);
                Triggers.RemoveAt(index);
            }
        }

        for (var index = Conditions.Count - 1; index >= 0; index--)
        {
            if (deletedOperations.ContainsKey(Conditions[index].OperationId))
            {
                used.Add(Conditions[index].OperationId);
                Conditions.RemoveAt(index);
            }
        }

        for (var index = Results.Count - 1; index >= 0; index--)
        {
            if (Results[index].OperationId is { } operationId && deletedOperations.ContainsKey(operationId))
            {
                used.Add(operationId);
                Results.RemoveAt(index);
            }
        }

        if (used.Count == 0)
            return false;

        var names = new List<string>();

        foreach (var operationId in used)
            names.Add(deletedOperations[operationId]);

        IsEnabled = false;
        Review = Review.AddDeletedOperations(names);
        return true;
    }
}
