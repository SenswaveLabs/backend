using Microsoft.EntityFrameworkCore;
using Senswave.Abstractions.Handlers;
using Senswave.Abstractions.Resulting;
using Senswave.DataSources.Domain;
using Senswave.DataSources.Domain.Brokers.Services;
using Senswave.Shared.Resulting;

namespace Senswave.DataSources.Application.Brokers.Features.PatchBroker;

public class PatchBrokerHandler(IBrokerConnectionService brokerConnectionService, 
    DataSourceContext context) : ICommandHandler<PatchBrokerCommand>
{
    public async Task<IResult> Handle(PatchBrokerCommand request, CancellationToken cancellationToken)
    {
        var broker = await context.Brokers
            .FirstOrDefaultAsync(x => x.Id.ToString() == request.BrokerId && x.OwnerId == request.OwnerId, cancellationToken);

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

        await context.SaveChangesAsync(cancellationToken);

        if (serviceUpdateRequired)
        {
            await brokerConnectionService.UpdateConnection(broker);
        }

        return Result.Success();
    }
}
