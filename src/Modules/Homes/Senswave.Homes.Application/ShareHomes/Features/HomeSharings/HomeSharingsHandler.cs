using MassTransit;
using MassTransit.Initializers;
using Senswave.Homes.Domain.Homes.Services;
using Senswave.Homes.Domain.ShareHomes.Repositories;
using Senswave.Integration.User;

namespace Senswave.Homes.Application.ShareHomes.Features.HomeSharings;

public class HomeSharingsHandler(
    IHomeAccessService accessService,
    IHomeSharingQueryRepository sharingRepository,
    IRequestClient<EmailRequest> userClient) : IQueryHandler<HomeSharingsQuery, IList<HomeSharingsModel>>
{
    public async Task<Result<IList<HomeSharingsModel>>> Handle(HomeSharingsQuery request, CancellationToken cancellationToken)
    {
        var isOwner = await accessService.IsOwner(request.UserId, request.HomeId, cancellationToken);

        if (!isOwner)
            return Result<IList<HomeSharingsModel>>.Failure(isOwner.Errors);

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

        var homeSharingDtos = new List<HomeSharingsModel>();

        foreach (var homeSharing in sharingUsers)
        {
            var email = "Unknown";

            if (idToEmails.ContainsKey(homeSharing.UserId))
                email = idToEmails[homeSharing.UserId];

            homeSharingDtos.Add(new HomeSharingsModel
            {
                SharingId = homeSharing.Id,
                SharingType = homeSharing.SharingType,
                FriendEmail = email
            });
        }

        return Result<IList<HomeSharingsModel>>.Success(homeSharingDtos);
    }
}