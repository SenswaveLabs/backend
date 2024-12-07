using Senswave.Homes.Domain.Homes.Entities;
using Senswave.Homes.Domain.Homes.Repositories;
using Senswave.Homes.Domain.Homes.Services;

namespace Senswave.Homes.Application.Homes.Services;

public class HomeAccessService(IHomeQueryRepository queryRepository) : IHomeAccessService
{
    #region Error    
    
    private readonly Error UserHasNoAccess = Error.Failure("UserHasNoAccessToHome");

    #endregion

    public async Task<Result> IsOwner(Guid userId, Guid homeId, CancellationToken cancellationToken)
    {
        var isOwner = await queryRepository.IsHomeOwner(userId, homeId, cancellationToken);

        if (isOwner)
            return Result.Success();

        return Result.Failure(UserHasNoAccess);
    }

    public async Task<Result> CanDisplay(Guid userId, Guid homeId, CancellationToken cancellationToken)
    {
        var isOwner = await queryRepository.IsHomeOwner(userId, homeId, cancellationToken);

        if (isOwner)
            return Result.Success();

        var hasAccess = await queryRepository.HasDisplayAccessToHome(userId, homeId, cancellationToken);

        if (!hasAccess)
            return Result.Failure(UserHasNoAccess);

        return Result.Success();
    }

    public async Task<Result> CanManage(Guid userId, Guid homeId, CancellationToken cancellationToken)
    {
        var isOwner = await queryRepository.IsHomeOwner(userId, homeId, cancellationToken);

        if (isOwner)
            return Result.Success();

        var hasAccess = await queryRepository.HasManageAccessToHome(userId, homeId, cancellationToken);

        if (!hasAccess)
            return Result.Failure(UserHasNoAccess);

        return Result.Success();
    }
}
