using Senswave.Abstractions.Access;
using Senswave.Devices.Domain.Devices.Models;
using Senswave.Devices.Domain.Devices.Repositories;
using Senswave.Devices.Domain.Devices.Services;
using Senswave.Devices.Domain.Operations.Repositories;
using Senswave.Integration.Devices.ActionAccessToOperations;
using Senswave.Integration.Shared;

namespace Senswave.Devices.Infrastructure.Operations.Consumers;

public class ActionAccessToOperationsConsumer(
    IOperationQueryRepository queryRepository,
    IDeviceQueryRepository deviceRepository,
    IDeviceAccessService accessService,
    ILogger<ActionAccessToOperationsConsumer> logger) : IConsumer<ActionAccessToOperationsRequest>
{
    private static readonly Error OperationNotFound =
        Error.NotFound("OperationNotFound", "Operation not found.");

    private static readonly Error CannotAct =
        Error.Failure("CannotActOnOperation", "User cannot act on the device of the operation.");

    public async Task Consume(ConsumeContext<ActionAccessToOperationsRequest> context)
    {
        var access = await CheckAccess(context.Message, context.CancellationToken);

        await context.RespondAsync(access.IsSuccess
            ? new ActionAccessToOperationsResponse()
            : new ActionAccessToOperationsResponse
            {
                StatusCode = InternalRequestStatus.Failure,
                Error = access.Errors[0]
            });
    }

    private async Task<Result> CheckAccess(ActionAccessToOperationsRequest request, CancellationToken cancellationToken)
    {
        var areInHome = await queryRepository.AreOperationsInHome(request.HomeId, request.OperationIds, cancellationToken);

        if (!areInHome)
        {
            logger.LogWarning("[UserId: {UserId}] [HomeId: {HomeId}] [OperationIds: {OperationIds}] Some of the operations do not exist in the home.",
                request.UserId, request.HomeId, string.Join(", ", request.OperationIds));
            return Result.Failure(OperationNotFound);
        }

        var levels = await GetAccessLevels(request, cancellationToken);

        foreach (var (deviceId, level) in levels.Where(x => x.Value < AccessLevel.Act))
        {
            logger.LogWarning("[UserId: {UserId}] [DeviceId: {DeviceId}] [Access: {Access}] User cannot act on operations.",
                request.UserId, deviceId, level);
        }

        // An operation without any access wins, so the answer is the same as for a missing one.
        if (levels.Values.Contains(AccessLevel.None))
            return Result.Failure(OperationNotFound);

        return levels.Values.All(level => level >= AccessLevel.Act)
            ? Result.Success()
            : Result.Failure(CannotAct);
    }

    private async Task<IReadOnlyDictionary<Guid, AccessLevel>> GetAccessLevels(
        ActionAccessToOperationsRequest request,
        CancellationToken cancellationToken)
    {
        var devices = await deviceRepository.GetDeviceSummariesByOperations(request.OperationIds, cancellationToken);

        // All devices are in the home of the request, so one answer about the home is enough.
        var homeAccess = devices.TrueForAll(device => device.HomeOwnerId == request.UserId)
            ? AccessLevel.Owner
            : await accessService.GetHomeAccessLevel(request.UserId, request.HomeId, cancellationToken);

        return await accessService.GetAccessLevels(
            request.UserId,
            devices.Select(device => new DeviceAccessScope(device.Id, device.HomeOwnerId, homeAccess)).ToList(),
            cancellationToken);
    }
}
