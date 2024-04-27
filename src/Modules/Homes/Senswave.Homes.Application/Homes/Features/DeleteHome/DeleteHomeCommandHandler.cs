using Senswave.Homes.Domain.Homes.Repositories;

namespace Senswave.Homes.Application.Homes.Features.DeleteHome;

public class DeleteHomeCommandHandler(
    IHomeRepository repository,
    ILogger<DeleteHomeCommandHandler> logger) : ICommandHandler<DeleteHomeCommand>
{
    public async Task<IResult> Handle(DeleteHomeCommand request, CancellationToken cancellationToken)
    {
        var home = await repository.GetHome(request.UserId, request.HomeId, cancellationToken);
            
        if (home == null)
        {
            return Result.Failure([DeleteHomeErrors.HomeNotFound]);
        }

        await repository.RemoveHomeAndSave(home, cancellationToken);
        logger.LogInformation("Home with id = {homeId} deleted from database", home.Id);

        return Result.Success();
    }
}