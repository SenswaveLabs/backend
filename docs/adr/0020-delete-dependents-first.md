# 0020. Remove or unlink what depends on an item before deleting it

- **Status:** Proposed
- **Date:** 2027-01-01
- **Related:** [mobile issue 110](https://github.com/SenswaveLabs/mobile/issues/110),
  [ADR 0001](0001-modular-monolith-with-messages.md),
  [ADR 0010](0010-publish-events-after-the-save.md),
  [ADR 0019](0019-one-id-for-a-data-point.md)

## Context

A delete can leave data in other modules that depends on the deleted item. The API refused such a
delete, so a user had to remove each use by hand first. Modules have separate schemas, have no foreign
keys to each other and talk only through messages. The project has no outbox.

## Decision

Every delete follows the same steps:

1. Check access.
2. Ask the other modules, with request messages, to remove or unlink what depends on the item.
3. Delete the item itself, last.
4. Publish events after the save.

Every step gives the same result when it runs twice. When a step fails, the delete returns an error and
the item still exists, so the user can send the same delete again and it finishes the work.

The deletes of a subscription and of a broker follow this rule now. The deletes of an operation, a
device and a home follow in the next pull requests.

- A subscription delete sends `UnlinkDataPointsRequest` to Devices. The operations that used the data
  point stay without one, and an action on them answers 409 `OperationNotLinked`.
- A broker delete stops the MQTT client, sends `UnlinkDataPointsRequest` to Devices and
  `DetachDataSourceRequest` to Homes, and then deletes the broker.

## Alternatives considered

- **Delete first and publish an event for the other modules.** Without an outbox a lost event leaves
  orphans that nobody can reach.
- **A saga or an outbox.** It adds new tables and processes for a delete that a user can repeat.
- **V2 delete endpoints next to V1.** The backend would keep two behaviours.
  [Mobile issue 168](https://github.com/SenswaveLabs/mobile/issues/168) already decides that the app with
  delete confirmations is released first.

## Consequences

- A user can delete an item that is in use, and can repeat a delete that failed.
- The app with the delete confirmations
  ([mobile issue 168](https://github.com/SenswaveLabs/mobile/issues/168)) must be released before this
  backend change. An older app deletes a used item without a warning.
- When the last step fails, the other modules are already changed and the item still exists. For
  example, an operation is unlinked although its subscription is still there.
- A client can start while its broker is being deleted, and its owner could not stop it afterwards.
  So a broker delete stops the client a second time, and a client start checks that the broker still
  exists.
- Accepted gap: a request can link an operation to a data point between the unlink step and the delete
  of the subscription. A broker delete has the same gap between reading the subscriptions and deleting the
  broker, and there the window is longer. The operation stays linked to a subscription that no longer
  exists. `GET devices/operations/{id}` answers 404 `TopicNotFound` for it, and only a `PATCH` with a new
  `dataPointId` repairs it. After a broker delete the home needs a new data source first.
- Accepted gap: a request can assign the same broker to a home between the detach step and the delete.
  The home then has a data source that no longer exists. While it has devices, it cannot change or remove
  its data source, and only a change in the database repairs it.
- Accepted gap: when a broker delete fails after the client was stopped, the client stays stopped. Its
  session stays open until the next start or a successful delete.
- A new delete with dependents in another module needs a request message that is safe to repeat.
