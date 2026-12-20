using Microsoft.EntityFrameworkCore;

namespace Senswave.Automations.Infrastructure.Repositories;

internal static class AutomationLocks
{
    /// <summary>
    /// Locks the automation row until the transaction ends. Every write that touches an automation's
    /// triggers takes this lock first, so all of them lock rows in the same order and cannot deadlock.
    /// Returns false when the automation does not exist.
    /// </summary>
    public static async Task<bool> LockAutomation(
        this AutomationsContext context,
        Guid automationId,
        CancellationToken cancellationToken)
    {
        var rows = await context.Database
            .SqlQuery<int>($@"SELECT 1 AS ""Value"" FROM ""Automations"".""Automations"" WHERE ""Id"" = {automationId} FOR NO KEY UPDATE")
            .ToListAsync(cancellationToken);

        return rows.Count > 0;
    }
}
