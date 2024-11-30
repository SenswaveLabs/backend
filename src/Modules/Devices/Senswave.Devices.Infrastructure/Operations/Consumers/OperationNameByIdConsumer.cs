using MassTransit;
using Senswave.Devices.Domain.Operations.Repositories;
using Senswave.Integration.Devices.OperationNameById;

namespace Senswave.Devices.Infrastructure.Operations.Consumers;

public class OperationNameByIdConsumer(
    IOperationQueryRepository queryRepository) 
    : IConsumer<OperationNameByIdRequest>
{
    public async Task Consume(ConsumeContext<OperationNameByIdRequest> context)
    {
        var operations = await queryRepository.GetOperationsByIds(
            context.Message.OperationIds.ToHashSet(), context.CancellationToken);

        var guidToName = new Dictionary<Guid, string>();
        foreach (var operation in operations)
        {
            guidToName.Add(operation.Id, operation.Name);
        }

        await context.RespondAsync(new OperationNameByIdsResponse
        {
            IdToName = guidToName
        });
    }
}