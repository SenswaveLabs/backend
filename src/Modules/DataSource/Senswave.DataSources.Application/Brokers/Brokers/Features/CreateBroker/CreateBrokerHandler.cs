using Microsoft.Extensions.Options;
using Senswave.DataSources.Domain.Brokers.Brokers.Entities;
using Senswave.DataSources.Domain.Brokers.Brokers.Options;
using Senswave.DataSources.Domain.Brokers.Brokers.Repositories;
using Senswave.DataSources.Domain.Brokers.Brokers.Services;
using Senswave.DataSources.Domain.Brokers.Brokers.ValueObjects;

namespace Senswave.DataSources.Application.Brokers.Brokers.Features.CreateBroker;

public class PostBrokerConnectionHandler(
    IBrokerService brokerService,
    IBrokerQueryRepository queryRepository,
    IBrokerCommandRepository commandRepository,
    IOptions<BrokerOptions> options,
    ILogger<PostBrokerConnectionHandler> logger) : ICommandHandler<CreateBrokerCommand, Broker>
{
    public async Task<Result<Broker>> Handle(CreateBrokerCommand request, CancellationToken cancellationToken)
    {
        var nameExists = await queryRepository.BrokerNameUsedByUser(request.Name, request.UserId, cancellationToken);

        if (nameExists)
            return Result<Broker>.Failure(CreateBrokerErrors.NameAlreadyUsed);

        var brokerExists = await queryRepository.BrokerExists(request.Url, request.Port, cancellationToken);

        if (brokerExists)
            return Result<Broker>.Failure(CreateBrokerErrors.BrokerAlreadyUsed);

        var clientNameIsUsed = await queryRepository.ClientNameIsUsedForBroker(request.ClientName, request.Url, request.Port, cancellationToken);

        if (clientNameIsUsed)
            return Result<Broker>.Failure(CreateBrokerErrors.ClientNameUsed);

        //TODO: Redis Lock per User

        var currentBrokers = await queryRepository.CountBrokersForUser(request.UserId, cancellationToken);

        if (options.Value.Limits.Brokers <= currentBrokers)
            return Result<Broker>.Failure(CreateBrokerErrors.MaximalNumberOfBrokers);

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
                return Result<Broker>.Failure(connectionTest.Errors);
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
            return Result<Broker>.Failure(CreateBrokerErrors.CreationFailed, result.Errors);

        logger.LogInformation("[Broker: {brokerId}] Broker sucessfully created.", broker.Id);

        return Result<Broker>.Success(broker);
    }
}
