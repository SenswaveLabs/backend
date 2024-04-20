using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using Senswave.Abstractions.Handlers;
using Senswave.Abstractions.Resulting;
using Senswave.DataSources.Domain.Brokers.Entities;
using Senswave.Homes.Domain;
using Senswave.Homes.Domain.Homes.Entities;
using Senswave.Homes.Domain.Homes.ValueObjects;
using Senswave.Shared.Resulting;

namespace Senswave.Homes.Application.Homes.Features.PostHome;

public class PostHomeCommandHandler(HomeContext context, ILogger<PostHomeCommandHandler> logger)
    : ICommandHandler<PostHomeCommand, Home>
{
    public async Task<IResult<Home>> Handle(PostHomeCommand request, CancellationToken cancellationToken)
    {
        /* TODO: Assumed that user can not have two homes with the same names
                    Another values may remains the same (location, broker, etc ...) */
        
        // Assumed that user may have got the n-homes with the same values

        var exists = await context.Homes
            .AnyAsync(home => home.Name == request.Name && home.OwnerId == request.OwnerId);

        if (exists)
        {
            return Result<Home>.Failure([PostHomeError.NameAlreadyUsed]);
        }
        
        var home = new Home
        {
            OwnerId = request.OwnerId,
            Name = request.Name,
            Description = request.Description,
            Icon = request.Icon,
            
            // In the future may be added by user 
            DefaultBrokerId = System.Guid.Empty, 
            
            CreatedAtUtc = DateTime.UtcNow,
            UpdatedAtUtc = DateTime.UtcNow
        };

        var location = new Location
        {
            Country = request.Country,
            City = request.City,
            Street = request.Street,
            HouseNumber = request.HouseNumber,

            GeographicLocalisation = new GeographicLocalisation
            {
                Latitude = request.Latitude,
                Longitude = request.Longitude
            },

            Home = home,
            HomeId = home.Id,

            CreatedAtUtc = DateTime.UtcNow,
            UpdatedAtUtc = DateTime.UtcNow
        };

        await context.Homes.AddAsync(home, cancellationToken);
        await context.Locations.AddAsync(location, cancellationToken);
        
        await context.SaveChangesAsync(cancellationToken);
        
        logger.LogInformation("Home {homeName} successfully added", home.Name);
        logger.LogInformation("Location {locationCountry} successfully added", location.Country);
        return Result<Home>.Success(home);
    }
}