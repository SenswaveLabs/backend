# Devices live updates

Devices live updates are invalidation signals. REST responses remain the source of truth; a SignalR payload only identifies the resource that a client should fetch again. The payload must not be used as a replacement for a REST response.

The hub route remains `signalr/liveupdates/live`. Clients receive the `Update(updateType, data)` method.

## Contract

| `updateType` | `data` |
| --- | --- |
| `devicesTopologyUpdate` | `{ eventId, homeId, deviceId, change, occurredAtUtc }` |
| `deviceMetadataUpdate` | `{ eventId, deviceId, occurredAtUtc }` |
| `deviceOperationsConfigurationUpdate` | `{ eventId, deviceId, operationId?, change, occurredAtUtc }` |
| `deviceWidgetsConfigurationUpdate` | `{ eventId, deviceId, widgetId?, change, occurredAtUtc }` |
| `deviceDashboardsConfigurationUpdate` | `{ eventId, deviceId, dashboardId?, change, occurredAtUtc }` |
| `devicePermissionsUpdate` | `{ eventId, deviceId, occurredAtUtc }` |

`change` is one of `Created`, `Updated`, or `Deleted`. Properties are serialized in camel case. Routing metadata such as user identifiers, recipient lists, connection identifiers, and SignalR group names is internal and is never included in `data`.

The runtime events `deviceTileActionUpdate`, `devicePresenceUpdate`, and `widgetsActionUpdate`, as well as `homeAccessRevoked`, are unchanged.

## Routing

- Topology invalidations are sent to connections currently initialized for the affected Home. Before delivery, the server adds or removes the affected Device group for those connections.
- Metadata, Operations, Widgets, and Dashboards invalidations are sent to `senswave-devices-{deviceId}`.
- Permissions invalidations are sent to the private groups of both the actor and the affected user. Identical groups are de-duplicated.

The `DevicePermissionsChangedEvent` intentionally carries no create/update distinction for sharing upserts because the repository does not expose that distinction.

## Client behavior

Clients should de-duplicate received invalidations by `eventId` for the lifetime of their local cache and fetch the indicated REST resource after each new event. Delivery and ordering are not guaranteed. After reconnecting, a client must reinitialize its active Home subscription and refetch the relevant REST state rather than relying on missed-event replay.

The active subscription registry is currently instance-local. This is compatible with the current single API instance; horizontal scaling requires a shared registry or SignalR backplane before relying on cross-instance delivery.
