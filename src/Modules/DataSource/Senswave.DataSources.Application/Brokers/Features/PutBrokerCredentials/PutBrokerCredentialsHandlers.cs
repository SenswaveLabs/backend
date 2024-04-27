using Senswave.DataSources.Domain.Brokers.Repositories;
using Senswave.DataSources.Domain.Brokers.Services;

namespace Senswave.DataSources.Application.Brokers.Features.PutBrokerCredentials;

internal class PutBrokerCredentialsHandlers(IBrokerConnectionService brokerConnectionService, IBrokerRepository repository) : ICommandHandler<PutBrokerCredentialsCommand>
{
    public async Task<IResult> Handle(PutBrokerCredentialsCommand request, CancellationToken cancellationToken)
    {
        var broker = await repository.GetBroker(request.BrokerId, request.UserId, cancellationToken);

        if (broker == null)
            return Result.Failure([PutBrokerCredentialsErrors.NotFound]);

        broker.BrokerCredentials.Username = request.Username;
        broker.BrokerCredentials.Password = request.Password;

        await repository.UpdateBrokerAndSave(broker, cancellationToken);
        await brokerConnectionService.UpdateConnection(broker);

        return Result.Success();
    }
}
