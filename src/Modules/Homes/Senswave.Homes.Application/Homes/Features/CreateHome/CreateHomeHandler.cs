using Microsoft.Extensions.Options;
using Senswave.Homes.Domain.Homes.Entities;
using Senswave.Homes.Domain.Homes.Options;
using Senswave.Homes.Domain.Homes.Repositories;
using Senswave.Homes.Domain.Homes.ValueObjects;

namespace Senswave.Homes.Application.Homes.Features.CreateHome;

public class CreateHomeHandler(
    IOptions<HomeOptions> options,
    IHomeQueryRepository queryRepository,
    IHomeCommandRepository repository) : ICommandHandler<CreateHomeCommand, Home>
{
    public async Task<Result<Home>> Handle(CreateHomeCommand request, CancellationToken cancellationToken)
    {
        var exists = await repository.HomeExists(request.UserId, request.Name, cancellationToken);

        if (exists)
            return Result<Home>.Failure([CreateHomeErrors.NameAlreadyUsed]);

        Location? location = null;

        if (request.Longitude != double.MinValue && request.Latitude != double.MinValue)
        {
            location = new()
            {
                Latitude = request.Latitude,
                Longitude = request.Longitude
            };
        }

        //TODO: Redis Lock per User

        var currentUserHomes = await queryRepository.CountOwnedHomesByUser(request.UserId, cancellationToken);

        if (options.Value.Limits.Homes <= currentUserHomes)
            return Result<Home>.Failure(CreateHomeErrors.LimitOfHomesReached);

        var home = new Home
        {
            OwnerId = request.UserId,
            Name = request.Name,
            Description = request.Description,
            Icon = request.Icon,

            Location = location,

            CreatedAtUtc = DateTime.UtcNow,
            UpdatedAtUtc = DateTime.UtcNow
        };

        var result = await repository.CreateHome(home, cancellationToken);

        if (result.IsFailure)
            return Result<Home>.Failure(result.Errors);

        return Result<Home>.Success(home);
    }
}