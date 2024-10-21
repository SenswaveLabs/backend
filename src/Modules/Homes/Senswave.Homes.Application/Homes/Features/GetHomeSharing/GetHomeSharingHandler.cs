using MassTransit;
using MassTransit.Initializers;
using Senswave.Homes.Domain.Homes.Entities.Sharing;
using Senswave.Homes.Domain.Homes.Repositories;
using Senswave.Integration.User;

namespace Senswave.Homes.Application.Homes.Features.GetHomeSharing;

public class GetHomeSharingHandler(
    IHomeRepository homeRepository,
    IHomeSharingRepository sharingRepository,
    IRequestClient<EmailRequest> userClient)
    : IQueryHandler<GetHomeSharingQuery, IList<HomeSharingDto>>
{
    public async Task<IResult<IList<HomeSharingDto>>> Handle(GetHomeSharingQuery request, CancellationToken cancellationToken)
    {
        // Does user has access to home
        var home = await homeRepository.GetHome(request.UserId, request.HomeId, cancellationToken);

        if (home == null)
            return Result<IList<HomeSharingDto>>.Failure([GetHomeSharingErrors.HomeNotFound]);

        var sharingUsers = await 
            sharingRepository.GetSharingUsers(request.HomeId, cancellationToken);

        var ids = sharingUsers
            .Select(x => x.UserId)
            .ToList();

        var response = await userClient.GetResponse<EmailResponse>(new EmailRequest
        {
            UserIds = ids
        }, cancellationToken);

        var idToEmails = response.Message.UserEmails;
        
        var homeSharingDtos = new List<HomeSharingDto>();

        foreach (var homeSharing in sharingUsers)
        {
            homeSharingDtos.Add(new HomeSharingDto
            {
                SharingId = homeSharing.Id,
                SharingType = homeSharing.SharingType.ToString(),
                FriendEmail = idToEmails[homeSharing.UserId]
            });
        }

        return Result<IList<HomeSharingDto>>.Success(homeSharingDtos);
    }
}