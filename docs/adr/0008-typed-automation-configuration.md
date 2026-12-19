# 0008. Store automation conditions and results as typed configuration

- **Status:** Proposed
- **Date:** 2026-12-19
- **Related:** [0006](0006-backend-decides-which-widgets-fit.md), [0001](0001-modular-monolith-with-messages.md)

## Context

Automation results are sent to the same operation processing as widget commands, which accepts
only values of the operation's type: JSON `true` or `false`, numbers within the range, a known
option name. Automations stored values as strings, so a result saved with `"true"` or `"50"` was
accepted and then failed silently at runtime. Conditions were free text as well: Number conditions
ignored the operation range, and Options and HexColor conditions were unchecked. Widgets already
solve a similar problem with a type and a typed configuration.

## Decision

`AutomationCondition` and `AutomationResult` get a `Type` column and a `Configuration` of type
`JsonObject`, as widgets do. The operation reference stays a column: `OperationId` is required for
conditions and nullable for results, so that a future result type needs no operation.
`ConditionFactory` and `ResultFactory` in `Senswave.Automations.Domain` parse the entity into a
typed class (`ICondition`, `IAutomationResult`). Condition types are `Boolean`, `Number`, `Text` and
`Option`; the only result type is `Operation`, with the configuration `{ "value": ... }`. A type
is allowed for the operation types `Boolean`; `Number` and `Integer`; `Text` and `HexColor`;
`Options`. An `Option` condition matches when the current option is one of a list of option names.

A new integration message `OperationValueCheck` lets Automations ask Devices whether an operation
exists, what its type is and whether it accepts a list of values. The Devices consumer builds the
operation with `OperationFactory` and calls its own `CreatePayload`, without publishing anything,
so there is a single set of rules. `AutomationConditionService` and `AutomationResultService` use
it when a condition or result is created or changed, in `POST` and `PATCH automations` and in the
`PUT` conditions and results endpoints. Errors: `OperationNotFound` (404) and
`ConditionNotSupportedForOperation`, `InvalidConditionConfiguration`, `InvalidResultConfiguration`
and `ValueNotAcceptedByOperation` (400).

The contract of conditions and results changes: `type` and `configuration` replace the old
condition type, condition configuration and `valueToSend` fields. This is an explicit exception
to the rule "Never rename or remove a field of an existing API contract". It is accepted because
automations are not used in production, so no client depends on the old shape. The migration
deletes all automations, conditions, results and home references, then reshapes the columns.

Because a home's `HomeReference` exists only while it has automations, the automation list used
to give 404 for a home without them. When the reference is missing, `DisplayAutomations` now asks
Homes with `CanDisplayHomeRequest`: access gives 200 and an empty list, no access still gives 404.

## Alternatives considered

- **Optional child objects per type** (`booleanCondition`, `numberCondition` and so on). Every new
  type would add a field to the contract and to the validation of the request.
- **EF table-per-hierarchy inheritance.** Every new type would need a migration and its columns.
  Widgets chose the configuration column for the same reason.
- **Validation only in the client.** Other clients and old versions could still save values that
  fail at runtime, and the rules would be copied.
- **Keep the old contract and convert strings.** It keeps ambiguous values such as `"1"`, and the
  Option condition has no sensible string form.

## Consequences

- A value that the operation would reject at runtime is rejected when it is saved.
- Condition and result types are added without a migration: a type class, a validator, a
  configuration class and one case in the factory.
- Saving costs one message to Devices for each condition or result.
- Clients must send the new shapes. The old shape fails validation.
- Existing automation data is lost in the migration. Rolling the migration back does not restore it.
- A value can become invalid later, for example when the range of the operation changes. The
  interpreter then treats the condition as not matched and logs the result as skipped.
