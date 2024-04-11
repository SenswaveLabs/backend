using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using Senswave.Abstractions.Handlers;
using Senswave.Abstractions.Messaging;
using Senswave.Abstractions.Resulting;
using Senswave.Shared.Resulting;
using Senswave.DataSources.Domain;
using Senswave.DataSources.Application.Brokers.Errors;
using Senswave.DataSources.Application.Brokers.Commands;

namespace Senswave.DataSources.Application.Brokers.Handlers;

public class DeleteBrokerConnectionHandler(
    DataSourceContext context,
    IMessageBus bus,
    ILogger<DeleteBrokerConnectionHandler> logger)
    : ICommandHandler<DeleteBrokerCommand>
{

    public async Task<IResult> Handle(DeleteBrokerCommand request, CancellationToken cancellationToken)
    {
        var broker = await context.BrokerConnections
            .SingleOrDefaultAsync(x => x.Id == request.Id && x.OwnerId == request.UserId, cancellationToken);


        // Check if there is the BrokerConnection with provided id in the DB
        if (broker == null)
        {
            return Result.Failure([DeleteBrokerConnectionErrors.BrokerNotFound]);
        }

        context.BrokerConnections.Remove(broker);
        await context.SaveChangesAsync(cancellationToken);

        logger.LogInformation("BrokerConnection with id = {} has been deleted from database", request.Id);

        return Result.Success();
    }
}