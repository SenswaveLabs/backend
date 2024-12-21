using Senswave.Users.Domain.Enums;
using Senswave.Users.Domain.Repositories;

namespace Senswave.Users.Application.Features.PatchSettings;

internal sealed class PatchSettingsCommandHandler( 
    ICommandUserRepository repository,
    ILogger<PatchSettingsCommandHandler> logger) : ICommandHandler<PatchSettingsCommand>
{
    public async Task<Result> Handle(PatchSettingsCommand request, CancellationToken cancellationToken)
    {
        var user = await repository.GetUser(request.UserId, cancellationToken);

        if (user is null)
        {
            logger.LogError("[User: {userId}] User not found", request.UserId);
            return Result.Failure([PatchSettingsError.UserNotFound]);
        }

        if (request.Language != Language.Empty)
            user.Language = request.Language;

        if (request.Theme != Theme.Empty)
            user.Theme = request.Theme;

        var updateResult = await repository.UpdateAndSaveUser(user, cancellationToken);

        if (!updateResult)
        {
            logger.LogError("[User: {userId}] Failed to update user settings", request.UserId);
            return Result.Failure(updateResult.Errors);
        }

        return Result.Success();
    }
}
