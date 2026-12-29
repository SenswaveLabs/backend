using Senswave.Abstractions.Access;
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
            logger.LogInformation("[Home: {HomeId}] User {UserId} is the owner.", homeId, userId);
            return Result.Success();
        }

        logger.LogWarning("[Home: {HomeId}] User {UserId} is not the owner.", homeId, userId);
        return await MissingRight(userId, homeId, notFound, cancellationToken);
    }

    public async Task<Result> CanDisplay(Guid userId, Guid homeId, CancellationToken cancellationToken)
    {
        var isOwner = await queryRepository.IsHomeOwner(userId, homeId, cancellationToken);

        if (isOwner)
        {
            logger.LogInformation("[Home: {HomeId}] User {UserId} has display access as owner.", homeId, userId);
            return Result.Success();
        }

        var hasAccess = await queryRepository.HasDisplayAccessToHome(userId, homeId, cancellationToken);

        if (!hasAccess)
        {
            logger.LogWarning("[Home: {HomeId}] User {UserId} has no display access.", homeId, userId);
            return Result.Failure(HomeNotFound);
        }

        logger.LogInformation("[Home: {HomeId}] User {UserId} has display access.", homeId, userId);
        return Result.Success();
    }

    public async Task<Result> CanManage(Guid userId, Guid homeId, CancellationToken cancellationToken)
    {
        var isOwner = await queryRepository.IsHomeOwner(userId, homeId, cancellationToken);

        if (isOwner)
        {
            logger.LogInformation("[Home: {HomeId}] User {UserId} has manage access as owner.", homeId, userId);
            return Result.Success();
        }

        var hasAccess = await queryRepository.HasManageAccessToHome(userId, homeId, cancellationToken);

        if (!hasAccess)
        {
            logger.LogWarning("[Home: {HomeId}] User {UserId} has no manage access.", homeId, userId);
            return await MissingRight(userId, homeId, HomeNotFound, cancellationToken);
        }

        logger.LogInformation("[Home: {HomeId}] User {UserId} has manage access.", homeId, userId);
        return Result.Success();
    }

    public async Task<AccessLevel> GetAccessLevel(Guid userId, Guid homeId, CancellationToken cancellationToken)
    {
        if (await queryRepository.IsHomeOwner(userId, homeId, cancellationToken))
            return AccessLevel.Owner;

        if (await queryRepository.HasManageAccessToHome(userId, homeId, cancellationToken))
            return AccessLevel.Manage;

        if (await queryRepository.HasDisplayAccessToHome(userId, homeId, cancellationToken))
            return AccessLevel.Display;

        logger.LogWarning("[Home: {HomeId}] User {UserId} has no access.", homeId, userId);
        return AccessLevel.None;
    }

    private async Task<Result> MissingRight(Guid userId, Guid homeId, Error notFound, CancellationToken cancellationToken)
    {
        var seesHome = await queryRepository.HasDisplayAccessToHome(userId, homeId, cancellationToken);

        return Result.Failure(seesHome ? AccessDenied : notFound);
    }
}
