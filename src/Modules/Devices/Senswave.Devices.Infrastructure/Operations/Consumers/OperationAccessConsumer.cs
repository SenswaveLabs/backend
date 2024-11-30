using MassTransit;
using Senswave.Devices.Domain.Devices.Entities;
using Senswave.Devices.Domain.Devices.Repositories;
using Senswave.Devices.Domain.Operations.Repositories;
using Senswave.Devices.Domain.ShareDevices.Entites;
using Senswave.Devices.Domain.ShareDevices.Repositories;
using Senswave.Integration.Devices.OperationPrivilege;
using Senswave.Integration.Shared;

namespace Senswave.Devices.Infrastructure.Operations.Consumers;

public class OperationAccessConsumer(
    IOperationQueryRepository queryRepository,
    IDeviceSharingRepository sharingRepository)
    : IConsumer<OperationAccessRequest>
{

    public async Task Consume(ConsumeContext<OperationAccessRequest> context)
    {
        var ids = context.Message.OperationIds.ToHashSet();

        var devices = await 
            queryRepository.GetOperationsDevices(ids, context.CancellationToken);

        var deviceSharing = ToDeviceSharingType(context.Message.PrivilegeType);
        if (deviceSharing is null)
        {
            await context.RespondAsync<OperationAccessResponse>(Fail());
            return;
        }
        
        // Filter only devices that are not the property of requesting User
        var foreignDevicesId = new List<Guid>();
        foreach (var device in devices)
        {
            if (device.OwnerId != context.Message.UserId)
                foreignDevicesId.Add(device.Id);
        }
        
        var hasGotPrivilege = await sharingRepository.CheckPrivilegeForFewDevices(
            foreignDevicesId,
            context.Message.UserId,
            deviceSharing.Value);
        
        if (hasGotPrivilege)
            await context.RespondAsync<OperationAccessResponse>(Success());
        
        else
            await context.RespondAsync<OperationAccessResponse>(Fail());
    }


    private OperationAccessResponse Fail() => new OperationAccessResponse
    {
        StatusCode = InternalRequestStatus.Failure
    };
    
    private OperationAccessResponse Success() => new OperationAccessResponse
    {
        StatusCode = InternalRequestStatus.Success
    };
    
    private DeviceSharingType? ToDeviceSharingType(string deviceSharing)
        => deviceSharing switch
        {
            "Get" => DeviceSharingType.Get,
            "Invoke" => DeviceSharingType.Invoke,
            "Manage" => DeviceSharingType.Manage,
            _ => null
        };

}