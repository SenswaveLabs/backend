using Senswave.DataSources.Domain.Brokers.Brokers.Entities;
using Senswave.DataSources.Domain.Brokers.Brokers.Enums;
using Senswave.DataSources.Domain.Brokers.Brokers.Repositories;
using Senswave.DataSources.Domain.Brokers.Clients.Proxy;

namespace Senswave.DataSources.Application.Brokers.Brokers.PatchBroker;

public class PatchBrokerHandler(
    IClientProxy clienProxy,
    IBrokerQueryRepository queryRepository,
    IBrokerCommandRepository commandRepository,
    ILogger<PatchBrokerHandler> logger) : ICommandHandler<PatchBrokerCommand>
{
    public async Task<Result> Handle(PatchBrokerCommand request, CancellationToken cancellationToken)
    {
        var broker = await commandRepository.GetBroker(request.BrokerId, request.UserId, cancellationToken);

        if (broker is null)
            return Result.Failure(PatchBrokerErrors.NotFound);

        var exists = await clienProxy.ClientExists(request.BrokerId, cancellationToken);

        if (exists.IsSuccess)
            return Result<Broker>.Failure(PatchBrokerErrors.ClientExists);

        if (request.Port > 0 || !string.IsNullOrEmpty(request.Url))
        {
            var port = request.Port > 0 ? request.Port : broker.BrokerInfo.Port;
            var url = !string.IsNullOrEmpty(request.Url) ? request.Url : broker.BrokerInfo.Url;

            var brokerExists = await queryRepository.BrokerExistsForUser(request.UserId, url, port, cancellationToken);

            if (brokerExists)
                return Result<Broker>.Failure(PatchBrokerErrors.BrokerAlreadyUsed);

            if (request.Port > 0)
                broker.BrokerInfo.Port = request.Port;

            if (!string.IsNullOrEmpty(request.Url))
                broker.BrokerInfo.Url = request.Url;
        }

        if (!string.IsNullOrEmpty(request.ClientName))
        {
            var clientUsed = await queryRepository.ClientNameIsUsedForBroker(request.ClientName, broker.BrokerInfo.Url, broker.BrokerInfo.Port, cancellationToken);

            if (clientUsed)
                return Result<Broker>.Failure(PatchBrokerErrors.ClientNameUsed);

            if (!clientUsed)
                broker.BrokerInfo.ClientName = request.ClientName;
        }

        if (!string.IsNullOrEmpty(request.Name))
        {
            var nameUsed = await queryRepository.BrokerNameUsedByUser(request.Name, request.UserId, cancellationToken);

            if (nameUsed)
                return Result<Broker>.Failure(PatchBrokerErrors.BrokerNameUsed);

            broker.Name = request.Name;
        }

        if (!string.IsNullOrEmpty(request.Description))
            broker.Description = request.Description;

        if (request.ProtocolVersion != BrokerProtocolVersion.Empty)
            broker.BrokerInfo.ProtocolVersion = request.ProtocolVersion;

        if (request.UseTls is not null)
            broker.BrokerInfo.UseTls = request.UseTls.Value;

        broker.UpdatedAtUtc = DateTime.UtcNow;

        var result = await commandRepository.UpdateBroker(broker, cancellationToken);

        if (!result)
            return Result.Failure(PatchBrokerErrors.UpdateFailed, result.Errors);

        logger.LogInformation("[Broker: {brokerId}] Broker sucessfully updated.", broker.Id);

        return Result.Success();
    }
}
