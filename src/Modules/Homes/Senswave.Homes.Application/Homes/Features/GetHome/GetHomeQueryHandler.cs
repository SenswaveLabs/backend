using Senswave.Homes.Domain.Homes.Entities;
using Senswave.Homes.Domain.Homes.Repositories;
using Senswave.Homes.Domain.Homes.Services;

namespace Senswave.Homes.Application.Homes.Features.GetHome;

public class GetHomeQueryHandler(
    IHomeAccessService accessService,
    IHomeQueryRepository repository) : IQueryHandler<GetHomeQuery, Home>
{
    public async Task<Result<Home>> Handle(GetHomeQuery request, CancellationToken cancellationToken)
    {
        var canDisplay = await accessService.CanDisplay(request.UserId, request.HomeId, cancellationToken);

        if (!canDisplay)
            return Result<Home>.Failure(canDisplay.Errors);
        
        var home = await repository.GetHomeWithRooms(request.HomeId, cancellationToken);

        if (home is null)
            return Result<Home>.Failure(GetHomeErrors.HomeNotFound);
        
        return Result<Home>.Success(home);
    }
}