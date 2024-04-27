using Senswave.Homes.Domain.Homes.Entities;
using Senswave.Homes.Domain.Homes.Repositories;

namespace Senswave.Homes.Application.Homes.Features.GetHome;

public class GetHomeQueryHandler(IHomeRepository repository) : IQueryHandler<GetHomeQuery, Home>
{
    public async Task<IResult<Home>> Handle(GetHomeQuery request, CancellationToken cancellationToken)
    {
        var home = await repository.GetHome(request.UserId, request.HomeId, cancellationToken);
        
        if (home == null)
            return Result<Home>.Failure([GetHomeErrors.HomeNotFound]);

        return Result<Home>.Success(home);
    }
}