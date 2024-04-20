using Microsoft.EntityFrameworkCore;
using Senswave.Abstractions.Handlers;
using Senswave.Abstractions.Resulting;
using Senswave.DataSources.Domain;
using Senswave.Homes.Domain;
using Senswave.Homes.Domain.Homes.Entities;
using Senswave.Shared.Resulting;

namespace Senswave.Homes.Application.Homes.Features.GetHomes;

public class GetHomesQueryHandler(HomeContext dataContext): IQueryHandler<GetHomesQuery, IEnumerable<Home>>
{
    public async Task<IResult<IEnumerable<Home>>> Handle(GetHomesQuery request, CancellationToken cancellationToken)
    {
        
        var query = dataContext.Homes
            .Where(home => home.OwnerId == request.UserId)
            .OrderBy(home => home.Name)
            .Skip((request.Page - 1) * request.Size)
            .Take((request.Size))
            .Include(home => home.Location)
            .AsNoTracking();

        var homes = await query.ToListAsync(cancellationToken);

        if (homes.Count == 0)
        {
            return Result<IEnumerable<Home>>.Failure([GetHomesErrors.HomesNotFound]);
        }

        return Result<IEnumerable<Home>>.Success(homes);
    }       
}