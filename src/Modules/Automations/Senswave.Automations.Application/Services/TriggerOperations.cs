using Senswave.Automations.Domain.Entities;

namespace Senswave.Automations.Application.Services;

public static class TriggerOperations
{
    public static IEnumerable<Guid> Of(IEnumerable<AutomationTrigger> triggers) => triggers
        .Where(x => x.OperationId.HasValue)
        .Select(x => x.OperationId!.Value);

    public static bool AreUnique(IList<AutomationTrigger> triggers)
    {
        var operations = Of(triggers).ToList();
        return operations.Count == operations.Distinct().Count();
    }
}
