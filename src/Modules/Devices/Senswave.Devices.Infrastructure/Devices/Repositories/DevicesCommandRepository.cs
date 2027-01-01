using Microsoft.EntityFrameworkCore;
using Senswave.Devices.Domain.Devices.Entities;
using Senswave.Devices.Domain.Devices.Repositories;

namespace Senswave.Devices.Infrastructure.Devices.Repositories;

public class DevicesCommandRepository(
    DevicesContext context,
    ILogger<DevicesCommandRepository> logger) : IDeviceCommandRepository
{
    public async Task<Result> CreateDevice(Guid homeId, Guid homeOwnerId, Device device, CancellationToken cancellationToken)
    {
        var transaction = await context.Database.BeginTransactionAsync(cancellationToken);

        try
        {

            var homeReference = await context.HomeReferences
                .Where(x => x.HomeId == homeId)
                .Where(x => x.OwnerId == homeOwnerId)
                .FirstOrDefaultAsync(cancellationToken);

            if (homeReference is not null)
            {
                device.HomeReferenceId = homeReference.Id;
                device.HomeReference = homeReference;
            }
            else
            {
                var homeRefEntity = new HomeReference()
                {
                    HomeId = homeId,
                    OwnerId = homeOwnerId
                };

                await context.HomeReferences.AddAsync(homeRefEntity, cancellationToken);

                device.HomeReferenceId = homeRefEntity.Id;
                device.HomeReference = homeRefEntity;
            }


            await context.Devices.AddAsync(device, cancellationToken);
            await context.SaveChangesAsync(cancellationToken);
            await transaction.CommitAsync(cancellationToken);
            return Result.Success();
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "[DeviceId: {DeviceId}] Error while creating device.", device.Id);
            await transaction.RollbackAsync(cancellationToken);
            return Result.Failure(Error.ServerError("TransactionFailed", "Unexpected error occurred. Please try again."));
        }
    }

    public async Task<Result> UpdateDevice(Device device, CancellationToken cancellationToken)
    {
        var transaction = await context.Database.BeginTransactionAsync(cancellationToken);

        try
        {
            context.Update(device);
            context.Update(device.Tile);
            context.Update(device.Presence);
            await context.SaveChangesAsync(cancellationToken);
            await transaction.CommitAsync(cancellationToken);
            return Result.Success();
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "[DeviceId: {DeviceId}] Error while updating device.", device.Id);
            await transaction.RollbackAsync(cancellationToken);
            return Result.Failure(Error.ServerError("TransactionFailed", "Unexpected error occurred. Please try again."));
        }
    }

    public async Task<Result> DeleteDevice(Guid deviceId, CancellationToken cancellationToken)
    {
        try
        {
            // The foreign keys in the database delete everything that the device owns.
            await context.Devices
                .Where(x => x.Id == deviceId)
                .ExecuteDeleteAsync(cancellationToken);

            return Result.Success();
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "[DeviceId: {DeviceId}] Error while deleting device.", deviceId);
            return Result.Failure(Error.ServerError("TransactionFailed", "Unexpected error occurred. Please try again."));
        }
    }

    public async Task<Result> DeleteHomeReferences(Guid homeId, CancellationToken cancellationToken)
    {
        try
        {
            // The foreign keys in the database delete the devices that are left in the home.
            await context.HomeReferences
                .Where(x => x.HomeId == homeId)
                .ExecuteDeleteAsync(cancellationToken);

            return Result.Success();
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "[HomeId: {HomeId}] Failed to delete home references.", homeId);
            return Result.Failure(Error.ServerError("TransactionFailed", "Unexpected error occurred. Please try again."));
        }
    }

    public Task<Device?> GetDeviceWithTile(Guid deviceId, CancellationToken cancellationToken) => context.Devices
        .Include(x => x.Operations)
        .Include(x => x.HomeReference)
        .Include(x => x.Tile)
            .ThenInclude(x => x!.SwitchOperation)
        .Include(x => x.Tile)
            .ThenInclude(x => x.DisplayableOperation)
        .Include(x => x.Presence)
            .ThenInclude(x => x!.Operation)
        .FirstOrDefaultAsync(x => x.Id == deviceId, cancellationToken);

    public Task<Device?> GetDeviceForDeletion(Guid deviceId, CancellationToken cancellationToken) => context.Devices
        .AsNoTracking()
        .Where(x => x.Id == deviceId)
        .Include(x => x.HomeReference)
        .Include(x => x.Operations)
        .FirstOrDefaultAsync(cancellationToken);
}
