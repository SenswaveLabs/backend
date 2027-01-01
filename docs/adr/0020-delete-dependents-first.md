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

The deletes of a subscription, a broker, an operation, a device, a home and the data source of a home
follow this rule.

- A subscription delete sends `UnlinkDataPointsRequest` to Devices. The operations that used the data
  point stay without one, and an action on them answers 409 `OperationNotLinked`.
- A broker delete stops the MQTT client, sends `UnlinkDataPointsRequest` to Devices and
  `DetachDataSourceRequest` to Homes, and then deletes the broker.
- Removing or replacing the data source of a home sends `DeleteAllSubscribtionsRequest` to DataSources.
  DataSources sends `UnlinkDataPointsRequest` to Devices and then deletes the subscriptions of the broker.
  Then Homes saves the change. The broker and its running client stay, and the client unsubscribes from
  the topics. The devices of the home stay too.
- An operation delete sends `RemoveOperationsFromAutomationsRequest` to Automations. The automations that
  used the operation lose those parts, are disabled and ask for a review. Then Devices deletes the
  operation with its history, its widgets and their positions on dashboards. A tile or presence that used
  the operation goes back to default. An automation that lost its last trigger or its last result cannot be
  enabled until it has a new one: the API answers 409 `AutomationIncomplete`.
- A device delete sends the same request with all operations of the device. Then it deletes the device, and
  the foreign keys in the database delete everything that the device owns. A new table that belongs to a
  device needs a key that cascades. The subscriptions stay on the broker.
- A home delete sends `RemoveHomeAutomationsRequest` to Automations and then `RemoveHomeDevicesRequest` to
  Devices. Automations deletes the automations of the home. Devices deletes the devices one by one, so a
  delete that runs out of time has already done a part of the work. Then Homes deletes the home with its
  rooms, sharings and invitations. The broker and its subscriptions stay, and another home can use the
  broker. Apps get only the events of the home, because these already end all live updates of its devices.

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
  example, an operation is unlinked although its subscription is still there, or an automation is
  disabled although its operation is still there. A home can lose its automations and some of its devices
  and still exist. Apps then get no event for these devices and see the change when they load the home
  again.
- A client can start while its broker is being deleted, and its owner could not stop it afterwards.
  So a broker delete stops the client a second time, and a client start checks that the broker still
  exists.
- Accepted gap: a request can link an operation to a data point between the unlink step and the delete
  of the subscription. A broker delete has the same gap between reading the subscriptions and deleting the
  broker, and there the window is longer. The operation stays linked to a subscription that no longer
  exists. `GET devices/operations/{id}` answers 404 `TopicNotFound` for it, and only a `PATCH` with a new
  `dataPointId` repairs it. After a broker delete the home needs a new data source first. Removing or
  replacing the data source of a home has the same gap.
- Accepted gap: a request can assign the same broker to a home between the detach step and the delete.
  The home then has a data source that no longer exists. The owner removes or replaces it.
- Accepted gap: when a broker delete fails after the client was stopped, the client stays stopped. Its
  session stays open until the next start or a successful delete.
- Accepted gap: a request can add a trigger, condition, result or automation while its operation or its
  device is being deleted. That part stays linked to an operation that no longer exists. Its name is
  empty, a condition without a value stops the run, and the trigger never fires. The user removes that
  part by hand.
- Accepted gap: a dashboard or device edit that runs during an operation or widget delete does not take the
  lock of the device. It can write a removed position or an extra tile reading back, lose its own
  dashboard change, or answer 500. The user removes the position or sets the tile again, or repeats the
  request.
- Accepted gap: a request can create an automation or a device while its home is being deleted, after the
  step that deletes the automations or the devices. It stays in the database without a home, and nobody can
  reach it. Only a change in the database removes it: delete the rows of `HomeReferences` in both modules
  whose home no longer exists.
- Accepted gap: a home delete does not change automations of other homes that use its operations. Only
  automations saved before [backend#340](https://github.com/SenswaveLabs/backend/pull/340) can do that.
  Such an automation stays enabled and asks for no review, and a condition on a deleted operation stops
  its runs.
- Accepted gap: two deletes that run at the same time can end in a deadlock: a device or home delete with a
  delete of a subscription or broker that it uses, or a home delete with an operation or device delete in
  that home, because both lock several automations. The database then stops one of them, and it answers
  500. No device is half deleted, and the same delete works when it is sent again.
- A new delete with dependents in another module needs a request message that is safe to repeat.
