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

An automation uses only operations of devices in its own home. The rule is checked when a part is
added: `ActionAccessToOperationsRequest` carries the home of the automation, and Devices requires
that every operation is in that home and that the person has at least `Act` on its device. An
operation of another home gives the same 404 `OperationNotFound` as a missing one, also when the
person owns both homes.

A run does not check the home again. A saved part stays correct, because neither the device nor the
automation can move to another home.

## Alternatives considered

- **Check only the access of the person who adds the operation.** An automation could then connect
  two homes, and it would keep reaching a home after the person loses access to it.
- **Check the home again at each run.** It would also stop automations stored before this rule, but
  it repeats a check whose answer cannot change, and it adds a query for each result.
- **Check the access of the home owner at each run.** It allows automations across homes, but breaks
  those where a manager added a device that the owner cannot access.
- **Store who added each operation.** It needs a migration, and the person is unknown for stored
  automations.

## Consequences

- A new automation cannot reach a device outside its home, and no migration is needed.
- Automations stored before this rule are not checked. One that connects two homes keeps working
  until someone changes or deletes it.
- When a person loses access, the automations they made keep running inside the home. Its owner can
  change or delete them.
- A feature that moves a device or an automation to another home needs a new decision.
- Every new way to save a trigger, a condition or a result must check the home.
