using Microsoft.EntityFrameworkCore;
using Senswave.Abstractions.Handlers;
using Senswave.Abstractions.Resulting;
using Senswave.DataSources.Domain;
using Senswave.DataSources.Domain.Brokers.Services;
using Senswave.Shared.Resulting;

namespace Senswave.DataSources.Application.Brokers.Features.PutBrokerCredentials;

internal class PutBrokerCredentialsHandlers(IBrokerConnectionService brokerConnectionService, DataSourceContext context) : ICommandHandler<PutBrokerCredentialsCommand>
{
    public async Task<IResult> Handle(PutBrokerCredentialsCommand request, CancellationToken cancellationToken)
    {
        var broker = await context.Brokers
            .FirstOrDefaultAsync(x => x.Id.ToString() == request.BrokerId && x.OwnerId == request.OwnerId, cancellationToken);

        if (broker == null)
        {
            return Result.Failure([PutBrokerCredentialsErrors.NotFound]);
        }

        broker.BrokerCredentials.Username = request.Username;
        broker.BrokerCredentials.Password = request.Password;

        await context.SaveChangesAsync(cancellationToken);

        await brokerConnectionService.UpdateConnection(broker);

        return Result.Success();
    }
}
