using Senswave.Homes.Domain.Homes.Entities;
using Senswave.Homes.Domain.Homes.Entities.Sharing;
using Senswave.Homes.Domain.Homes.Repositories;

namespace Senswave.Homes.Application.Homes.Features.GetHomes;

public class GetHomesQueryHandler(
    IHomeRepository repository,
    IHomeSharingRepository sharingRepository)
    : IQueryHandler<GetHomesQuery, IEnumerable<Home>>
{
    public async Task<IResult<IEnumerable<Home>>> Handle(GetHomesQuery request, CancellationToken cancellationToken)
    {
        var page = (request.Page - 1) * request.Size;
        
        // Homes that belongs to user
        List<Home> homes = await repository.GetHomes(request.UserId, page, request.Size, cancellationToken);
        
        // Homes that user has access to
        List<HomeSharing> homeSharings = 
            await sharingRepository.GetAllHomeSharingToUser(request.UserId, HomeSharingType.Get, cancellationToken);

        List<Home> sharedHomes = homeSharings
            .Select(x => x.Home)
            .ToList();
        
        if (homes.Count == 0 && sharedHomes.Count == 0)
            return Result<IEnumerable<Home>>.Failure([GetHomesErrors.HomesNotFound]);
        
        // TODO: Can add some parameter that will tell on the frontend type of the privilige that user has to give hom
        List<Home> allHomesToReturn = homes
            .Concat(sharedHomes)
            .ToList();
        
        return Result<IEnumerable<Home>>.Success(allHomesToReturn);
    }       
}