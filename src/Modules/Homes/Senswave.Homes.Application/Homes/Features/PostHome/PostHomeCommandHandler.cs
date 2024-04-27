using Senswave.Homes.Domain.Homes.Entities;
using Senswave.Homes.Domain.Homes.Repositories;
using Senswave.Homes.Domain.Homes.ValueObjects;

namespace Senswave.Homes.Application.Homes.Features.PostHome;

public class PostHomeCommandHandler(IHomeRepository repository, ILogger<PostHomeCommandHandler> logger)
    : ICommandHandler<PostHomeCommand, Home>
{
    public async Task<IResult<Home>> Handle(PostHomeCommand request, CancellationToken cancellationToken)
    {
        /* TODO: Assumed that user can not have two homes with the same names
                    Another values may remains the same (location, broker, etc ...) */
        
        // Assumed that user may have got the n-homes with the same values
        var exists = await repository.HomeExists(request.UserId, request.Name, cancellationToken);

        if (exists)
        {
            return Result<Home>.Failure([PostHomeError.NameAlreadyUsed]);
        }
        
        var home = new Home
        {
            OwnerId = request.UserId,
            Name = request.Name,
            Description = request.Description,
            Icon = request.Icon,
            
            DefaultBrokerId = Guid.Empty, 
            
            CreatedAtUtc = DateTime.UtcNow,
            UpdatedAtUtc = DateTime.UtcNow
        };

        var location = new Location
        {
            Country = request.Country,
            City = request.City,
            Street = request.Street,
            HouseNumber = request.HouseNumber,
            Latitude = request.Latitude,
            Longitude = request.Longitude,
            Home = home,
        };

        await repository.CreateAndSaveHome(home, cancellationToken);
        logger.LogInformation("Home {homeName} successfully added", home.Name);

        return Result<Home>.Success(home);
    }
}