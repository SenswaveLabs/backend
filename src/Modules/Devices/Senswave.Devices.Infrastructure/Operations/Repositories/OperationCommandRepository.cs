using Microsoft.EntityFrameworkCore;
using Senswave.Devices.Domain.Operations.Entities;
using Senswave.Devices.Domain.Operations.Repositories;

namespace Senswave.Devices.Infrastructure.Operations.Repositories;

internal class OperationCommandRepository(DevicesContext context): IOperationCommandRepository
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

    public Task RemoveOperation(Operation operation, CancellationToken cancellationToken)
    {
        context.Operations.Remove(operation);
        return context.SaveChangesAsync(cancellationToken);
    }
}