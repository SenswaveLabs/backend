# 0015. Keep each device and automation in one home, and automations inside it

- **Status:** Proposed
- **Date:** 2026-12-24
- **Related:** [0004](0004-one-ordered-access-level.md), [0009](0009-automation-triggers-and-run-limits.md)

## Context

A person who knew the id of an operation in a stranger's home could use it in an automation of a
home they manage. The check refused only a device shared with that person as `Display`, and a run
checked nothing, so a result could send a value to a stranger's device. Automations do not store who
added an operation, so a run cannot check the access of that person.

## Decision

A device and an automation belong to one home until they are deleted. No endpoint moves them.

An automation uses only operations of devices in its own home. The rule is checked twice:

- **When a part is added.** `ActionAccessToOperationsRequest` carries the home of the automation.
  Devices requires that every operation is in that home and that the person has at least `Act` on its
  device. An operation of another home gives the same 404 `OperationNotFound` as a missing one, also
  when the person owns both homes.
- **When an automation runs.** `ExternalDeviceActionRequest` carries the home, and `ActionService`
  refuses an operation of another home. `LastOperationValueResponse` carries the home of the
  operation, and `AutomationInterpreter` stops the run when a condition is in another home. Triggers
  are looked up by the home of the operation, so one of another home never fires.

## Alternatives considered

- **Check only the access of the person who adds the operation.** Automations stored earlier would
  still reach other homes.
- **Check the access of the home owner at each run.** It allows automations across homes, but breaks
  those where a manager added a device that the owner cannot access.
- **Store who added each operation.** It needs a migration, and the person is unknown for stored
  automations.

## Consequences

- An automation cannot reach a device outside its home, and no migration is needed.
- Stored automations that connect two homes stop working across them, also for an owner of both.
  A foreign result is skipped and logged, and a foreign condition stops the run.
- When a person loses access, the automations they made keep running inside the home. Its owner can
  change or delete them.
- A feature that moves a device or an automation to another home needs a new decision.
- A new message that makes Devices act for an automation must carry the home of the automation.
