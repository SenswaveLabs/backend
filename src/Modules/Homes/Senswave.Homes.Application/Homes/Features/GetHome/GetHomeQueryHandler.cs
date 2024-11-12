using Senswave.Homes.Domain.Homes.Entities;
using Senswave.Homes.Domain.Homes.Repositories;
using Senswave.Homes.Domain.ShareHomes.Enums;
using Senswave.Homes.Domain.ShareHomes.Repositories;

namespace Senswave.Homes.Application.Homes.Features.GetHome;

public class GetHomeQueryHandler(
    IHomeRepository repository,
    IHomeSharingRepository homeSharingRepository) 
    : IQueryHandler<GetHomeQuery, Home>
{
    public async Task<IResult<Home>> Handle(GetHomeQuery request, CancellationToken cancellationToken)
    {
        var home = await repository.GetHome(request.UserId, request.HomeId, cancellationToken);

        if (home == null)
        {
            var sharedHome = await homeSharingRepository.GetHomeSharingByHomeAndUser(request.HomeId, request.UserId,
                HomeSharingType.Get, cancellationToken);
            
            if (sharedHome == null)
                return Result<Home>.Failure([GetHomeErrors.HomeNotFound]);
            
            home = sharedHome.Home;
        }

        return Result<Home>.Success(home);
    }
}