using Senswave.Homes.Domain.Homes.Entities;
using Senswave.Homes.Domain.Homes.Repositories;
using Senswave.Homes.Domain.Homes.Services;
using Senswave.Homes.Domain.Homes.ValueObjects;

namespace Senswave.Homes.Application.Homes.Features.PatchHome;

public class PatchHomeCommandHandler(
    IHomeAccessService accessService,
    IHomeCommandRepository repository,
    ILogger<PatchHomeCommandHandler> logger) : ICommandHandler<PatchHomeCommand, Home>
{
    public async Task<Result<Home>> Handle(PatchHomeCommand request, CancellationToken cancellationToken)
    {
        var canManage = await accessService.CanManage(request.UserId, request.HomeId, cancellationToken);

        if (!canManage)
            return Result<Home>.Failure(canManage.Errors);

        var home = await repository.GetHome(request.HomeId, cancellationToken);

        if (home == null)
            return Result<Home>.Failure([PatchHomeError.HomeNotFound]);
        
        if (!string.IsNullOrEmpty(request.Name))
        {
            var homeWithNameExists = await repository.HomeExists(request.UserId, request.Name, cancellationToken);

            if (homeWithNameExists)
                return Result<Home>.Failure([PatchHomeError.HomeNameUsed]);

            home.Name = request.Name;
        }

        if (!string.IsNullOrEmpty(request.Description))
            home.Description = request.Description;

        if (!string.IsNullOrEmpty(request.Icon))
            home.Icon = request.Icon;

        UpdateLocation(home, request);

        var result = await repository.UpdateHome(home, cancellationToken);

        if (result.IsFailure)
            return Result<Home>.Failure(result.Errors);

        return Result<Home>.Success(home);
    }

    private void UpdateLocation(Home home, PatchHomeCommand request)
    {
        if (request.RemoveLocalization)
        {
            home.Location = null;

            logger.LogInformation("[Home: {homeId}] Removed location for home.", home.Id);
            return;
        }

        if (home.Location == null && request.Longitude != double.MinValue && request.Latitude != double.MaxValue)
        {

            home.Location = new Location()
            {
                Latitude = request.Longitude,
                Longitude = request.Latitude,
                Home = home
            };

            logger.LogInformation("[Home: {homeId}] Created location for home.", home.Id);
            return;
        }

        if (home.Location == null)
            return;

        if (request.Longitude != double.MinValue && request.Longitude != home.Location.Longitude)
            home.Location.Longitude = request.Longitude;

        if (request.Latitude != double.MinValue && request.Latitude != home.Location.Latitude)
            home.Location.Latitude = request.Latitude;
    }
}