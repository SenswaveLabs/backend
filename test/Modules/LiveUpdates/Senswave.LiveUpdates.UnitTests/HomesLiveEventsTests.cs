using System.Text.Json;
using Senswave.LiveUpdates.Api.Events;
using Senswave.LiveUpdates.Api.Events.Homes;

namespace Senswave.LiveUpdates.UnitTests;

[Trait("Collection", "UnitTests")]
public class HomesLiveEventsTests
{
    [Fact]
    public void EventNames_AreStableAndPayloadsContainOnlyPublicCamelCaseFields()
    {
        Assert.Equal("homesTopologyUpdate", HomesLiveEventNames.HomesTopologyUpdate);
        Assert.Equal("homeMetadataUpdate", HomesLiveEventNames.HomeMetadataUpdate);
        Assert.Equal("homeRoomsUpdate", HomesLiveEventNames.HomeRoomsUpdate);
        Assert.Equal("homeSharingsUpdate", HomesLiveEventNames.HomeSharingsUpdate);
        Assert.Equal("homeSharingInvitationsUpdate", HomesLiveEventNames.HomeSharingInvitationsUpdate);
        Assert.Equal("homeDataSourceUpdate", HomesLiveEventNames.HomeDataSourceUpdate);

        var eventId = Guid.NewGuid();
        var homeId = Guid.NewGuid();
        var resourceId = Guid.NewGuid();
        var occurredAtUtc = DateTime.UtcNow;

        AssertPayload(new HomesTopologyUpdatedLiveEvent(eventId, homeId, "Created", occurredAtUtc),
            "eventId", "homeId", "change", "occurredAtUtc");
        AssertPayload(new HomeMetadataUpdatedLiveEvent(eventId, homeId, occurredAtUtc),
            "eventId", "homeId", "occurredAtUtc");
        AssertPayload(new HomeRoomsUpdatedLiveEvent(eventId, homeId, resourceId, "Updated", occurredAtUtc),
            "eventId", "homeId", "roomId", "change", "occurredAtUtc");
        AssertPayload(new HomeSharingsUpdatedLiveEvent(eventId, homeId, resourceId, "Deleted", occurredAtUtc),
            "eventId", "homeId", "sharingId", "change", "occurredAtUtc");
        AssertPayload(new HomeSharingInvitationsUpdatedLiveEvent(eventId, homeId, resourceId, "Created", occurredAtUtc),
            "eventId", "homeId", "invitationId", "change", "occurredAtUtc");
        AssertPayload(new HomeDataSourceUpdatedLiveEvent(eventId, homeId, null, "Deleted", occurredAtUtc),
            "eventId", "homeId", "dataSourceId", "change", "occurredAtUtc");
    }

    private static void AssertPayload<T>(T payload, params string[] expectedProperties)
    {
        using var document = JsonDocument.Parse(JsonSerializer.Serialize(payload, LiveEventSerialization.Options));
        var actual = document.RootElement.EnumerateObject().Select(property => property.Name).ToArray();
        Assert.Equal(expectedProperties, actual);

        var serialized = document.RootElement.GetRawText();
        foreach (var forbidden in new[] { "targetUserIds", "ownerId", "userId", "email", "password", "permission", "group" })
            Assert.DoesNotContain(forbidden, serialized, StringComparison.OrdinalIgnoreCase);
    }
}
