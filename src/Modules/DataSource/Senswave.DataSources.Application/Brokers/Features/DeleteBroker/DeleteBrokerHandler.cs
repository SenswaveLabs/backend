using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using Senswave.Abstractions.Handlers;
using Senswave.Abstractions.Resulting;
using Senswave.Shared.Resulting;
using Senswave.DataSources.Domain;
using Senswave.DataSources.Domain.Brokers.Services;

namespace Senswave.DataSources.Application.Brokers.Features.DeleteBroker;

public class DeleteBrokerConnectionHandler(
    DataSourceContext context,
    IBrokerConnectionService brokerConnectionService,
    ILogger<DeleteBrokerConnectionHandler> logger)
    : ICommandHandler<DeleteBrokerCommand>
{

    public async Task<IResult> Handle(DeleteBrokerCommand request, CancellationToken cancellationToken)
    {
        var broker = await context.Brokers
            .SingleOrDefaultAsync(x => x.Id == request.Id && x.OwnerId == request.UserId, cancellationToken);

        if (broker == null)
            return Result.Failure([DeleteBrokerConnectionErrors.BrokerNotFound]);

        context.Brokers.Remove(broker);
        await context.SaveChangesAsync(cancellationToken);

        await brokerConnectionService.RemoveConnection(broker.Id);

        logger.LogInformation("BrokerConnection with id = {} has been removed.", request.Id);

        return Result.Success();
    }
}