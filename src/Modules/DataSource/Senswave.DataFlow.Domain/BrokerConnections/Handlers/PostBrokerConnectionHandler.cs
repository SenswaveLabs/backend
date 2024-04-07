using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using Senswave.Abstractions.Handlers;
using Senswave.Abstractions.Messaging;
using Senswave.Abstractions.Resulting;
using Senswave.DataSources.Domain.BrokerConnections.Commands;
using Senswave.DataSources.Domain.BrokerConnections.Entities;
using Senswave.DataSources.Domain.BrokerConnections.Errors;
using Senswave.DataSources.Domain.BrokerConnections.ValueObjects;
using Senswave.DataSources.Shared.Events;
using Senswave.Shared.Resulting;

namespace Senswave.DataSources.Domain.BrokerConnections.Handlers;

public class PostBrokerConnectionHandler(IMessageBus bus, DataSourceContext context, ILogger<PostBrokerConnectionHandler> logger) : ICommandHandler<CreateBrokerConnectionCommand, BrokerConnection>
{
    public async Task<IResult<BrokerConnection>> Handle(CreateBrokerConnectionCommand request, CancellationToken cancellationToken)
    {
        var nameExists = await context.BrokerConnections
            .AnyAsync(x => x.Name == request.Name && x.OwnerId == request.UserId, cancellationToken);

        if (nameExists)
            return Result<BrokerConnection>.Failure([PostBrokerConnectionErrors.NameAlreadyUsed]);
        
        var brokerExists = await context.BrokerConnections
            .AnyAsync(x => x.BrokerInfo.Url == request.Url && x.BrokerInfo.Port == request.Port && x.OwnerId == request.UserId, cancellationToken);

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

        await context.SaveChangesAsync(cancellationToken);

        await bus.Publish(new BrokerCreatedEvent
        {
            Id = brokerConnection.Id,
            Username = brokerConnection.BrokerCredentials.Username,
            Password = brokerConnection.BrokerCredentials.Password,
            Url = brokerConnection.BrokerInfo.Url,
            ClientName = brokerConnection.BrokerInfo.ClientName,
            Port = brokerConnection.BrokerInfo.Port,
            Protocol = brokerConnection.BrokerInfo.Protocol,
            CreatedAtUtc = brokerConnection.CreatedAtUtc
        }, cancellationToken);

        logger.LogInformation("Broker sucessfully created: {BrokerConnectionId}", brokerConnection.Id);

        return Result<BrokerConnection>.Success(brokerConnection);
    }
}
