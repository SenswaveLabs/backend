using Senswave.Automations.Domain.Entities;

namespace Senswave.Automations.Domain.Extensions;

public static class AutomationTriggerExtensions
{
    public static IEnumerable<Guid> OperationIds(this IEnumerable<AutomationTrigger> triggers) => triggers
        .Where(x => x.OperationId.HasValue)
        .Select(x => x.OperationId!.Value);

    public static bool HaveUniqueOperations(this IList<AutomationTrigger> triggers)
    {
        var operations = triggers.OperationIds().ToList();
        return operations.Count == operations.Distinct().Count();
    }
}
