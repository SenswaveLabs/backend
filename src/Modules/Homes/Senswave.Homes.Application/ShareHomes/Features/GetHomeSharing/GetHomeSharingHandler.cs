using MassTransit;
using MassTransit.Initializers;
using Senswave.Homes.Domain.Homes.Services;
using Senswave.Homes.Domain.ShareHomes.Extensions;
using Senswave.Homes.Domain.ShareHomes.Repositories;
using Senswave.Integration.User;

namespace Senswave.Homes.Application.ShareHomes.Features.GetHomeSharing;

public class GetHomeSharingHandler(
    IHomeAccessService accessService,
    IHomeSharingQueryRepository sharingRepository,
    IRequestClient<EmailRequest> userClient) : IQueryHandler<GetHomeSharingQuery, IList<HomeSharingDto>>
{
    public async Task<Result<IList<HomeSharingDto>>> Handle(GetHomeSharingQuery request, CancellationToken cancellationToken)
    {
        var isOwner = await accessService.IsOwner(request.UserId, request.HomeId, cancellationToken);

        if (!isOwner)
            return Result<IList<HomeSharingDto>>.Failure(isOwner.Errors);

        var sharingUsers = await sharingRepository.GetSharingUsers(request.HomeId, cancellationToken);

        var ids = sharingUsers
            .Select(x => x.UserId)
            .ToList();

        var emailRequests = new EmailRequest
        {
            UserIds = ids
        };

        var response = await userClient.GetResponse<EmailResponse>(emailRequests, cancellationToken);

        var idToEmails = response.Message.UserEmails;

        var homeSharingDtos = new List<HomeSharingDto>();

        foreach (var homeSharing in sharingUsers)
        {
            homeSharingDtos.Add(new HomeSharingDto
            {
                SharingId = homeSharing.Id,
                SharingType = homeSharing.SharingType.FromHomeSharingType(),
                FriendEmail = idToEmails[homeSharing.UserId]
            });
        }

        return Result<IList<HomeSharingDto>>.Success(homeSharingDtos);
    }
}