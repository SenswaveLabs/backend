# 0011. Change the automation contract to add triggers

- **Status:** Proposed
- **Date:** 2026-12-20
- **Related:** [0008](0008-typed-automation-configuration.md), [0009](0009-automation-triggers-and-run-limits.md)

## Context

[ADR 0009](0009-automation-triggers-and-run-limits.md) makes an automation run when the value of
a trigger operation changes, and requires all conditions to match. The V1 contract has no triggers,
and it has a `conditionConnector` field that chose between `And` and `Or`. The old rule has no place
in the new model.

## Decision

The V1 automation contract changes:

- `triggers` is added to the create request and to the responses. An automation needs at least one
  trigger.
- `conditionConnector` is removed from the requests and the responses.
- `PUT` and `DELETE` endpoints for triggers are added, as for conditions and results.
- `lastTriggeredAtUtc` and `runLimits` are added to the responses. `homeRunLimits` is added to the
  list response, next to `items`.
- `conditions` and `results` are removed from the `PATCH` request. `PATCH` changes only the name and
  the icon; triggers, conditions and results change through their own `PUT` and `DELETE` endpoints.

This is an explicit exception to the rule "Never rename or remove a field of an existing API
contract", as in [ADR 0008](0008-typed-automation-configuration.md). It is accepted because the
automation endpoints are not in production, so no client depends on the old shape. The mobile app
must be updated together with the backend. The migration removes the connector and does not keep
the old behavior.

## Alternatives considered

- **Keep `conditionConnector` and ignore it.** The field would stay in the contract and promise a
  behavior that does not exist.
- **A new API version for automations.** It would double the endpoints for a feature that nobody
  uses yet.
- **Make triggers optional and default to the operations of the conditions.** It keeps old
  requests working, but the behavior is hidden and differs from the explicit model.

## Consequences

- Clients must send `triggers` and stop sending `conditionConnector`. An old `POST` fails
  validation, because it has no triggers. An old `PATCH` that sends `conditionConnector`, `conditions`
  or `results` succeeds, and these fields are ignored: the conditions and the results do not change.
- The mobile app and the backend are released together.
- After the automations reach production, this kind of change needs a new API version. This
  exception does not apply then.
