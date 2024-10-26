using Senswave.Homes.Domain.Homes.Entities.Sharing;
using Senswave.Homes.Domain.Homes.Repositories;
using Senswave.Homes.Domain.Homes.ValueObjects;

namespace Senswave.Homes.Application.Homes.Features.PutHomeLocation;

public class PutHomeLocationHandler(
    IHomeRepository repository,
    IHomeSharingRepository homeSharingRepository)
    : ICommandHandler<PutHomeLocationCommand>
{
    public async Task<IResult> Handle(PutHomeLocationCommand request, CancellationToken cancellationToken)
    {
        var home = await repository.GetHome(request.OwnerId, request.HomeId, cancellationToken);

        // Can not add location to not existing home
        if (home == null)
        {
            var homeSharing = await homeSharingRepository.GetHomeSharingByHomeAndUser(request.HomeId, request.OwnerId,
                HomeSharingType.Manage, cancellationToken);
            
            if (homeSharing == null)
                return Result.Failure([PutHomeLocationErrors.HomeNotFound]);

            home = homeSharing.Home;
        }
            
        
        // Create new location and update
        var location = new Location
        {
            Country = request.Country,
            City = request.City,
            Street = request.Street,
            HouseNumber = request.HouseNumber,  

            Latitude = request.Latitude,
            Longitude = request.Longitude
        };

        home.Location = location;

        await repository.UpdateAndSaveHome(home, cancellationToken);

        return Result.Success();
    }
}