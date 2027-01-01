# Architecture decision records

An architecture decision record (ADR) is a short note that explains one technical decision: why
it was needed, what was chosen and what it costs.

| Number | Decision | Status |
|--------|----------|--------|
| [0001](0001-modular-monolith-with-messages.md) | Build a modular monolith whose modules talk through messages | Accepted |
| [0002](0002-separate-worker-for-mqtt-connections.md) | Keep MQTT connections in a separate worker | Accepted |
| [0003](0003-api-version-in-the-url.md) | Put the API version only in the URL | Accepted |
| [0004](0004-one-ordered-access-level.md) | Use one ordered access level and hide resources without access | Accepted |
| [0005](0005-test-handlers-through-the-api.md) | Test handlers through the API, not with unit tests | Accepted |
| [0006](0006-backend-decides-which-widgets-fit.md) | Let the backend decide which widgets fit an operation | Proposed |
| [0007](0007-build-enforces-code-style.md) | Let the build enforce the code style | Proposed |
| [0008](0008-typed-automation-configuration.md) | Store automation conditions and results as typed configuration | Proposed |
| [0009](0009-automation-triggers-and-run-limits.md) | Run automations on triggers and limit how often they run | Proposed |
| [0010](0010-publish-events-after-the-save.md) | Publish events after the save, never from code that saves | Proposed |
| [0011](0011-automation-triggers-contract.md) | Change the automation contract to add triggers | Proposed |
| [0012](0012-unit-of-work-for-multi-step-transactions.md) | Use a unit of work for transactions with several steps | Proposed |
| [0013](0013-black-box-environment-tests.md) | Test the running environment from the outside, and test the upgrade in CI | Proposed |
| [0014](0014-sampled-traces-and-module-metrics.md) | Sample 1 % of traces and give each module its own metrics | Proposed |
| [0016](0016-forbidden-for-a-missing-right.md) | Answer 403 for a missing right and 404 for no access | Proposed |
| [0017](0017-limit-the-history-of-operation-values.md) | Load operation values on purpose and limit their history | Proposed |
| [0018](0018-migrate-a-copy-of-the-database.md) | Migrate a copy of the database in a separate container | Proposed |
| [0019](0019-one-id-for-a-data-point.md) | Use the subscription ID as the only ID of a data point | Proposed |
| [0020](0020-delete-dependents-first.md) | Remove or unlink what depends on an item before deleting it | Proposed |

Records 0001 to 0005 were written in December 2026, after the decisions were made. They are based
on the code and pull requests. Where the original reason was not written down, the record says so.

## When to write one

Write an ADR when at least one of these is true:

- the change affects more than one module, or how modules communicate;
- it changes a public contract or a rule that other code must follow;
- it adds a library, service or kind of storage;
- it would be costly to reverse;
- there were real alternatives, and someone will later ask why this one was chosen.

Do not write one for a bug fix, a refactoring inside one module, or a new endpoint that follows
the existing rules.

## How to write one

1. Copy [template.md](template.md) to `NNNN-short-title.md` with the next free number.
2. Fill it in and keep it to about one page. Write down only reasons you know; mark assumptions.
3. Add it to the table above, in the same change as the code.
4. Start with the status `Proposed`. It becomes `Accepted` when a person approves the change.

Do not rewrite an accepted record when the decision changes. Write a new one, and set the old
status to `Replaced by NNNN`.
