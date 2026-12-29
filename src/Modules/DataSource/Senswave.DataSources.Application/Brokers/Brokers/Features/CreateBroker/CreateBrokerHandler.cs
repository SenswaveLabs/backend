using Senswave.Abstractions.Messaging.Interfaces;
using Senswave.DataSources.Domain.Brokers.Brokers.Entities;
using Senswave.DataSources.Domain.Brokers.Brokers.Options;
using Senswave.DataSources.Domain.Brokers.Brokers.Repositories;
using Senswave.DataSources.Domain.Brokers.Brokers.Services;
using Senswave.DataSources.Domain.Brokers.Brokers.ValueObjects;
using Senswave.Integration.DataSource.Events;

namespace Senswave.DataSources.Application.Brokers.Brokers.Features.CreateBroker;

public class PostBrokerConnectionHandler(
    TimeProvider timeProvider,
    IBrokerService brokerService,
    IBrokerQueryRepository queryRepository,
    IBrokerCommandRepository commandRepository,
    IPublishMessageBus messageBus,
    IOptions<BrokerOptions> options,
    ILogger<PostBrokerConnectionHandler> logger) : ICommandHandler<CreateBrokerCommand, Broker>
{
    public async Task<Result<Broker>> Handle(CreateBrokerCommand request, CancellationToken cancellationToken)
    {
        var nameExists = await queryRepository.BrokerNameUsedByUser(request.Name, request.UserId, cancellationToken);

        if (nameExists)
        {
            logger.LogWarning("[BrokerName: {BrokerName}] Broker name is already used.", request.Name);
            return Result<Broker>.Failure(CreateBrokerErrors.NameAlreadyUsed);
        }

        var brokerExists = await queryRepository.BrokerExists(request.Url, request.Port, cancellationToken);

        if (brokerExists)
        {
            logger.LogWarning("[BrokerUrl: {BrokerUrl}] [Port: {Port}] Broker with this url and port is already used by someone.", request.Url, request.Port);
            return Result<Broker>.Failure(CreateBrokerErrors.BrokerAlreadyUsed);
        }

        var clientNameIsUsed = await queryRepository.ClientNameIsUsedForBroker(request.ClientName, request.Url, request.Port, cancellationToken);

        if (clientNameIsUsed)
        {
            logger.LogWarning("[ClientName: {ClientName}] [BrokerUrl: {BrokerUrl}] [Port: {Port}] Client name is already used for this broker url and port.", request.ClientName, request.Url, request.Port);
            return Result<Broker>.Failure(CreateBrokerErrors.ClientNameUsed);
        }

        //TODO: Redis Lock per User

        var currentBrokers = await queryRepository.CountBrokersForUser(request.UserId, cancellationToken);

        if (options.Value.Limits.Brokers <= currentBrokers)
        {
            logger.LogWarning("[MaxBrokers: {MaxBrokers}] Maximum number of brokers reached.", options.Value.Limits.Brokers);
            return Result<Broker>.Failure(CreateBrokerErrors.MaximalNumberOfBrokers);
        }

        var globalBrokersCount = await queryRepository.CountGlobalBrokers(cancellationToken);

        if (options.Value.Limits.InstanceMaxBrokerClients <= globalBrokersCount)
        {
            logger.LogWarning("[MaxGlobalBrokers: {MaxGlobalBrokers}] Maximum number of global brokers reached.", options.Value.Limits.InstanceMaxBrokerClients);
            return Result<Broker>.Failure(CreateBrokerErrors.MaximalNumberOfGlobalBrokers);
        }

        if (options.Value.TestConnectionOnChange)
        {
            var connectionTest = await brokerService.TestConnection(
                request.Url,
                request.Port,
                request.ClientName,
                request.UseTls,
                request.ProtocolVersion,
                request.Username,
                request.Password,
                cancellationToken);

            if (connectionTest.IsFailure)
            {
                logger.LogWarning("[BrokerUrl: {BrokerUrl}] [Port: {Port}] Broker connection test failed.", request.Url, request.Port);
                return Result<Broker>.Failure(connectionTest.Errors);
            }
        }

        var broker = new Broker
        {
            OwnerId = request.UserId,
            Name = request.Name,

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
        {
            logger.LogError("[BrokerId: {BrokerId}] Failed to create broker.", broker.Id);
            return Result<Broker>.Failure(CreateBrokerErrors.CreationFailed, result.Errors);
        }

        logger.LogInformation("[BrokerId: {BrokerId}] Broker successfully created.", broker.Id);

        await messageBus.Publish(new DataSourceChangedEvent
        {
            OccurredAtUtc = timeProvider.GetUtcNow().UtcDateTime,
            DataSourceId = broker.Id,
            OwnerId = broker.OwnerId,
            Resource = DataSourceChangeResource.Topology,
            Change = DataSourceChangeKind.Created,
        }, cancellationToken);

        return Result<Broker>.Success(broker);
    }
}
