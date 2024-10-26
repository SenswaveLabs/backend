using Senswave.Homes.Domain.Homes.Entities;
using Senswave.Homes.Domain.Homes.Entities.Sharing;
using Senswave.Homes.Domain.Homes.Repositories;
using Senswave.Homes.Domain.Homes.ValueObjects;

namespace Senswave.Homes.Application.Homes.Features.PatchHome;

public class PatchHomeCommandHandler(
    IHomeRepository repository,
    IHomeSharingRepository homeSharingRepository)
    : ICommandHandler<PatchHomeCommand, Home>
{
    public async Task<IResult<Home>> Handle(PatchHomeCommand request, CancellationToken cancellationToken)
    {
        var home = await repository.GetHome(request.UserId, request.HomeId, cancellationToken);

        if (home == null)
        {
            var homeSharing = await homeSharingRepository.GetHomeSharingByHomeAndUser(request.HomeId, request.UserId,
                HomeSharingType.Manage, cancellationToken);
            
            if (homeSharing == null)
                return Result<Home>.Failure([PatchHomeError.HomeNotFound]);

            home = homeSharing.Home;
        }

        if (!string.IsNullOrEmpty(request.Name))
            home.Name = request.Name;

        if (!string.IsNullOrEmpty(request.Description))
            home.Description = request.Description;

        if (!string.IsNullOrEmpty(request.Icon))
            home.Icon = request.Icon;

        home.Location ??= new Location();

        if (!string.IsNullOrEmpty(request.Country))
            home.Location.Country = request.Country;

        if (!string.IsNullOrEmpty(request.City))
            home.Location.City = request.City;

        if (!string.IsNullOrEmpty(request.Street))
            home.Location.Street = request.Street;

        if (!string.IsNullOrEmpty(request.HouseNumber))
            home.Location.HouseNumber = request.HouseNumber;

        if (request.Longitude != double.MinValue && request.Longitude != home.Location.Longitude)
            home.Location.Longitude = request.Longitude;

        if (request.Latitude != double.MinValue && request.Latitude != home.Location.Latitude)
            home.Location.Latitude = request.Latitude;

        home.UpdatedAtUtc = DateTime.UtcNow;

        await repository.UpdateAndSaveHome(home, cancellationToken);

        return Result<Home>.Success(home);
    }
}