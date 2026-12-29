using Microsoft.EntityFrameworkCore;
using Senswave.Homes.Domain.Sharings.Entities;
using Senswave.Homes.Domain.Sharings.Repositories;

namespace Senswave.Homes.Infrastructure.Sharings.Repositories;

internal sealed class HomeSharingCommandRepository(
    ILogger<HomeSharingCommandRepository> logger,
    HomesContext context,
    TimeProvider timeProvider) : IHomeSharingCommandRepository
{
    public async Task<Result> CreateHomeSharing(HomeSharing homeSharing, int maxUsersPerHome, CancellationToken cancellationToken)
    {
        using var transaction = await context.Database.BeginTransactionAsync(cancellationToken);

        try
        {
            var currentUserCount = await context.HomeSharings
                .Where(x => x.HomeId == homeSharing.HomeId)
                .CountAsync(cancellationToken);

            if (maxUsersPerHome <= currentUserCount)
            {
                await transaction.RollbackAsync(cancellationToken);
                return Result.Failure(Error.Conflict("TooManyUsersInHome", "Too many users in the home."));
            }

            var invitation = await context.HomeInvitations
                .Where(x => x.HomeId == homeSharing.HomeId)
                .Where(x => x.FriendId == homeSharing.UserId)
                .FirstOrDefaultAsync(cancellationToken);

            if (invitation is not null)
            {
                context.Remove(invitation);
            }

            await context.HomeSharings.AddAsync(homeSharing, cancellationToken);
            await context.SaveChangesAsync(cancellationToken);
            await transaction.CommitAsync(cancellationToken);
            return Result.Success();
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "[HomeSharingId: {HomeSharingId}] Failed to create home sharing.", homeSharing.Id);
            await transaction.RollbackAsync(cancellationToken);
            return Result.Failure(Error.ServerError("TransactionFailed", "Unexpected error occurred. Please try again."));
        }
    }

    public async Task<Result> CreateHomeSharingInvitation(Guid ownerId, HomeSharingInvitation invitation, int maxActiveInvitations, CancellationToken cancellationToken)
    {
        using var transaction = await context.Database.BeginTransactionAsync(cancellationToken);

        try
        {
            // Compared with the application clock, not the database clock, so tests can move time.
            var now = timeProvider.GetUtcNow().UtcDateTime;

            // One statement, because a concurrent request may delete the same expired invitations first
            await context.HomeInvitations
                .Where(x => x.Home!.OwnerId == ownerId && x.ExpirationTimeUtc <= now)
                .ExecuteDeleteAsync(cancellationToken);

            var existingInvitation = await context.HomeInvitations
                .Where(x => x.HomeId == invitation.HomeId && x.FriendId == invitation.FriendId)
                .FirstOrDefaultAsync(cancellationToken);

            if (existingInvitation is not null)
            {
                context.HomeInvitations.Remove(existingInvitation);
            }

            var activeCount = await context.HomeInvitations
                .Where(x => x.Home!.OwnerId == ownerId && x.ExpirationTimeUtc > now)
                .CountAsync(cancellationToken);

            if (activeCount >= maxActiveInvitations)
            {
                await transaction.RollbackAsync(cancellationToken);
                return Result.Failure(Error.Conflict("ActiveInvitationLimitReached", "Owner has reached maximum active invitations limit."));
            }

            await context.HomeInvitations.AddAsync(invitation, cancellationToken);
            await context.SaveChangesAsync(cancellationToken);
            await transaction.CommitAsync(cancellationToken);
            return Result.Success();
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "[InvitationId: {InvitationId}] Failed to create home sharing invitation.", invitation.Id);
            await transaction.RollbackAsync(cancellationToken);
            return Result.Failure(Error.ServerError("TransactionFailed", "Unexpected error occurred. Please try again."));
        }
    }

    public async Task<Result> DeleteSharing(HomeSharing homeSharing, CancellationToken cancellationToken)
    {
        using var transaction = await context.Database.BeginTransactionAsync(cancellationToken);

        try
        {
            context.HomeSharings.Remove(homeSharing);
            await context.SaveChangesAsync(cancellationToken);
            await transaction.CommitAsync(cancellationToken);
            return Result.Success();
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "[HomeSharingId: {HomeSharingId}] Failed to delete home sharing.", homeSharing.Id);
            await transaction.RollbackAsync(cancellationToken);
            return Result.Failure(Error.ServerError("TransactionFailed", "Unexpected error occurred. Please try again."));
        }
    }

    public async Task<Result> DeleteSharingInvitation(HomeSharingInvitation invitationAlreadyExists, CancellationToken cancellationToken)
    {
        using var transaction = await context.Database.BeginTransactionAsync(cancellationToken);

        try
        {
            context.HomeInvitations.Remove(invitationAlreadyExists);
            await context.SaveChangesAsync(cancellationToken);
            await transaction.CommitAsync(cancellationToken);
            return Result.Success();
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "[InvitationId: {InvitationId}] Failed to delete home sharing invitation.", invitationAlreadyExists.Id);
            await transaction.RollbackAsync(cancellationToken);
            return Result.Failure(Error.ServerError("TransactionFailed", "Unexpected error occurred. Please try again."));
        }
    }

    public Task<HomeSharing?> GetHomeSharing(Guid homeSharingId, CancellationToken cancellationToken) => context.HomeSharings
        .Where(x => x.Id == homeSharingId)
        .FirstOrDefaultAsync(cancellationToken);

    public Task<HomeSharing?> GetHomeSharingForUser(Guid homeId, Guid userId, CancellationToken cancellationToken) => context.HomeSharings
        .Where(x => x.HomeId == homeId)
        .Where(x => x.UserId == userId)
        .FirstOrDefaultAsync(cancellationToken);

    public Task<List<HomeSharingInvitation>> GetInvitationsByUser(Guid currentRequestUserId, CancellationToken cancellationToken) => context.HomeInvitations
        .Where(x => x.FriendId == currentRequestUserId)
        .Where(x => x.Home != null)
        .OrderByDescending(x => x.CreatedAtUtc)
        .Include(x => x.Home)
        .ToListAsync(cancellationToken);

}
