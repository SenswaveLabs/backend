using Senswave.Homes.Domain.Homes.Entities;
using Senswave.Homes.Domain.Homes.Repositories;
using Senswave.Homes.Domain.ShareHomes.Enums;
using Senswave.Homes.Domain.ShareHomes.Repositories;

namespace Senswave.Homes.Application.Homes.Features.GetHomes;

public class GetHomesQueryHandler(
    IHomeRepository repository,
    IHomeSharingRepository sharingRepository)
    : IQueryHandler<GetHomesQuery, IEnumerable<Home>>
{
    public async Task<IResult<IEnumerable<Home>>> Handle(GetHomesQuery request, CancellationToken cancellationToken)
    {
        var page = (request.Page - 1) * request.Size;
        
        var homes = await repository
            .GetHomes(request.UserId, page, request.Size, cancellationToken);

        var homeSharings =  await sharingRepository
            .GetAllHomeSharingToUser(request.UserId, HomeSharingType.Get, cancellationToken);

        var sharedHomes = homeSharings
            .Select(x => x.Home)
            .ToList();
        
        if (homes.Count == 0 && sharedHomes.Count == 0)
            return Result<IEnumerable<Home>>.Failure([GetHomesErrors.HomesNotFound]);

        // TODO: Can add some parameter that will tell on the frontend type of the privilige that user has to give hom
        var allHomesToReturn = homes
            .Concat(sharedHomes)
            .DistinctBy(x => x.Id)
            .ToList();
        
        return Result<IEnumerable<Home>>.Success(allHomesToReturn);
    }       
}