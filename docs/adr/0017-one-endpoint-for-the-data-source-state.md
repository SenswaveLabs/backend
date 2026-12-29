# 0017. Read the state of a data source only from its own endpoint

- **Status:** Proposed
- **Date:** 2026-12-29
- **Related:** issue #341, [ADR 0002](0002-separate-worker-for-mqtt-connections.md)

## Context

Only the MQTT worker knows whether a broker is connected. Reading one home or the v2 list of homes
asked the worker and waited up to 7.5 seconds, so a slow or stopped worker blocked entering a home.

## Decision

- `GET v2/homes` and the new `GET v2/homes/{homeId}` never ask the worker. Their `dataSource` has
  only `id` and `name`.
- The name comes from `DataSourceNamesRequest`, which DataSources answers from its database in the
  API process. Homes waits up to 2 seconds for it, then answers with an empty name.
- `GET v1/homes/{homeId}/datasource/state` is the only new endpoint of Homes that asks for the state.
  It waits up to 25 seconds, then answers with the state `Empty`.
- Clients show the home first, then read the state, and then follow the live event
  `dataSourceStateUpdate`.
- `dataSource.state` is removed from `GET v2/homes`. This is an exception to the rule that fields are
  never removed: the field cannot be filled without the wait, and a constant value would be wrong.
- Version 1 does not change, so installed apps keep working.

## Alternatives considered

- **Keep `state` in `GET v2/homes` with a constant value.** It would look like a real state.
- **Save the last state in the database.** It stays wrong when the worker crashes.
- **Send the first state through SignalR.** The app would have no state while SignalR is down.

## Consequences

- A slow or stopped worker no longer blocks entering a home or choosing one.
- Clients send one more request and must show that the state is being checked.
- A new home endpoint must not ask the worker while it reads a home.
