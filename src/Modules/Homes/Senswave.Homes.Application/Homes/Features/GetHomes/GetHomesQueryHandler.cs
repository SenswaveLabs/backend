using Senswave.Homes.Domain.Homes.Entities;
using Senswave.Homes.Domain.Homes.Repositories;

namespace Senswave.Homes.Application.Homes.Features.GetHomes;

public class GetHomesQueryHandler(IHomeRepository repository): IQueryHandler<GetHomesQuery, IEnumerable<Home>>
{
    public async Task<IResult<IEnumerable<Home>>> Handle(GetHomesQuery request, CancellationToken cancellationToken)
    {
        var page = (request.Page - 1) * request.Size;

        List<Home> homes = await repository.GetHomes(request.UserId, page, request.Size, cancellationToken);

        if (homes.Count == 0)
            return Result<IEnumerable<Home>>.Failure([GetHomesErrors.HomesNotFound]);
        
        return Result<IEnumerable<Home>>.Success(homes);
    }       
}