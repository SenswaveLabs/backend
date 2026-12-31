# 0019. Use the subscription ID as the only ID of a data point

- **Status:** Proposed
- **Date:** 2026-12-30
- **Related:** [issue 9](https://github.com/SenswaveLabs/backend/issues/9),
  [ADR 0001](0001-modular-monolith-with-messages.md)

## Context

A data point is a subscription of a broker: one MQTT topic that operations read and write. DataSources
stores the topic. Devices stored a row in `DataReferences` with an ID of its own next to the subscription ID,
so one thing had two IDs and several names. Two devices must not use the same data point, because
a message of one device would change the values of the other one.

## Decision

Devices owns the link between a device and a data point, in the `DataPoints` table. The database enforces
the rules, not the code.

- `DataPoint.Id` is the subscription ID. The API, the database and the messages use this one ID.
  `dataPointId` always means the subscription, and `dataSourceId` always means the broker.
- The primary key of `DataPoints` guarantees that one data point belongs to one device. Several operations
  of that device can use it.
- The foreign key of `Operations` has two columns, `DataPointId` and `DeviceId`. So an operation can use only
  a data point of its own device, and another device cannot take a data point that an operation uses.
- A row without a device is a data point that was created, but that no operation has used yet. A row can also
  stay after its last operation is gone. Both are free, and any device can take them.
- Deleting a device deletes its rows in `DataPoints`.
- An operation without a data point is valid. The database sets `Operation.DataPointId` to null when the
  data point is deleted, and the operation keeps its name, history and widgets.

## Alternatives considered

- **A local ID next to the subscription ID.** Two IDs for one thing caused the confusion, and every query
  needed a join to translate them.
- **Keep the link in Homes.** Homes would need new messages to unlink operations and to check which device
  uses a data point. That data is in Devices.

## Consequences

- Reading the topic of an operation or sending a message to a device needs no join.
- There is no foreign key to DataSources, because each module has its own schema. DataSources must ask
  Devices before it deletes a subscription, as it does with `SubscriptionUsageRequest`.
- The code sets the ID of a new `DataPoint`. The database never generates it.
- EF Core cannot set only one column of a foreign key to null, so a migration creates this key with SQL. The
  model in `DevicesContext` knows only `DataPointId`.
- Unused rows stay in `DataPoints` until [issue 359](https://github.com/SenswaveLabs/backend/issues/359) adds
  a cleanup.
- `PATCH devices/operations/{id}` takes `dataPointId`. The old name `dataReferenceId` is removed: an app that
  still sends it gets 204, but its data point does not change.
- The error codes `DataSourceReferenceAlreadyInUse` and `DataSourceReferenceNotFound` keep their names for old
  app versions.
- The previous version of the API does not work on the migrated database, and the message between Devices and
  DataSources that sends a value to a device has a renamed field. All API instances must be updated together,
  right after the migrator ends ([ADR 0018](0018-migrate-a-copy-of-the-database.md)).
