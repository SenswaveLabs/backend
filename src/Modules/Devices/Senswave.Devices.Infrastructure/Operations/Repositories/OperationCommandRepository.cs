using Microsoft.EntityFrameworkCore;
using Senswave.Devices.Domain.Operations.Entities;
using Senswave.Devices.Domain.Operations.Repositories;
using Senswave.Devices.Domain.Operations.ValueObjects;

namespace Senswave.Devices.Infrastructure.Operations.Repositories;

internal class OperationCommandRepository(DevicesContext context) : IOperationCommandRepository
{
    public Task CreateAndSaveOperation(Operation operation, CancellationToken cancellationToken)
    {
        context.Operations.Add(operation);
        return context.SaveChangesAsync(cancellationToken);
    }

    public Task UpdateAndSaveOperation(Operation operation, CancellationToken cancellationToken)
    {
        context.Attach(operation);
        context.Entry(operation).State = EntityState.Modified;
        return context.SaveChangesAsync(cancellationToken);
    }

    public Task UpdateAndSaveOperation(Operation operation, OperationValue operationValue, CancellationToken cancellationToken)
    {
        context.Attach(operation);
        operation.OperationValues.Add(operationValue);
        context.Operations.Update(operation);
        return context.SaveChangesAsync(cancellationToken);
    }

    public Task RemoveOperation(Operation operation, CancellationToken cancellationToken)
    {
        context.Operations.Remove(operation);
        return context.SaveChangesAsync(cancellationToken);
    }
}