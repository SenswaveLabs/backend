using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using Senswave.Abstractions.Resulting;
using Senswave.Devices.Domain.Devices.Entities;
using Senswave.Devices.Domain.Devices.Repositories;

namespace Senswave.Devices.Infrastructure.Devices.Repositories;

public class DevicesCommandRepository(
    DevicesContext context,
    ILogger<DevicesCommandRepository> logger) : IDeviceCommandRepository
{
    public async Task<Result> CreateDevice(Device device, CancellationToken cancellationToken)
    {
        var transaction = await context.Database.BeginTransactionAsync(cancellationToken);

        try
        {
            await context.Devices.AddAsync(device, cancellationToken);
            await context.SaveChangesAsync(cancellationToken);
            await transaction.CommitAsync(cancellationToken);
            return Result.Success();
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "Error while creating device.");
            await transaction.RollbackAsync(cancellationToken);
            return Result.Failure(Error.ServerError("TransactionFailed"));
        }
    }

    public async Task<Result> UpdateDevice(Device device, CancellationToken cancellationToken)
    {
        var transaction = await context.Database.BeginTransactionAsync(cancellationToken);

        try
        {
            context.Update(device);
            context.Update(device.Tile);
            await context.SaveChangesAsync(cancellationToken);
            await transaction.CommitAsync(cancellationToken);
            return Result.Success();
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "Error while updating device.");
            await transaction.RollbackAsync(cancellationToken);
            return Result.Failure(Error.ServerError("TransactionFailed"));
        }
    }

    public async Task<Result> DeleteDevice(Device device, CancellationToken cancellationToken)
    {
        var transaction = await context.Database.BeginTransactionAsync(cancellationToken);

        try
        {
            context.Devices.Remove(device);
            await context.SaveChangesAsync(cancellationToken);
            await transaction.CommitAsync(cancellationToken);
            return Result.Success();
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "Error while deleting device.");
            await transaction.RollbackAsync(cancellationToken);
            return Result.Failure(Error.ServerError("TransactionFailed"));

        }
    }

    public Task<Device?> GetDeviceWithTile(Guid deviceId, CancellationToken cancellationToken) => context.Devices
        .Include(x => x.Operations)
        .Include(x => x.Tile)
            .ThenInclude(x => x!.Operation)
        .FirstOrDefaultAsync(x => x.Id == deviceId, cancellationToken);

    public Task<Device?> GetDeviceForDeletion(Guid deviceId, CancellationToken cancellationToken) => context.Devices
        .Where(x => x.Id == deviceId)
        .Include(x => x.Operations)
        .Include(x => x.DataReferences)
        .Include(x => x.Dashboards)
        .Include(x => x.Tile)
            .ThenInclude(x => x!.Operation)
        .FirstOrDefaultAsync(cancellationToken);
}