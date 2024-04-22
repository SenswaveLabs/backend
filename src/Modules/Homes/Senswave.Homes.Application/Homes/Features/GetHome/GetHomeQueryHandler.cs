using Microsoft.EntityFrameworkCore;
using Senswave.Abstractions.Handlers;
using Senswave.Abstractions.Resulting;
using Senswave.Homes.Application.Homes.Features.GetHomes;
using Senswave.Homes.Domain;
using Senswave.Homes.Domain.Homes.Entities;
using Senswave.Shared.Resulting;

namespace Senswave.Homes.Application.Homes.Features.GetHome;

public class GetHomeQueryHandler(HomeContext dataContext): IQueryHandler<GetHomeQuery, Home>
{
    public async Task<IResult<Home>> Handle(GetHomeQuery request, CancellationToken cancellationToken)
    {
        var home = await dataContext.Homes
            .Include(h => h.Location)
            .Where(h => h.OwnerId == request.UserId && h.Id == request.HomeId)
            .AsNoTracking()
            .FirstOrDefaultAsync(cancellationToken);
        
        // Home with this id not found 
        if (home == null)
            return Result<Home>.Failure([GetHomeErrors.HomeNotFound]);

        return Result<Home>.Success(home);
    }
}