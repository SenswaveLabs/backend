using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using Senswave.Abstractions.Handlers;
using Senswave.Abstractions.Messaging;
using Senswave.Abstractions.Resulting;
using Senswave.DataSources.Domain.BrokerConnections.Commands;
using Senswave.DataSources.Domain.BrokerConnections.Errors;
using Senswave.DataSources.Shared.Events;
using Senswave.Shared.Resulting;

namespace Senswave.DataSources.Domain.BrokerConnections.Handlers;

public class DeleteBrokerConnectionHandler(
    DataSourceContext context,
    IMessageBus bus,
    ILogger<DeleteBrokerConnectionHandler> logger)
    : ICommandHandler<DeleteBrokerConnectionCommand>                            
{
    
    public async Task<IResult> Handle(DeleteBrokerConnectionCommand request, CancellationToken cancellationToken)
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
        
        
        // Send information about deleting broker
        await bus.Publish(new BrokerConnectionDeletedEvent { Id = request.Id }, cancellationToken);
        
        
        logger.LogInformation("BrokerConnection with id = {} has been deleted from database", request.Id);

        return Result.Success();
    }
}