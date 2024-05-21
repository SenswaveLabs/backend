using Senswave.DataSources.Domain.Brokers.Entities;
using Senswave.DataSources.Domain.Brokers.Repositories;
using Senswave.DataSources.Domain.Brokers.Services;
using Senswave.DataSources.Domain.Brokers.ValueObjects;

namespace Senswave.DataSources.Application.Brokers.Features.PostBroker;

public class PostBrokerConnectionHandler(IBrokerRepository repository, IBrokerConnectionService brokerConnectionService, ILogger<PostBrokerConnectionHandler> logger) : ICommandHandler<PostBrokerCommand, Broker>
{
    public async Task<IResult<Broker>> Handle(PostBrokerCommand request, CancellationToken cancellationToken)
    {
        var nameExists = await repository.BrokerNameUsedByUser(request.Name, request.UserId, cancellationToken);

        if (nameExists)
            return Result<Broker>.Failure([PostBrokerErrors.NameAlreadyUsed]);

        var brokerExists = await repository.BrokerExistsForUser(request.UserId, request.Url, request.Port, cancellationToken);

        if (brokerExists)
            return Result<Broker>.Failure([PostBrokerErrors.BrokerAlreadyUsed]);

        var clientNameUsedForBroker = await repository.IsClientNameUsedForBroker(request.ClientName, request.Url, request.Port, cancellationToken);

        if (clientNameUsedForBroker)
            return Result<Broker>.Failure([PostBrokerErrors.ClientNameInUser]);

        var broker = new Broker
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
                ProtocolVersion = request.ProtocolVersion
            },

            CreatedAtUtc = DateTime.UtcNow,
            UpdatedAtUtc = DateTime.UtcNow
        };

        await repository.AddBrokerAndSave(broker, cancellationToken);

        logger.LogInformation("Broker sucessfully created: {BrokerConnectionId}", broker.Id);

        await brokerConnectionService.CreateConnection(broker);

        return Result<Broker>.Success(broker);
    }
}
