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
| `src/Presentation` | Programs that run: API, data source worker, seed |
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
2. DataSources finds the subscription and publishes `MessageReceivedFromDeviceEvent`.
3. Devices turns the payload into a value for each operation that uses the subscription and
   saves it.
4. Devices publishes events. LiveUpdates uses them to notify apps, Automations to check
   conditions.

From the app to a device: a widget or tile action goes to Devices, which validates the value,
builds the payload and sends `PublishMessageToDeviceRequest` to DataSources.

See also the [data flow diagram](../flows/DataFlow.drawio).

## How deletes work

Data that belongs together is often kept in several modules. A delete must not leave a broken
reference in another module. See [ADR 0008](../adr/0008-clean-up-references-on-delete.md).

- **Children are deleted first, with requests.** The parent sends a request to each module that
  holds its children, waits for success and only then deletes itself. If one fails, the API returns
  500 and the parent stays. Each step can run again. Example: deleting a home sends
  `HomeAutomationsRemoveRequest`, then `HomeDevicesRemoveRequest`, then deletes the home.
- **Other references are unlinked with events, after the commit.** Examples:
  `OperationsDeletedEvent` (Automations disables the automation and asks for a review),
  `SubscriptionsDeletedEvent` (Devices unlinks the operations) and `DataSourceDeletedEvent` (Homes
  detaches the broker). For a short time the reference is still broken, so code that reads it must
  handle a missing item instead of failing.
- **Data references** in Devices stay when an operation is deleted. They are removed only with their
  subscription or their device. Subscriptions in DataSources are never removed by a device or home
  delete.
- **A delete that removes more than before is a V2 endpoint.** V1 keeps its conflict errors until no
  supported app version calls it.

## How it runs

| Setup | MQTT connections | Messages between modules | Settings |
|-------|------------------|--------------------------|----------|
| Single process, for development | in the API | in memory | `MessageBus__Type=InMemory`, `Modules__DataSource__Brokers__IsCluster=false` |
| API and worker, used in Docker and production | in the worker | RabbitMQ | `MessageBus__Type=RabbitMq`, `Modules__DataSource__Brokers__IsCluster=true` |

Code must work in both setups. The main processing parts should later run in several instances,
so do not add new state that exists only in the memory of one process. PostgreSQL is the only
store; there is no external cache.

## API contract

- Addresses are `/api/v{version}/{module}/...`, for example `/api/v1/devices/widgets`. The
  version is always in the URL.
- Every request needs a bearer token unless the endpoint is public on purpose.
- A user who has not accepted the current legal documents gets 403 from every module except
  Users.
- Failures use the problem details format with an `errors` list. Each error has a stable `code`,
  which clients may depend on, and a `description`.
- A resource the user cannot access gives 404, the same as a missing one.
- Existing request and response fields are never renamed or removed. Adding a field is fine. A
  breaking change needs a new version of the endpoint next to the old one.
- Enum values travel as text, for example `"TimeSeriesGraph"`.
- Home and device icon keys are shared with the mobile app. See
  [resource-icon-contract.json](../resource-icon-contract.json) and change both sides together.
- Apps receive live updates from the SignalR hub `/signalr/liveupdates/live`.

Swagger shows the full contract at `/swagger` in the `Development` environment.
