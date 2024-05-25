using Senswave.Users.Domain.Enums;
using Senswave.Users.Domain.Repositories;

namespace Senswave.Users.Application.Features.PatchSettings;

internal sealed class PatchSettingsCommandHandler(
    IQueryUserRepository queryRepository, 
    ICommandUserRepository commandRepository) 
    : ICommandHandler<PatchSettingsCommand>
{
    public async Task<IResult> Handle(PatchSettingsCommand request, CancellationToken cancellationToken)
    {
        var user = await queryRepository.GetUser(request.UserId, cancellationToken);

        if (user is null)
        {
            return Result.Failure([PatchSettingsError.UserNotFound]);
        }

        if (request.Language != Language.Empty)
            user.Language = request.Language;

        if (request.Theme != Theme.Empty)
            user.Theme = request.Theme;

        await commandRepository.UpdateAndSaveUser(user, cancellationToken);

        return Result.Success();
    }
}
