# 0008. Clean up references in other modules when something is deleted

- **Status:** Proposed
- **Date:** 2026-12-17
- **Related:** [Release-Mobile#110](https://github.com/SenswaveLabs/Release-Mobile/issues/110),
  [plan](../plans/2026-12-17-refactor-deletes.md), [0001](0001-modular-monolith-with-messages.md),
  [0003](0003-api-version-in-the-url.md)

## Context

Data that belongs together is often kept in several modules. A home has devices in Devices and
automations in Automations; an operation is used by conditions and results in Automations. Each
module has its own `DbContext`, so there is no transaction across modules
([0001](0001-modular-monolith-with-messages.md)). Before this change, deletes either failed with a
conflict or left broken references behind, for example devices and automations of a deleted home.

## Decision

**A parent waits for its children.** When a delete must remove data that belongs to it in other
modules, the handler sends a request to each module and waits for the answer. It deletes its own data
only after all of them succeed. If one fails, the API returns 500 and the parent stays. Each step
can run again, so the user can retry. Example: `DeleteHomeHandler` sends
`HomeAutomationsRemoveRequest`, then `HomeDevicesRemoveRequest`, then deletes the home.

**Unlinking happens after the commit.** When other modules only refer to the deleted data, the module
that deletes publishes an event after it has saved, and the other modules clean up their references.
Examples: `OperationsDeletedEvent`, `SubscriptionsDeletedEvent`, `DataSourceDeletedEvent`. For a short
time a reference is still broken, so every reader must handle a missing item instead of failing.

**A delete that changes its contract gets a V2 endpoint.** When a delete that used to return a
conflict now removes more, the new behavior is a V2 endpoint on the same route. V1 keeps its errors
and stays until no supported app version calls it. A delete that the user already expects to remove
everything, such as the home, is fixed in V1.

**Data references stay when an operation is deleted.** They are removed only together with their
subscription or their device.

## Alternatives considered

- **One transaction over all modules.** Each module has its own `DbContext`, and 0001 keeps them
  separate.
- **Deleting children with events.** A failure would leave orphans that nobody sees, because the
  parent is already gone and the user gets no error.
- **Changing V1 deletes directly.** Released apps would delete more than the user expects, without
  the new warnings.

## Consequences

- No module keeps data that belongs to something deleted in another module.
- A failed parent delete can be retried, because each step deletes only what is left.
- There is no outbox. A lost event leaves a reference that is broken until someone deletes it, so
  readers must keep handling missing items, as `operationMissing` on automations does.
- A new delete must name its children and its readers: requests for the children, events for the
  readers.
- V1 and V2 delete handlers live side by side until V1 is removed.
