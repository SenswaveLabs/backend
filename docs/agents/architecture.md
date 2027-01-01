# Architecture and API

The backend is a modular monolith. The reasons behind the main choices are in the
[decision records](../adr/README.md).

## Directories

| Path | Content |
|------|---------|
| `src/Modules` | Business modules |
| `src/Shared/Senswave.Abstractions` | Base types: `Result`, `Error`, `Entity`, `AccessLevel`, command and query interfaces |
| `src/Shared/Senswave.Infrastructure` | Validation and logging pipeline, messaging, database and telemetry setup |
| `src/Shared/Senswave.Infrastructure.Web` | Endpoints, error responses, health checks |
| `src/Shared/Senswave.Integration` | Messages exchanged between modules |
| `src/Presentation` | Programs that run: API, database migrator, data source worker, statistics worker, seed |
| `test` | Tests, in the same layout |

## Modules

| Module | Responsible for |
|--------|-----------------|
| Users | Accounts, sign-in, legal consents |
| Homes | Homes, rooms, home sharing and invitations |
| DataSources (`src/Modules/DataSource`) | Brokers, subscriptions, MQTT connections |
| Devices | Devices, operations, widgets, dashboards, device sharing |
| Automations | Conditions and results |
| LiveUpdates (`src/Modules/LiveUpdate`) | Sends changes to connected apps with SignalR. It has only an `Api` project |

## How data flows

From a device to the app:

1. The broker connection receives an MQTT message and publishes `MessageReceivedEvent`.
   It ignores a message over `MaximalSizeOfMessageInBytes`. A packet over
   `MaximalSizeOfPacketInBytes` stops the client, without reconnecting. An MQTT 5 client
   also tells the broker this limit, so a correct broker does not send such a packet.
2. DataSources finds the subscription and publishes `MessageReceivedFromDeviceEvent`.
3. Devices turns the payload into a value for each operation that uses the subscription and
   saves it.
4. Devices publishes events, with the processed value. LiveUpdates uses them to notify apps.
   Automations runs the automations whose trigger sees a changed value and whose conditions all
   match, within the run limits ([ADR 0009](../adr/0009-automation-triggers-and-run-limits.md)).
   An automation uses only operations of its own home. This is checked when a trigger, condition or
   result is saved, not at each run.

From the app to a device: a widget or tile action goes to Devices, which validates the value,
builds the payload and sends `PublishMessageToDeviceRequest` to DataSources.

A delete first asks the other modules to remove or unlink what depends on the item, and deletes the item
last ([ADR 0020](../adr/0020-delete-dependents-first.md)). For a home, Automations deletes its automations,
then Devices deletes its devices, and then Homes deletes the home.

See also the [data flow diagram](../flows/DataFlow.drawio).

## How it runs

| Setup | MQTT connections | Messages between modules | Settings |
|-------|------------------|--------------------------|----------|
| Single process, for development | in the API | in memory | `MessageBus__Type=InMemory`, `Modules__DataSource__Brokers__IsCluster=false` |
| API and worker, used in Docker and production | in the worker | RabbitMQ | `MessageBus__Type=RabbitMq`, `Modules__DataSource__Brokers__IsCluster=true` |

Code must work in both setups. The main processing parts should later run in several instances,
so do not add new state that exists only in the memory of one process. PostgreSQL is the only
store; there is no external cache.

Behind Cloudflare, set `RateLimiter__TrustedProxies__0` to the network of the `cloudflared` container,
for example `172.18.0.0/16`. Without it all clients share one rate limit. Behind one plain
reverse proxy, set its network and `RateLimiter__ClientAddressHeader=X-Forwarded-For`; the default is
`CF-Connecting-IP`. Several chained proxies are not supported.

## API contract

- Addresses are `/api/v{version}/{module}/...`, for example `/api/v1/devices/widgets`. The
  version is always in the URL.
- Every request needs a bearer token unless the endpoint is public on purpose.
- A user who has not accepted the current legal documents gets 451 `NoConsents` from every module
  except Users. 403 means only that a user lacks a right.
- Failures use the problem details format with an `errors` list. Each error has a stable `code`,
  which clients may depend on, and a `description`.
- A resource the user cannot access gives 404, the same as a missing one. A user who sees the
  resource but lacks the right for the action gets 403. The access services of the modules decide it,
  and handlers pass their errors on.
- Existing request and response fields are never renamed or removed. Adding a field is fine. A
  breaking change needs a new version of the endpoint next to the old one. [ADR 0008](../adr/0008-typed-automation-configuration.md) and
  [ADR 0016](../adr/0016-forbidden-for-a-missing-right.md) record the exceptions.
- The state of a data source comes from the MQTT worker and can take long. v2 home endpoints never
  wait for it; clients read it from `homes/{homeId}/datasources`. Both return a list of data
  sources, although a home has at most one today.
- Enum values travel as text, for example `"TimeSeriesGraph"`.
- Home and device icon keys are shared with the mobile app. See
  [resource-icon-contract.json](../resource-icon-contract.json) and change both sides together.
- Apps receive live updates from the SignalR hub `/signalr/liveupdates/live`.

Swagger shows the full contract at `/swagger` in the `Development` environment.
