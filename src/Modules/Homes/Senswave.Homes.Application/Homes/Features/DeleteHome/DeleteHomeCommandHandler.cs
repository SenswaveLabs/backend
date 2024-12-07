using Senswave.Homes.Domain.Homes.Repositories;
using Senswave.Homes.Domain.Homes.Services;

namespace Senswave.Homes.Application.Homes.Features.DeleteHome;

public class DeleteHomeCommandHandler(
    IHomeAccessService accessService,
    IHomeCommandRepository repository) : ICommandHandler<DeleteHomeCommand>
{
    public async Task<Result> Handle(DeleteHomeCommand request, CancellationToken cancellationToken)
    {
        var isOwner = await accessService.IsOwner(request.UserId, request.HomeId, cancellationToken);

        if (!isOwner)
            return Result.Failure(isOwner.Errors);

        var result = await repository.RemoveHome(request.HomeId, cancellationToken);

        if (result.IsFailure)
            return Result.Failure(result.Errors);

        return Result.Success();
    }
}