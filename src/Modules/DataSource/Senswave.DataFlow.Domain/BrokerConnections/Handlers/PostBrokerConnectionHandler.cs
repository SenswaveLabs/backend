using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using Senswave.Abstractions.Handlers;
using Senswave.Abstractions.Resulting;
using Senswave.DataSources.Domain.BrokerConnections.Commands;
using Senswave.DataSources.Domain.BrokerConnections.Entities;
using Senswave.DataSources.Domain.BrokerConnections.Errors;
using Senswave.DataSources.Domain.BrokerConnections.ValueObjects;
using Senswave.Shared.Resulting;

namespace Senswave.DataSources.Domain.BrokerConnections.Handlers;

public class PostBrokerConnectionHandler(DataSourceContext context, ILogger<PostBrokerConnectionHandler> logger) : ICommandHandler<CreateBrokerConnectionCommand, BrokerConnection>
{
    public async Task<IResult<BrokerConnection>> Handle(CreateBrokerConnectionCommand request, CancellationToken cancellationToken)
    {
        var nameExists = await context.BrokerConnections
            .AnyAsync(x => x.Name == request.Name, cancellationToken);

        if (nameExists)
            return Result<BrokerConnection>.Failure([PostBrokerConnectionErrors.NameAlreadyUsed]);
        
        var brokerExists = await context.BrokerConnections
            .AnyAsync(x => x.BrokerInfo.Url == request.Url && x.BrokerInfo.Port == request.Port, cancellationToken);

        if (brokerExists)
            return Result<BrokerConnection>.Failure([PostBrokerConnectionErrors.BrokerAlreadyUsed]);

        var brokerConnection = new BrokerConnection
        {

            OwnerId = request.UserId,
            Name = request.Name,
            Description = request.Description,
            BrokerCredentials = new BrokerCredentials
            {
                Username = request.Username,
                Password = request.Password,
            },
            BrokerInfo = new BrokerInfo
            {
                Url = request.Url,
                ClientName = request.ClientName,
                Port = request.Port,
                Protocol = request.Protocol
            },

            CreatedAtUtc = DateTime.UtcNow,
            UpdatedAtUtc = DateTime.UtcNow
        };

        await context.BrokerConnections.AddAsync(brokerConnection, cancellationToken);

        //TODO: Outbox

        await context.SaveChangesAsync(cancellationToken);

        logger.LogInformation("Broker sucessfully created: {BrokerConnectionId}", brokerConnection.Id);

        return Result<BrokerConnection>.Success(brokerConnection);
    }
}
