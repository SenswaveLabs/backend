# 0005. Test handlers through the API, not with unit tests

- **Status:** Accepted
- **Date:** 2026-12-04, recorded 2026-12-16
- **Related:** [pull request 245](https://github.com/SenswaveLabs/Release-Backend/pull/245),
  commit `5030eac5`

## Context

Most handlers check access, load data, save it and send messages. A unit test of such a handler
replaces all of these with mocks, so it repeats the implementation and misses errors in queries,
mapping, permissions and routing. The rule was recorded without its reasons; the reasons above are
our reading.

## Decision

Endpoints, handlers and repositories are covered by end-to-end tests. They call the API over HTTP
with a real PostgreSQL and RabbitMQ started by Testcontainers.

Unit tests cover only domain rules, such as value parsing, configuration validation and dashboard
layout.

## Alternatives considered

- **Unit tests of handlers with mocks.** Used before. Existing ones are replaced when their code
  changes.

## Consequences

- Tests survive refactoring, because they depend on the API contract.
- They are slow and need Docker. Daily work relies on the build and unit tests, and CI runs the
  rest.
- Some failures, such as a database error in the middle of a handler, cannot be caused through the
  API and stay untested.
- Logic with many cases should move to `Domain`, where it is quick to test.
