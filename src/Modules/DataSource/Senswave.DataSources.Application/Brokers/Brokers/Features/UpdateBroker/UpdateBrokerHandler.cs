using Senswave.Abstractions.Messaging.Interfaces;
using Senswave.DataSources.Domain.Brokers.Brokers.Entities;
using Senswave.DataSources.Domain.Brokers.Brokers.Enums;
using Senswave.DataSources.Domain.Brokers.Brokers.Options;
using Senswave.DataSources.Domain.Brokers.Brokers.Repositories;
using Senswave.DataSources.Domain.Brokers.Brokers.Services;
using Senswave.DataSources.Domain.Brokers.Clients.Proxy;
using Senswave.Integration.DataSource.Events;

namespace Senswave.DataSources.Application.Brokers.Brokers.Features.UpdateBroker;

public class UpdateBrokerHandler(
    TimeProvider timeProvider,
    IBrokerService brokerService,
    IClientProxy clienProxy,
    IBrokerQueryRepository queryRepository,
    IBrokerCommandRepository commandRepository,
    IPublishMessageBus messageBus,
    IOptions<BrokerOptions> options,
    ILogger<UpdateBrokerHandler> logger) : ICommandHandler<UpdateBrokerCommand>
{
    public async Task<Result> Handle(UpdateBrokerCommand request, CancellationToken cancellationToken)
    {
        var broker = await commandRepository.GetBroker(request.BrokerId, request.UserId, cancellationToken);

        if (broker is null)
        {
            logger.LogWarning("[UserId: {UserId}] [BrokerId: {BrokerId}] Broker not found.", request.UserId, request.BrokerId);
            return Result.Failure(UpdateBrokerErrors.NotFound);
        }

        var exists = await clienProxy.ClientExists(request.BrokerId, cancellationToken);

        if (exists.IsSuccess)
        {
            logger.LogWarning("[UserId: {UserId}] [BrokerId: {BrokerId}] Broker has an active client.", request.UserId, request.BrokerId);
            return Result<Broker>.Failure(UpdateBrokerErrors.ClientExists);
        }

        var testConnection = false;

        if (request.Port is >= 1 and <= 65535 || !string.IsNullOrEmpty(request.Url))
        {
            var port = request.Port is >= 1 and <= 65535 ? request.Port : broker.BrokerInfo.Port;
            var url = !string.IsNullOrEmpty(request.Url) ? request.Url : broker.BrokerInfo.Url;

            var brokerExists = await queryRepository.BrokerExists(url, port, cancellationToken);

            if (brokerExists)
            {
                logger.LogWarning("[UserId: {UserId}] [BrokerUrl: {BrokerUrl}] [Port: {Port}] Broker with this url and port is already used by someone.", request.UserId, url, port);
                return Result<Broker>.Failure(UpdateBrokerErrors.BrokerAlreadyUsed);
            }

            if (request.Port > 0)
                broker.BrokerInfo.Port = request.Port;

            if (!string.IsNullOrEmpty(request.Url))
                broker.BrokerInfo.Url = request.Url;

            testConnection = true;
        }

        if (!string.IsNullOrEmpty(request.ClientName))
        {
            var clientUsed = await queryRepository.ClientNameIsUsedForBroker(request.ClientName, broker.BrokerInfo.Url, broker.BrokerInfo.Port, cancellationToken);

            if (clientUsed)
            {
                logger.LogWarning("[UserId: {UserId}] [ClientName: {ClientName}] [BrokerUrl: {BrokerUrl}] [Port: {Port}] Client name is already used for this broker url and port.",
                    request.UserId, request.ClientName, broker.BrokerInfo.Url, broker.BrokerInfo.Port);
                return Result<Broker>.Failure(UpdateBrokerErrors.ClientNameUsed);
            }

            if (!clientUsed)
                broker.BrokerInfo.ClientName = request.ClientName;

            testConnection = true;
        }

        if (!string.IsNullOrEmpty(request.Name))
        {
            var nameUsed = await queryRepository.BrokerNameUsedByUser(request.Name, request.UserId, cancellationToken);

            if (nameUsed)
            {
                logger.LogWarning("[UserId: {UserId}] [BrokerName: {BrokerName}] Broker name is already used.", request.UserId, request.Name);
                return Result<Broker>.Failure(UpdateBrokerErrors.BrokerNameUsed);
            }

            broker.Name = request.Name;
        }

        if (request.ProtocolVersion is not BrokerProtocolVersion.Empty and not BrokerProtocolVersion.Invalid)
        {
            broker.BrokerInfo.ProtocolVersion = request.ProtocolVersion;
            testConnection = true;
        }

        if (request.UseTls is not null)
        {
            broker.BrokerInfo.UseTls = request.UseTls.Value;
            testConnection = true;
        }

        if (options.Value.TestConnectionOnChange && testConnection)
        {
            var connectionTest = await brokerService.TestConnection(
                broker.BrokerInfo.Url,
                broker.BrokerInfo.Port,
                broker.BrokerInfo.ClientName,
                broker.BrokerInfo.UseTls,
                broker.BrokerInfo.ProtocolVersion,
                request.Username,
                request.Password,
                cancellationToken);

            if (connectionTest.IsFailure)
            {
                logger.LogWarning("[UserId: {UserId}] Broker connection test failed.", request.UserId);
                return Result<Broker>.Failure(connectionTest.Errors);
            }
        }

        var result = await commandRepository.UpdateBroker(broker, cancellationToken);

        if (!result)
        {
            logger.LogError("[UserId: {UserId}] [BrokerId: {BrokerId}] Failed to update broker.", request.UserId, request.BrokerId);
            return Result.Failure(UpdateBrokerErrors.UpdateFailed, result.Errors);
        }

        logger.LogInformation("[UserId: {UserId}] [BrokerId: {BrokerId}] Broker successfully updated.", request.UserId, broker.Id);
        await messageBus.Publish(new DataSourceChangedEvent
        {
            OccurredAtUtc = timeProvider.GetUtcNow().UtcDateTime,
            DataSourceId = broker.Id,
            OwnerId = broker.OwnerId,
            Resource = DataSourceChangeResource.Metadata,
            Change = DataSourceChangeKind.Updated,
        }, cancellationToken);

        return Result.Success();
    }
}
