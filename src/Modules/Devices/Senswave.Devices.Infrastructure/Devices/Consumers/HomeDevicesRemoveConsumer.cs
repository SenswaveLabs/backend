using Microsoft.EntityFrameworkCore;
using Senswave.Devices.Domain.Devices.Models;
using Senswave.Devices.Domain.Devices.Repositories;
using Senswave.Devices.Domain.Services;
using Senswave.Integration.Devices.Remove;
using Senswave.Integration.Shared;

namespace Senswave.Devices.Infrastructure.Devices.Consumers;

/// <summary>
/// Deletes every device of a home with all its dependents before the home itself is deleted.
/// Each device is deleted in its own transaction, so a retry deletes only the devices that are left.
/// </summary>
internal sealed class HomeDevicesRemoveConsumer(
    DevicesContext devicesContext,
    IDeviceCommandRepository commandRepository,
    IDeleteEventsPublisher eventsPublisher,
    ILogger<HomeDevicesRemoveConsumer> logger) : IConsumer<HomeDevicesRemoveRequest>
{
    public async Task Consume(ConsumeContext<HomeDevicesRemoveRequest> context)
    {
        var homeId = context.Message.HomeId;
        List<DeletedDeviceModel> deleted = [];
        var allDeleted = await DeleteDevices(homeId, deleted, context.CancellationToken);

        // Devices deleted before a failure are gone too, so other modules must still hear about them.
        await eventsPublisher.HomeDevicesDeleted(homeId, deleted, context.CancellationToken);

        if (!allDeleted)
        {
            logger.LogError("[Home: {homeId}] Failed to delete all devices of the home. Deleted {count} before the failure.",
                homeId,
                deleted.Count);

            await context.RespondAsync(new HomeDevicesRemoveResponse
            {
                StatusCode = InternalRequestStatus.Failure,
                Error = Error.ServerError("HomeDevicesRemoveFailed", "Failed to delete devices of the home. Please try again.")
            });
            return;
        }

        logger.LogInformation("[Home: {homeId}] Deleted {count} devices of the home.", homeId, deleted.Count);
        await context.RespondAsync(new HomeDevicesRemoveResponse());
    }

    private async Task<bool> DeleteDevices(Guid homeId, List<DeletedDeviceModel> deleted, CancellationToken cancellationToken)
    {
        try
        {
            var deviceIds = await devicesContext.Devices
                .Where(x => x.HomeReference.HomeId == homeId)
                .Select(x => x.Id)
                .ToListAsync(cancellationToken);

            foreach (var deviceId in deviceIds)
            {
                var result = await commandRepository.DeleteDeviceWithDependents(deviceId, cancellationToken);

                // Deleted at the same time by someone else; nothing is left to do for it.
                if (result.IsFailure && result.Errors.All(error => error.Type == ErrorType.NotFound))
                    continue;

                if (result.IsFailure)
                    return false;

                deleted.Add(result.Data);
            }

            await devicesContext.HomeReferences
                .Where(x => x.HomeId == homeId)
                .ExecuteDeleteAsync(cancellationToken);

            return true;
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "[Home: {homeId}] Error while deleting devices of the home.", homeId);
            return false;
        }
    }
}
