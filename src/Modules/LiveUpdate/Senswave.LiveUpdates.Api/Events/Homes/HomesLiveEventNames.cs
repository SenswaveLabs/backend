namespace Senswave.LiveUpdates.Api.Events.Homes;

/// <summary>
/// Version 1 of the additive Homes SignalR invalidation contract.
/// REST remains the source of truth. Keep names and payload fields backwards compatible.
/// </summary>
public static class HomesLiveEventNames
{
    public const string HomesTopologyUpdate = "homesTopologyUpdate";
    public const string HomeMetadataUpdate = "homeMetadataUpdate";
    public const string HomeRoomsUpdate = "homeRoomsUpdate";
    public const string HomeSharingsUpdate = "homeSharingsUpdate";
    public const string HomeSharingInvitationsUpdate = "homeSharingInvitationsUpdate";
    public const string HomeDataSourceUpdate = "homeDataSourceUpdate";
}
