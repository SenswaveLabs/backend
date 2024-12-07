using MassTransit;
using Senswave.Homes.Domain.Homes.Services;
using Senswave.Homes.Domain.ShareHomes.Repositories;
using Senswave.Integration.Devices.RemoveDeviceSharings;

namespace Senswave.Homes.Application.ShareHomes.Features.DeleteHomeSharing;

public class DeleteHomeSharingHandler(
    IHomeAccessService accessService,
    IRequestClient<RemoveDeviceSharingsRequest> removeDeviceSharingsClient,
    IHomeSharingCommandRepository repository) : ICommandHandler<DeleteHomeSharingCommand, Guid>
{
    public async Task<Result<Guid>> Handle(DeleteHomeSharingCommand request, CancellationToken cancellationToken)
    {
        var homeSharing = await repository.GetHomeSharing(request.HomeSharingId, cancellationToken);

        if (homeSharing == null)
            return Result<Guid>.Failure(DeleteHomeSharingErrors.HomeSharingNotFound);

        var isOwner = await accessService.IsOwner(request.UserId, homeSharing.HomeId, cancellationToken);

        if (!isOwner)
            return Result<Guid>.Failure(isOwner.Errors);

        var removeSharingsRequest = new RemoveDeviceSharingsRequest
        {
            UserId = homeSharing.UserId,
            HomeReferenceId = homeSharing.HomeId
        };

        var response = await removeDeviceSharingsClient.GetResponse<RemoveDeviceSharingsResponse>(removeSharingsRequest, cancellationToken);

        if (!response.Message.IsSuccess)
            return Result<Guid>.Failure(DeleteHomeSharingErrors.FailedToRemoveSharing);

        var result = await repository.DeleteHomeSharing(homeSharing, cancellationToken);

        if (result.IsFailure)
            return Result<Guid>.Failure(result.Errors);

        return Result<Guid>.Success(homeSharing.Id);
    }
}