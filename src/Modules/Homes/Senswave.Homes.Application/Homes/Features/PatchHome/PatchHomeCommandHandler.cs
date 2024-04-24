using Microsoft.EntityFrameworkCore;
using Senswave.Abstractions.Handlers;
using Senswave.Abstractions.Resulting;
using Senswave.Homes.Domain;
using Senswave.Homes.Domain.Homes.Entities;
using Senswave.Shared.Resulting;


namespace Senswave.Homes.Application.Homes.Features.PatchHome;

public class PatchHomeCommandHandler(HomeContext dataContext): ICommandHandler<PatchHomeCommand,Home>
{
    public async Task<IResult<Home>> Handle(PatchHomeCommand request, CancellationToken cancellationToken)
    {
        var home = await dataContext.Homes
            .Include(h => h.Location)
            .Where(h => h.OwnerId == request.OwnerId && h.Id == request.HomeId)
            .AsNoTracking()
            .FirstOrDefaultAsync(cancellationToken);

        if (home == null)
        {
            return Result<Home>.Failure([PatchHomeError.HomeNotFound]);
        }

        if (!string.IsNullOrEmpty(request.Name))
            home.Name = request.Name;
        
        if (!string.IsNullOrEmpty(request.Description))
            home.Description = request.Description;
        
        if (!string.IsNullOrEmpty(request.Icon))
            home.Icon = request.Icon;
        
        
        // Location
        // If all provided information about location are null/empty, there is no need to have location in database
        if (!string.IsNullOrEmpty(request.Country) || !string.IsNullOrEmpty(request.City) ||
            !string.IsNullOrEmpty(request.Street) || !string.IsNullOrEmpty(request.HouseNumber)
            || Between(request.Longitude, -180, 180) && Between(request.Latitude, -90, 90))
        {
            var location = home.Location;
            if (location == null)
            {
                return Result<Home>.Failure([PatchHomeError.LocationNotFound]);
            }
            
            if (!string.IsNullOrEmpty(request.Country))
                location.Country = request.Country;
            
            if (!string.IsNullOrEmpty(request.City))
                location.City = request.City;
            
            if (!string.IsNullOrEmpty(request.Street))
                location.Street = request.Street;
            
            if (!string.IsNullOrEmpty(request.HouseNumber))
                location.HouseNumber = request.HouseNumber;
            
            if (Between(request.Longitude, -180, 180) && request.Longitude != 0)
                location.GeographicLocalisation.Longitude = request.Longitude;
            
            if (Between(request.Latitude, -90, 90) && request.Latitude != 0)
                location.GeographicLocalisation.Latitude = request.Latitude;
            
            location.UpdatedAtUtc = DateTime.UtcNow;
            dataContext.Locations.Update(location);
        }
        
        home.UpdatedAtUtc = DateTime.UtcNow;
        
        await dataContext.SaveChangesAsync(cancellationToken);

        return Result<Home>.Success(home);
    }

    private bool Between(double element, double min, double max)
    {
        return min <= element && element <= max;
    }
}