using MassTransit;
using Senswave.Devices.Domain.Operations.Repositories;
using Senswave.Devices.Domain.ShareDevices.Enums;
using Senswave.Devices.Domain.ShareDevices.Extensions;
using Senswave.Devices.Domain.ShareDevices.Repositories;
using Senswave.Integration.Devices.OperationAccess;
using Senswave.Integration.Shared;

namespace Senswave.Devices.Infrastructure.Operations.Consumers;

public class OperationAccessConsumer(
    IOperationQueryRepository queryRepository,
    IDeviceSharingCommandRepository sharingRepository)
    : IConsumer<OperationAccessRequest>
{

    public async Task Consume(ConsumeContext<OperationAccessRequest> context)
    {
        //TODO: Privileges service
        var ids = context.Message.OperationIds;

        var devices = await 
            queryRepository.GetOperationsDevices(ids, context.CancellationToken);

        var deviceSharing = context.Message.PrivilegeType.ToDeviceSharingType();

        if (deviceSharing == DeviceSharingType.Empty || deviceSharing == DeviceSharingType.Invalid)
        {
            await context.RespondAsync<OperationAccessResponse>(BaseInternalResponse.Failure());
            return;
        }
        
        var foreignDevicesId = new List<Guid>();
        foreach (var device in devices)
        {
            //TODO: CASE
            if (device.HomeOwnerId != context.Message.UserId)
                foreignDevicesId.Add(device.Id);
        }
        
        var hasGotPrivilege = await sharingRepository.CheckPrivilegeForFewDevices(
            foreignDevicesId,
            context.Message.UserId,
            deviceSharing);
        
        if (hasGotPrivilege)
            await context.RespondAsync<OperationAccessResponse>(BaseInternalResponse.Success());
        
        else
            await context.RespondAsync<OperationAccessResponse>(BaseInternalResponse.Failure());
    }
}