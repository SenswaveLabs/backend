using Senswave.Homes.Domain.Homes.Repositories;
using Senswave.Homes.Domain.Homes.ValueObjects;
using Senswave.Homes.Domain.ShareHomes.Enums;
using Senswave.Homes.Domain.ShareHomes.Repositories;

namespace Senswave.Homes.Application.Homes.Features.PutHomeLocation;

public class PutHomeLocationHandler(
    IHomeRepository repository,
    IHomeSharingRepository homeSharingRepository)
    : ICommandHandler<PutHomeLocationCommand>
{
    public async Task<IResult> Handle(PutHomeLocationCommand request, CancellationToken cancellationToken)
    {
        var home = await repository.GetHome(request.OwnerId, request.HomeId, cancellationToken);

        if (home == null)
        {
            var homeSharing = await homeSharingRepository.GetHomeSharingByHomeAndUser(request.HomeId, request.OwnerId,
                HomeSharingType.Manage, cancellationToken);
            
            if (homeSharing == null)
                return Result.Failure([PutHomeLocationErrors.HomeNotFound]);

            home = homeSharing.Home;
        }
            
        var location = new Location
        {
            Latitude = request.Latitude,
            Longitude = request.Longitude
        };

        home.Location = location;

        await repository.UpdateAndSaveHome(home, cancellationToken);

        return Result.Success();
    }
}