using Microsoft.EntityFrameworkCore;
using Senswave.Abstractions.Handlers;
using Senswave.Abstractions.Resulting;
using Senswave.DataSources.Domain.BrokerConnections.Entities;
using Senswave.DataSources.Domain.BrokerConnections.Errors;
using Senswave.DataSources.Domain.BrokerConnections.Queries;
using Senswave.Shared.Resulting;

namespace Senswave.DataSources.Domain.BrokerConnections.Handlers;

public class GetBrokerConnectionsHandler(DataSourceContext dataContext) : IResultHandler<GetBrokerConnectionsQuery, IEnumerable<BrokerConnection>>
{
    public async Task<IResult<IEnumerable<BrokerConnection>>> Handle(GetBrokerConnectionsQuery request, CancellationToken cancellationToken)
    {
        var query = dataContext.BrokerConnections
            .Where(x => x.OwnerId == request.UserId)
            .OrderBy(x => x.Name)
            .Skip((request.Page - 1) * request.Size)
            .Take(request.Size)
            .AsNoTracking();

        var result = await query.ToListAsync(cancellationToken);

        if (result.Count == 0)
            return Result<IEnumerable<BrokerConnection>>.Failure([GetBrokerConnectionsErrors.NoConnectionsFound]);

        return Result<IEnumerable<BrokerConnection>>.Success(result);
    }
}
