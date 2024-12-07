using MassTransit;
using Senswave.Devices.Domain.ShareDevices.Repositories;
using Senswave.Integration.Devices.RemoveDeviceSharings;
using Senswave.Integration.Shared;

namespace Senswave.Devices.Infrastructure.ShareDevices.Consumers;

public class RemoveDeviceSharingConsumer(IDeviceSharingCommandRepository repository) : IConsumer<RemoveDeviceSharingsRequest>
{
    public async Task Consume(ConsumeContext<RemoveDeviceSharingsRequest> context)
    {
        var result = await repository.DeleteDevicesSharings(context.Message.UserId, context.Message.HomeReferenceId, context.CancellationToken);

        var response = BaseInternalResponse.Success();

        if (result.IsFailure)
            response = BaseInternalResponse.Failure();

        await context.RespondAsync<RemoveDeviceSharingsResponse>(response); 
    }
}
