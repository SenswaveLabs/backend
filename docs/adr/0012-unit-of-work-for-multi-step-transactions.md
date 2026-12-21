# 0012. Use a unit of work for transactions with several steps

- **Status:** Proposed
- **Date:** 2026-12-21
- **Related:** pull request #276, [ADR 0009](0009-automation-triggers-and-run-limits.md),
  [ADR 0010](0010-publish-events-after-the-save.md),
  [development rules](../agents/development.md#work-with-the-database)

## Context

Running an automation needs several database steps in one transaction: lock the automation, store
the new trigger value, check the conditions, apply the limits and count the run. The first version
put all of this in one repository method, `TryRunTrigger`. The method was long and hard to read,
and it held the run rules as SQL conditions, so the same rules existed a second time in the domain
to name the reason of a blocked run. A repository is the wrong place for the order of the steps and
for business rules, but a service could not start a transaction or lock a row.

## Decision

A use case with several database steps keeps its steps in a service and its rules in the domain.
The service uses a unit of work for the transaction:

- `IUnitOfWork` and `IUnitOfWorkTransaction` in `Senswave.Abstractions.Persistence` give `Begin`,
  `Save`, `Commit`, `Rollback`, `CreateSavepoint` and `RollbackToSavepoint`. Disposing a transaction
  that was not committed rolls it back and forgets the changes of the loaded entities.
- `EfUnitOfWork<TContext>` in `Senswave.Infrastructure.Persistence` implements them over the
  database context of a module.
- A module that needs more defines its own interface in `Domain` and implements it in
  `Infrastructure`. Automations has `IAutomationUnitOfWork` with `LockAutomation` and `LockHome`,
  implemented by `AutomationUnitOfWork`.

A service takes row locks before it reads the state that a rule depends on. Under the lock it can
read, decide in C# and write in separate steps, so the rule is written once, in the domain.

A repository method still does one read or one write in its own transaction. The unit of work is
for the cases where that is not enough.

## Alternatives considered

- **Keep the steps in the repository.** It works and needs no new types, but the rules stay in SQL
  and the method keeps growing with every new rule.
- **Atomic conditional updates without locks.** Each rule is one `UPDATE ... WHERE`. It needs no row
  lock on the home, but every rule must be written in SQL and again in C#.
- **Pass a transaction object between repository methods.** The service would know EF Core types,
  which the architecture tests forbid for `Application`.

## Consequences

- The order of the steps of a run can be read in one method, `AutomationActionService.Execute`.
- The run rules exist once and have unit tests without a database.
- Rows are locked for longer than one statement. The locked part must stay short and must not wait
  for a user. A run locks the home row only after the conditions are checked.
- Every transaction must lock rows in the same order, or two transactions can deadlock. For
  Automations the order is the automation, then the home.
- After a rollback the loaded entities are forgotten, so a service must load them again before it
  continues.
- Code that saves through the unit of work still does not publish. The service publishes after the
  commit, as [ADR 0010](0010-publish-events-after-the-save.md) requires.
