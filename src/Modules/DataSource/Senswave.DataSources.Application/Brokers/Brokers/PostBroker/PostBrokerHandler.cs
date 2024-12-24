using Microsoft.Extensions.Options;
using Senswave.DataSources.Domain.Brokers.Brokers.Entities;
using Senswave.DataSources.Domain.Brokers.Brokers.Options;
using Senswave.DataSources.Domain.Brokers.Brokers.Repositories;
using Senswave.DataSources.Domain.Brokers.Brokers.ValueObjects;

namespace Senswave.DataSources.Application.Brokers.Brokers.PostBroker;

public class PostBrokerConnectionHandler(
    IBrokerQueryRepository queryRepository,
    IBrokerCommandRepository commandRepository,
    IOptions<BrokerOptions> options,
    ILogger<PostBrokerConnectionHandler> logger) : ICommandHandler<PostBrokerCommand, Broker>
{
    public async Task<Result<Broker>> Handle(PostBrokerCommand request, CancellationToken cancellationToken)
    {
        var nameExists = await queryRepository.BrokerNameUsedByUser(request.Name, request.UserId, cancellationToken);

        if (nameExists)
            return Result<Broker>.Failure(PostBrokerErrors.NameAlreadyUsed);

        var brokerExists = await queryRepository.BrokerExistsForUser(request.UserId, request.Url, request.Port, cancellationToken);

        if (brokerExists)
            return Result<Broker>.Failure(PostBrokerErrors.BrokerAlreadyUsed);

        var clientNameIsUsed = await queryRepository.ClientNameIsUsedForBroker(request.ClientName, request.Url, request.Port, cancellationToken);

        if (clientNameIsUsed)
            return Result<Broker>.Failure(PostBrokerErrors.ClientNameUsed);

        //TODO: Redis Lock per User

        var currentBrokers = await queryRepository.CountBrokersForUser(request.UserId, cancellationToken);

        if (options.Value.Limits.Brokers <= currentBrokers)
            return Result<Broker>.Failure(PostBrokerErrors.MaximalNumberOfBrokers);

        var broker = new Broker
        {
            OwnerId = request.UserId,
            Name = request.Name,
            Description = request.Description,
            BrokerInfo = new BrokerInfo
            {
                Url = request.Url,
                ClientName = request.ClientName,
                Port = request.Port,
                ProtocolVersion = request.ProtocolVersion,
                UseTls = request.UseTls,
            },
        };

        var result = await commandRepository.CreateBroker(broker, cancellationToken);

        if (result.IsFailure)
            return Result<Broker>.Failure(PostBrokerErrors.CreationFailed, result.Errors);

        logger.LogInformation("[Broker: {brokerId}] Broker sucessfully created.", broker.Id);

        return Result<Broker>.Success(broker);
    }
}
