using Senswave.Automations.Domain.Entities;

namespace Senswave.Automations.Application.Services;

public static class TriggerOperations
{
    /// <summary>The operations that the triggers listen to.</summary>
    public static IEnumerable<Guid> Of(IEnumerable<AutomationTrigger> triggers) => triggers
        .Where(x => x.OperationId.HasValue)
        .Select(x => x.OperationId!.Value);

    /// <summary>True when no two triggers listen to the same operation.</summary>
    public static bool AreUnique(IList<AutomationTrigger> triggers)
    {
        var operations = Of(triggers).ToList();
        return operations.Count == operations.Distinct().Count();
    }
}
