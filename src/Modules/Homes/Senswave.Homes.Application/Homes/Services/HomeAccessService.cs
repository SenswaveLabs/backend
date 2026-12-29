using Senswave.Homes.Domain.Homes.Repositories;
using Senswave.Homes.Domain.Homes.Services;

namespace Senswave.Homes.Application.Homes.Services;

public class HomeAccessService(IHomeQueryRepository queryRepository,
    ILogger<HomeAccessService> logger) : IHomeAccessService
{
    #region Error    

    private static readonly Error AccessDenied = Error.Forbidden("AccessDenied", "User does not have the right to do this");

    private static readonly Error HomeNotFound = Error.NotFound("HomeNotFound", "Home not found for user.");

    #endregion

    public Task<Result> IsOwner(Guid userId, Guid homeId, CancellationToken cancellationToken)
        => IsOwner(userId, homeId, HomeNotFound, cancellationToken);

    public async Task<Result> IsOwner(Guid userId, Guid homeId, Error notFound, CancellationToken cancellationToken)
    {
        var isOwner = await queryRepository.IsHomeOwner(userId, homeId, cancellationToken);

        if (isOwner)
        {
            logger.LogInformation("[HomeId: {HomeId}] [UserId: {UserId}] User is the owner.", homeId, userId);
            return Result.Success();
        }

        logger.LogWarning("[HomeId: {HomeId}] [UserId: {UserId}] User is not the owner.", homeId, userId);
        return await MissingRight(userId, homeId, notFound, cancellationToken);
    }

    public async Task<Result> CanDisplay(Guid userId, Guid homeId, CancellationToken cancellationToken)
    {
        var isOwner = await queryRepository.IsHomeOwner(userId, homeId, cancellationToken);

        if (isOwner)
        {
            logger.LogInformation("[HomeId: {HomeId}] [UserId: {UserId}] User has display access as owner.", homeId, userId);
            return Result.Success();
        }

        var hasAccess = await queryRepository.HasDisplayAccessToHome(userId, homeId, cancellationToken);

        if (!hasAccess)
        {
            logger.LogWarning("[HomeId: {HomeId}] [UserId: {UserId}] User has no display access.", homeId, userId);
            return Result.Failure(HomeNotFound);
        }

        logger.LogInformation("[HomeId: {HomeId}] [UserId: {UserId}] User has display access.", homeId, userId);
        return Result.Success();
    }

    public async Task<Result> CanManage(Guid userId, Guid homeId, CancellationToken cancellationToken)
    {
        var isOwner = await queryRepository.IsHomeOwner(userId, homeId, cancellationToken);

        if (isOwner)
        {
            logger.LogInformation("[HomeId: {HomeId}] [UserId: {UserId}] User has manage access as owner.", homeId, userId);
            return Result.Success();
        }

        var hasAccess = await queryRepository.HasManageAccessToHome(userId, homeId, cancellationToken);

        if (!hasAccess)
        {
            logger.LogWarning("[HomeId: {HomeId}] [UserId: {UserId}] User has no manage access.", homeId, userId);
            return await MissingRight(userId, homeId, HomeNotFound, cancellationToken);
        }

        logger.LogInformation("[HomeId: {HomeId}] [UserId: {UserId}] User has manage access.", homeId, userId);
        return Result.Success();
    }

    private async Task<Result> MissingRight(Guid userId, Guid homeId, Error notFound, CancellationToken cancellationToken)
    {
        var seesHome = await queryRepository.HasDisplayAccessToHome(userId, homeId, cancellationToken);

        return Result.Failure(seesHome ? AccessDenied : notFound);
    }
}
