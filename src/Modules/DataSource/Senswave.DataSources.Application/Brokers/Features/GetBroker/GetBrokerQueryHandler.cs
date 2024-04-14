using Microsoft.EntityFrameworkCore;
using Senswave.Abstractions.Handlers;
using Senswave.Abstractions.Resulting;
using Senswave.DataSources.Domain;
using Senswave.DataSources.Domain.Brokers.Entities;
using Senswave.Shared.Resulting;

namespace Senswave.DataSources.Application.Brokers.Features.GetBroker;

public class GetBrokerQueryHandler(DataSourceContext context) : IQueryHandler<GetBrokerQuery, Broker>
{
    public async Task<IResult<Broker>> Handle(GetBrokerQuery request, CancellationToken cancellationToken)
    {
        var query = await context.Brokers
            .Where(x => x.OwnerId == request.OwnerId && x.Id.ToString() == request.BrokerId)
            .AsNoTracking()
            .FirstOrDefaultAsync(cancellationToken);

        if (query == null)
            return Result<Broker>.Failure([GetBrokerErrors.NotFound]);

        return Result<Broker>.Success(query);
    }
}
