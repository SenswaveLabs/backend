# 0017. Load operation values on purpose and limit their history

- **Status:** Proposed
- **Date:** 2026-12-29
- **Related:** [issue 90](https://github.com/SenswaveLabs/backend/issues/90),
  [pull request 351](https://github.com/SenswaveLabs/backend/pull/351)

## Context

`OperationValue` was an owned type, so EF loaded the whole history with every operation. Queries with
several operations multiplied the histories and timed out in production. Only a graph needs history; tiles,
presence, widgets and automations need the last value. Each save also deleted old values, and only the
newest 100 were kept, which is too few for a graph.

## Decision

`OperationValue` is an entity of its own. A repository fills `Operation.Values` with the last value, which it
reads with `SelectLastValues`. Saving a value only inserts it.

`OperationValueCleanupWorker` runs in the API once a day, at midnight UTC. For each operation it removes:

- the values over `MaxValuesPerOperation` (10,000);
- the values older than `RetentionDays` (30), except the newest `MinValuesPerOperation` (500).

The settings are in `Modules:Devices:ValueHistory`.

## Alternatives considered

- **Store the last value on `Operation`.** Reading it with the index takes about 2 ms, and every save would
  lock the operation row.
- **Load the last value with a filtered `Include`.** EF translates it to `ROW_NUMBER()`, which reads the
  history of every operation.
- **Limit only by time.** A device that sends often could fill the disk.
- **Remove everything older than 30 days.** A device that is silent for longer would lose its last state.
- **Clean all operations with one statement.** It reads the whole table and can run into the database
  timeout.

## Consequences

- Queries read only the rows they need, and saving does not wait for a cleanup.
- An operation holds up to 10,000 values, about 2.5 MB, plus the values of the current day. A device that
  sends a value every 10 seconds has about 28 hours of history.
- When the API is down at midnight, the values stay until the next midnight.
- A new query that shows a value must use `SelectLastValues`. Without it the tile has no value and the device
  looks offline.
