using MassTransit;
using Senswave.Integration.Automations.Remove;
using Senswave.Integration.DataSource.Remove;
using Senswave.Integration.Devices.Remove;
using Senswave.Integration.Homes.Remove;
using Senswave.Integration.Shared;
using Senswave.Users.Domain.Entity;
using Senswave.Users.Domain.Enums;
using Senswave.Users.Domain.Repositories;
using System.Security.Cryptography;
using System.Text;

namespace Senswave.Users.Application.Users.DeleteAccount;

internal sealed class DeleteAccountHandler(
    IRequestClient<AutomationsRemoveRequest> automationsRemoveClient,
    IRequestClient<DataSourcesRemoveRequest> dataSourcesRemoveClient,
    IRequestClient<HomesRemoveRequest> homesRemoveClient,
    IRequestClient<DevicesRemoveRequest> devicesRemoveClient,
    ICommandUserRepository repository,
    ILogger<DeleteAccountHandler> logger) : ICommandHandler<DeleteAccountCommand>
{
    public async Task<Result> Handle(DeleteAccountCommand request, CancellationToken cancellationToken)
    {
        var user = await repository.GetUser(request.UserId, cancellationToken);

        if (user is null)
        {
            logger.LogError("[User: {userId}] User not found for account deletion.", request.UserId);
            return Result.Failure(Error.NotFound("UserNotFound", "The user account to be deleted was not found."));
        }

        var userRemoveRequst = new BaseInternalUserRequest
        {
            UserId = request.UserId
        };

        var automationRemoveTask = automationsRemoveClient.GetResponse<AutomationsRemoveResponse>(
            (userRemoveRequst as AutomationsRemoveRequest)!, cancellationToken);


        // TODO: Removal from all modules ?

        logger.LogInformation("[User: {userId}] User data removed.", request.UserId);

        var salt = RandomNumberGenerator.GetBytes(16);

        var hash = Rfc2898DeriveBytes.Pbkdf2(
            Encoding.UTF8.GetBytes(user.Email!),
            salt,
            200_000,
            HashAlgorithmName.SHA512,
            32
        );

        var userForRemoval = new RemovedUser
        {
            UserId = user.Id,
            Reason = request.Reason,
            Salt = Convert.ToHexString(salt),
            HashedEmail = Convert.ToHexString(hash),
            TemporaryEmail = user.Email!,
            Status = UserRemovalStatus.UserDataRemoved
        };

        var result = await repository.RemoveUser(user, userForRemoval, cancellationToken);

        if (result.IsFailure)
        {
            logger.LogError("[User: {userId}] Failed to delete user account. Errors: {Errors}", 
                request.UserId, result.Errors.FirstOrDefault()?.Description);

            return Result.Failure(Error.ServerError("UserDeletionFailed", "An error occurred while deleting the user account."));
        }

        logger.LogInformation("[User: {userId}] User account deleted successfully.", request.UserId);

        return Result.Success();
    }
}
