using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using Senswave.Abstractions.Handlers;
using Senswave.Abstractions.Messaging;
using Senswave.Abstractions.Resulting;
using Senswave.DataSources.Application.Brokers.Commands;
using Senswave.DataSources.Application.Brokers.Errors;
using Senswave.DataSources.Domain;
using Senswave.DataSources.Domain.Brokers.Entities;
using Senswave.DataSources.Domain.Brokers.ValueObjects;
using Senswave.Shared.Resulting;

namespace Senswave.DataSources.Application.Brokers.Handlers;

public class PostBrokerConnectionHandler(IMessageBus bus, DataSourceContext context, ILogger<PostBrokerConnectionHandler> logger) : ICommandHandler<CreateBrokerConnectionCommand, Domain.Brokers.Entities.Broker>
{
    public async Task<IResult<Broker>> Handle(CreateBrokerConnectionCommand request, CancellationToken cancellationToken)
    {
        var nameExists = await context.BrokerConnections
            .AnyAsync(x => x.Name == request.Name && x.OwnerId == request.UserId, cancellationToken);

        if (nameExists)
            return Result<Broker>.Failure([PostBrokerConnectionErrors.NameAlreadyUsed]);

        var brokerExists = await context.BrokerConnections
            .AnyAsync(x => x.BrokerInfo.Url == request.Url && x.BrokerInfo.Port == request.Port && x.OwnerId == request.UserId, cancellationToken);

        if (brokerExists)
            return Result<Broker>.Failure([PostBrokerConnectionErrors.BrokerAlreadyUsed]);

        var brokerConnection = new Broker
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

        logger.LogInformation("Broker sucessfully created: {BrokerConnectionId}", brokerConnection.Id);

        return Result<Broker>.Success(brokerConnection);
    }
}
