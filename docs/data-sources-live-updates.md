# Data Sources live updates v1

The authenticated SignalR hub is available at `signalr/liveupdates/live`. Every
connection automatically observes Data Sources owned by its authenticated user.
Calling `Initialize(homeId)` additionally observes the Data Source assigned to
that Home, subject to Home access checks.

All notifications use the existing client method `Update(updateType, data)`:

| `updateType` | Payload |
| --- | --- |
| `dataSourcesTopologyUpdate` | `{ eventId, dataSourceId, change, occurredAtUtc }` |
| `dataSourceMetadataUpdate` | `{ eventId, dataSourceId, occurredAtUtc }` |
| `dataSourceSubscriptionsUpdate` | `{ eventId, dataSourceId, subscriptionId?, change, occurredAtUtc }` |
| `dataSourceStateUpdate` | `{ eventId, dataSourceId, state, occurredAtUtc }` |
| `dataSourceSessionsUpdate` | `{ eventId, dataSourceId, sessionId, change, occurredAtUtc }` |

Topology changes are `Created` or `Deleted`. Subscription changes are
`Created`, `Deleted`, or `Reset`. Runtime state is one of `NotStarted`,
`Working`, `Restarting`, or `Stopped`. Session changes are `Created`,
`Updated`, `Finished`, or `Deleted`.

Notifications are invalidations: clients must refresh the corresponding REST
resource and use `eventId` to ignore duplicate deliveries. SignalR does not
replay missed events, so clients must refresh relevant REST state after a
reconnect. Payloads intentionally contain no MQTT server or credential data.

The v1 deployment supports one API instance with any number of client
connections. Multiple API replicas require a SignalR backplane or per-instance
RabbitMQ fan-out before being enabled.

## Backend changes

The backend publishes `dataSourceStateUpdate` for the observable MQTT client
state transitions:

- successful client start (`Working`) and a start failure (`NotStarted`);
- explicit stop and terminal MQTT disconnection (`Stopped`);
- reconnect/restart start (`Restarting`) and successful reconnect (`Working`);
- terminal failure of an explicit restart (`Stopped`);
- unexpected MQTT disconnects, including their reconnect lifecycle.

The backend also publishes `dataSourceSessionsUpdate` after a session-list
mutation has committed:

- creating a session sends `Created`;
- finishing one or more sessions sends `Finished` for every affected session;
- any future visible session metadata update must send `Updated`;
- any future deletion must send `Deleted`.

The notifications are sent to both the Data Source group and its owner group.
Consequently, the owner receives them without calling `Initialize`, while a
user with access through a shared Home receives them after `Initialize(homeId)`.
A user may receive the same logical event through both groups; the `eventId`
is identical in both deliveries.

The database mutation is committed before its session invalidation is sent.
The current shared message publisher is not a durable transactional outbox,
so a durable outbox is still required to fully eliminate the narrow process
failure window between commit and message publication.

## Frontend and mobile checklist

After the backend version containing `dataSourceSessionsUpdate` is deployed:

1. Remove `refreshInterval: 5000` from both Data Source client-state and
   session-list queries.
2. Subscribe to the existing SignalR `Update(updateType, data)` client method.
3. For `dataSourceStateUpdate`, invalidate the REST query for
   `GET /v1/datasources/brokers/{dataSourceId}/clients`.
4. For `dataSourceSessionsUpdate`, invalidate every cached paginated
   `GET /v1/datasources/brokers/{dataSourceId}/sessions` query key for that
   Data Source. Do not use the hub payload as a replacement session model.
5. Deduplicate received invalidations by `eventId` across both update types.
   Keep a bounded, expiring set of recently processed IDs because owner and
   Data Source group delivery can produce duplicates.
6. On SignalR `onreconnected`, call `Initialize(homeId)` again (when a Home is
   selected) and refetch the active Data Source client and session REST
   resources. The hub does not replay missed messages.
7. Refresh the same active resources when an app returns to the foreground or
   a browser regains focus if immediate resume freshness is a product
   requirement. A suspended client can otherwise remain connected without
   receiving a timely transport-level disconnect.

Do not send or expect connection settings, credentials, session models, or
session-log content through these invalidation events. REST remains the source
of truth. New session log lines intentionally do not trigger
`dataSourceSessionsUpdate`; a future live session-log view needs a separate
log-specific invalidation event.
