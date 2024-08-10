using MassTransit;
using Senswave.DataSources.Domain.Brokers.Brokers.Entities;
using Senswave.DataSources.Domain.Brokers.Brokers.Enums;
using Senswave.DataSources.Domain.Brokers.Brokers.Repositories;
using Senswave.Integration.DataSource.BrokerConnection.ClientExists;

namespace Senswave.DataSources.Application.Brokers.Brokers.PatchBroker;

public class PatchBrokerHandler(IRequestClient<ClientExistsRequest> clientExistsClient,
    IBrokerRepository repository) : ICommandHandler<PatchBrokerCommand>
{
    public async Task<IResult> Handle(PatchBrokerCommand request, CancellationToken cancellationToken)
    {
        var broker = await repository.GetBroker(request.BrokerId, request.UserId, cancellationToken);

        if (broker == null)
            return Result.Failure([PatchBrokerErrors.NotFound]);

        if (request.Port > 0 || !string.IsNullOrEmpty(request.Url))
        {
            var port = request.Port > 0 ? request.Port : broker.BrokerInfo.Port;
            var url = !string.IsNullOrEmpty(request.Url) ? request.Url : broker.BrokerInfo.Url;

            var brokerExists = await repository.BrokerExistsForUser(request.UserId, url, port, cancellationToken);

            if (brokerExists)
                return Result<Broker>.Failure([PatchBrokerErrors.BrokerAlreadyUsed]);
        }

        var exists = await clientExistsClient.GetResponse<ClientExistsResponse>(new ClientExistsRequest { BrokerId = broker.Id }, cancellationToken);

        if (exists.Message.ClientExists)
            return Result<Broker>.Failure([PatchBrokerErrors.ClientExists]);


        if (!string.IsNullOrEmpty(request.ClientName))
        {
            var port = request.Port > 0 ? request.Port : broker.BrokerInfo.Port;
            var url = !string.IsNullOrEmpty(request.Url) ? request.Url : broker.BrokerInfo.Url;
            var clientName = !string.IsNullOrEmpty(request.ClientName) ? request.ClientName : broker.BrokerInfo.ClientName;

            var clientNameUsedForBroker = await repository.IsClientNameUsedForBroker(clientName, url, port, cancellationToken);

            if (clientNameUsedForBroker)
                return Result<Broker>.Failure([PatchBrokerErrors.ClientNameInUser]);
        }

        if (!string.IsNullOrEmpty(request.Name))
        {
            var nameUsed = await repository.BrokerNameUsedByUser(request.Name, request.UserId, cancellationToken);

            if (nameUsed)
                return Result<Broker>.Failure([PatchBrokerErrors.NameAlreadyUsed]);

            broker.Name = request.Name;
        }

        if (!string.IsNullOrEmpty(request.Description))
            broker.Description = request.Description;

        if (!string.IsNullOrEmpty(request.Url))
            broker.BrokerInfo.Url = request.Url;

        if (!string.IsNullOrEmpty(request.ClientName))
            broker.BrokerInfo.ClientName = request.ClientName;

        if (request.ProtocolVersion != BrokerProtocolVersion.Empty)
            broker.BrokerInfo.ProtocolVersion = request.ProtocolVersion;

        if (request.Port > 0)
            broker.BrokerInfo.Port = request.Port;

        if (request.UseTls is not null)
            broker.BrokerInfo.UseTls = request.UseTls.Value;

        broker.UpdatedAtUtc = DateTime.UtcNow;

        await repository.UpdateBrokerAndSave(broker, cancellationToken);

        return Result.Success();
    }
}
