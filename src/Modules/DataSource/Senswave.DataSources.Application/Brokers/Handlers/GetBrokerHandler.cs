using Microsoft.EntityFrameworkCore;
using Senswave.Abstractions.Handlers;
using Senswave.Abstractions.Resulting;
using Senswave.DataSources.Application.Brokers.Errors;
using Senswave.DataSources.Application.Brokers.Queries;
using Senswave.DataSources.Domain;
using Senswave.DataSources.Domain.Brokers.Entities;
using Senswave.Shared.Resulting;

namespace Senswave.DataSources.Application.Brokers.Handlers;

public class GetBrokerConnectionsHandler(DataSourceContext dataContext) : IQueryHandler<GetBrokerConnectionsQuery, IEnumerable<Broker>>
{
    public async Task<IResult<IEnumerable<Broker>>> Handle(GetBrokerConnectionsQuery request, CancellationToken cancellationToken)
    {
        var query = dataContext.BrokerConnections
            .Where(x => x.OwnerId == request.UserId)
            .OrderBy(x => x.Name)
            .Skip((request.Page - 1) * request.Size)
            .Take(request.Size)
            .AsNoTracking();

        var result = await query.ToListAsync(cancellationToken);

        if (result.Count == 0)
            return Result<IEnumerable<Broker>>.Failure([GetBrokerConnectionsErrors.NoConnectionsFound]);

        return Result<IEnumerable<Broker>>.Success(result);
    }
}
