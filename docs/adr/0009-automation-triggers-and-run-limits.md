# 0009. Run automations on triggers and limit how often they run

- **Status:** Proposed
- **Date:** 2026-12-20
- **Related:** issue #269, [0008](0008-typed-automation-configuration.md), [0011](0011-automation-triggers-contract.md)

## Context

Automations ran every time a message arrived while their conditions were met. A device that
reports a value every second, with a condition that stays true, sent the same command every
second. Two automations that change each other's conditions could loop without end. Messages for
one home can be processed at the same time, so two of them could start the same automation
twice. Nothing limited how many commands one home could send.

## Decision

An automation has triggers. A trigger is an operation, created with `TriggerFactory` as the other
typed parts are (type `Operation`). It fires when the value of that operation changes. Each trigger
stores its last seen value as compact JSON in `LastValue`, and the new value is compared with it.
When a new trigger is added, `LastValue` is set to the current value of the operation, so it does
not fire on a value that is already there. The same operation cannot be a trigger of one automation
twice.

`LastValue` is text because a trigger only needs to know whether the value changed. `OperationTrigger`
compares and stores it. Comparing text is valid because equal values always give the same
text. Devices turns every payload into a typed value before it sends it. A number becomes a `double`
or an `int`, so the payloads `1`, `1.0` and `1.00` all give `1`. A boolean gives only `true` or
`false`, whatever the device sent. A text gives one quoted string. No operation type has an object as
its value, so the order of properties cannot differ. If Devices ever sends raw payloads or objects,
the column must become `jsonb`, which PostgreSQL compares by meaning.

Devices adds the stored processed value to `ProcessedOperationTriggerAutomationEvent`. For each
automation with a trigger on the operation, `AutomationActionService` runs these steps in one
transaction of the unit of work ([ADR 0012](0012-unit-of-work-for-multi-step-transactions.md)):

1. Lock the automation row and load the automation.
2. `OperationTrigger.TryFire` compares the value with `LastValue` and stores it. An unchanged
   value ends the run.
3. Stop if the automation is disabled. The value from step 2 is already stored, so an automation
   that is enabled later does not run on a value that changed while it was disabled.
4. Check the conditions.
5. `AutomationRun.CheckAutomation` applies the cooldown and the daily limit of the automation.
6. Lock the home row, read its counter again, and `AutomationRun.Complete` applies the daily limit
   of the home and counts the run on the automation and the home.

The rules are in the domain (`AutomationRun`, `AutomationRunRules`, `AutomationRunState`,
`DailyRuns`) and exist only there. The row locks make it safe to read, decide and write in separate
steps: a second message for the same automation waits for the first and then sees what it saved, so
two concurrent messages cannot both see the change or both pass a limit. A changed value stays saved
when the conditions or a limit stop the run; an error rolls the whole transaction back.

Every write that touches an automation's triggers locks the automation row first: runs, edits and
trigger deletes. The home row is locked only after the automation row. So all transactions lock rows
in the same order, and a trigger delete counts the remaining triggers under the lock, so two deletes
cannot remove the last one. Deleting an automation deletes the row itself.

When a trigger fires, all conditions of the automation must match. An automation without
conditions matches. Conditions are checked before the limits, so a trigger whose conditions are
not met uses no limit. The old condition connector (`And` or `Or`) is removed.

Limits are a backstop, applied per home and per automation. They are set in the configuration
`Modules:Automations:Limits` and read at startup:

- `TriggerCooldownSeconds`: 30. An automation does not run again within 30 seconds of its last
  run.
- `RunsPerAutomationPerDay`: 20 runs of one automation per UTC calendar day.
- `RunsPerHomePerDay`: 100 runs of all automations of one home per UTC calendar day.

The counters are stored on the automation and on `HomeReference`, as the value objects
`AutomationRunState` and `DailyRuns`, in the columns of their own tables. A counter keeps the UTC day
that it counts and nothing resets it at midnight: a count of another day is ignored, and the first
run of a new day starts it again from one. A run that a limit blocks is skipped and written to the log with its reason: cooldown,
automation daily limit or home daily limit. It is not sent to the user. Runs are at most once: a
run lost to an error or to a failed publish is not retried.

The automation response has two new fields. `lastTriggeredAtUtc` is nullable. `runLimits` shows how
often the automation ran today and the limits that apply to it: `cooldownSeconds`,
`cooldownEndsAtUtc`, `runsToday` and `runsPerDay`. The list of automations of a home also has
`homeRunLimits`, next to `items`, with `runsToday` and `runsPerDay` of the home.

`PATCH` of an automation changes only the automation itself, its name and icon. Triggers, conditions
and results change only through their own `PUT` and `DELETE` endpoints, so a part that is stored
keeps its id, and a trigger keeps its `LastValue`, until that part itself is deleted.

## Alternatives considered

- **Fire when the whole set of conditions changes from not met to met.** It needs a stored result
  and a rule for `And` and `Or`, and it hides which operation caused the run. A trigger on one
  operation is simpler to explain.
- **Detect the change in Devices.** Devices would need to know which operations are triggers of
  automations. That is the knowledge of another module.
- **Fire on every value.** A value that repeats would repeat the command. The limits alone would
  use the daily quota early.
- **Rolling window of 24 hours.** It needs a history of every run, which grows with every command.
  A calendar day needs two counters.
- **One limit per owner across homes.** One busy home would block the others.
- **Run history and notification when a run is blocked.** Useful, but features of their own. A
  notification is left for #189.

## Consequences

- A value that repeats runs the automation once. It runs again when the value changes.
- A migration adds triggers, the counters and `LastTriggeredAtUtc`, and removes the connector.
- Messages can arrive out of order. After the cooldown, one extra run is then possible.
- The limits are the same for all homes. Changing them needs a configuration change and a restart.
- A user sees in `runLimits` whether a limit is reached, but not why one run did not happen. Only
  the log shows that.
- Every message about a trigger operation costs one transaction with a row lock on the automation,
  even when nothing changes, and also for a disabled automation.
- Runs of one home wait for each other for the moment in which the home counter is read and written.
