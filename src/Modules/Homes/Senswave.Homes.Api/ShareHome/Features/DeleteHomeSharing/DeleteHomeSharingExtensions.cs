using Senswave.Homes.Application.ShareHomes.Features.DeleteHomeSharing;

namespace Senswave.Homes.Api.ShareHome.Features.DeleteHomeSharing;

internal static class DeleteHomeSharingExtensions
{
    internal static DeleteHomeSharingCommand ToDeleteHomeSharingCommand(this Guid sharingId, Guid userId) => new()
    {
        HomeSharingId = sharingId,
        UserId = userId
    };
}
