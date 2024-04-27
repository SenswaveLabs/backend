using Senswave.DataSources.Domain.Brokers.Repositories;
using Senswave.DataSources.Domain.Brokers.Services;

namespace Senswave.DataSources.Application.Brokers.Features.PatchBroker;

public class PatchBrokerHandler(IBrokerConnectionService brokerConnectionService, 
    IBrokerRepository repository) : ICommandHandler<PatchBrokerCommand>
{
    public async Task<IResult> Handle(PatchBrokerCommand request, CancellationToken cancellationToken)
    {
        var broker = await repository.GetBroker(request.BrokerId, request.UserId, cancellationToken);

        if (broker == null)
            return Result.Failure([PatchBrokerErrors.NotFound]);
        

        bool serviceUpdateRequired = false;

        if (!string.IsNullOrEmpty(request.Name))

        if (!string.IsNullOrEmpty(request.Description))
            broker.Description = request.Description;

        if (!string.IsNullOrEmpty(request.Url))
        {
            serviceUpdateRequired = true;
            broker.BrokerInfo.Url = request.Url;
        }

        if (!string.IsNullOrEmpty(request.ClientName))
        {
            serviceUpdateRequired = true;
            broker.BrokerInfo.ClientName = request.ClientName;
        }

        if (!string.IsNullOrEmpty(request.Protocol))
        {
            serviceUpdateRequired = true;
            broker.BrokerInfo.Protocol = request.Protocol;
        }

        if (request.Port > 0)
        {
            serviceUpdateRequired = true;
            broker.BrokerInfo.Port = request.Port;
        }

        broker.UpdatedAtUtc = DateTime.UtcNow;

        await repository.UpdateBrokerAndSave(broker, cancellationToken);

        if (serviceUpdateRequired)
        {
            await brokerConnectionService.UpdateConnection(broker);
        }

        return Result.Success();
    }
}
