# 0010. Publish events after the save, never from code that saves

- **Status:** Proposed
- **Date:** 2026-12-20
- **Related:** [issue #239](https://github.com/SenswaveLabs/backend/issues/239),
  [ADR 0001](0001-modular-monolith-with-messages.md),
  [development rules](../agents/development.md#where-code-goes)

## Context

`SessionCommandRepository` published `DataSourceSessionChangedEvent` from inside its save methods.
The publish ran after the commit but inside the same `try` block. When anything there threw, the
`catch` rolled back a transaction that was already committed and reported a failure for a change
that was saved. A repository that publishes also hides from its caller which events go out, and
the next person can easily move the publish before the commit. The project has no outbox, so
saving and publishing cannot happen atomically.

## Decision

Code that saves data does not publish messages. A repository saves and returns what changed. The
caller, a handler, consumer or application service, publishes the events only after the save
returned success. If the save fails, nothing is published.

Without an outbox we choose the smaller risk: an event can be lost when publishing fails after a
successful save, but an event never describes a change that was not stored.
`IPublishMessageBus` already logs and swallows publish errors, so a lost event does not turn a
saved change into an error.

`PersistenceTests` in `Senswave.ArchitectureTests` enforces this:

- a type whose name ends with `Repository` does not depend on `Senswave.Abstractions.Messaging`,
  MassTransit or SignalR;
- a type that depends on a `DbContext` does not depend on `IPublishMessageBus`, `IMessageBus`,
  `IPublishEndpoint`, `ISendEndpointProvider`, `IBus` or `IHubContext`. Consumers that use a
  `DbContext` may still reply to a request with `RespondAsync`.

## Alternatives considered

- **Transactional outbox.** Saves the event with the data, so it is never lost and never wrong.
  It needs a new table per module and a delivery process; a lost session-list invalidation does
  not justify that yet.
- **Keep publishing in the repository, after the commit and outside the `try`.** Fixes the wrong
  failure result, but the rule is easy to break again and no test can enforce it.

## Consequences

- Readers of a handler see every event it sends.
- Repository methods return the identifiers of what they changed, for example
  `FinishSessions` returns the finished session ids.
- A consumer that uses a `DbContext` and needs to publish must move the save into a repository
  first. The architecture test cannot see `ConsumeContext.Publish`, so reviews still check it.
- If a lost event becomes a problem, the next step is an outbox, recorded in a new ADR.
