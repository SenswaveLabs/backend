using Microsoft.EntityFrameworkCore;
using Senswave.Devices.Domain.Operations.Entities;

namespace Senswave.Devices.Infrastructure.Operations.Extensions;

internal static class OperationValueQueryExtensions
{
    // Compares ids, because for a plain "first value of each operation" EF writes ROW_NUMBER(), which
    // reads the history of every operation in the table.
    public static IQueryable<OperationValue> SelectLastValues(this IQueryable<Operation> operations) => operations
        .SelectMany(operation => operation.Values.Where(value => value.Id == operation.Values
            .OrderByDescending(last => last.ProcessedAtUtc)
            .ThenByDescending(last => last.Id)
            .Select(last => last.Id)
            .First()))
        .AsNoTracking();

    public static void AssignLoadedValues(this IEnumerable<Operation> operations, List<OperationValue> values)
    {
        foreach (var operation in operations)
            operation.Values = values.Where(value => value.OperationId == operation.Id).ToList();
    }
}
