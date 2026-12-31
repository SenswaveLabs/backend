# 0013. Test the running environment from the outside, and test the upgrade in CI

- **Status:** Proposed
- **Date:** 2026-12-21
- **Related:** [issue #272](https://github.com/SenswaveLabs/backend/issues/272),
  [ADR 0005](0005-test-handlers-through-the-api.md),
  [testing](../agents/testing.md#environment-tests),
  [coverage of the environment tests](../agents/environment-tests-coverage.md)

## Context

The end-to-end tests of ADR 0005 start the API inside the test process, with their own containers.
They read services and the database, so they cannot run against another environment. CI only
started an empty Docker Compose environment and waited for the seed, so nothing showed that a
branch can replace the published version when the database already holds data. Staging and
production are tested by nobody after a deploy.

## Decision

The API is also tested from the outside, against a running environment, and CI upgrades the
published version to the branch.

- The project `test/Presentation/Senswave.Presentation.Api.EndTests` talks to the API only through
  HTTP and MQTT, and later SignalR. It references `Senswave.TestContracts` (response models and
  paths) and no project in `src`, so the compiler stops a test from reading the database or a
  service. The trait is `Collection=EnvironmentTests`, so `ci.yaml` never runs these tests.
- The address and the three accounts (owner, guest, intruder) come from `SENSWAVE_*` variables
  or from `environment.env`. The same tests can run on the local Docker Compose environment,
  staging or production.
- The traits `Phase=BeforeUpgrade` and `Phase=AfterUpgrade` mark the two halves of the upgrade
  test. The first half creates a data set with fixed names through the API of the old version. The
  second half finds the data by name on the new version.
- `ci-environment.yaml` starts the published images of the newest release with
  `docker/docker-compose.latest.yml` (`:latest` when the registry has no images of that release),
  runs the first half, builds the images of the branch while that runs, replaces the containers on
  the same volumes, and runs all other environment tests. The migrator of the branch migrates the
  database before the API starts ([ADR 0018](0018-migrate-a-copy-of-the-database.md)).
- Each endpoint has a successful call with an assertion. The table is in
  [environment-tests-coverage.md](../agents/environment-tests-coverage.md).

## Alternatives considered

- **Run the existing in-memory end-to-end tests against the environment.** They read services and
  the database, which a real environment does not give, so they would need a rewrite anyway.
- **Shell scripts with `curl`.** Cheap to start, but they have no helpers, no clean-up on failure
  and no assertions that read well, and they would be a second test language to maintain.
- **A seed image of the old version.** The old version would need a seed that matches it, and the
  seed would have to be published with each version. Creating the data through the API of the old
  version needs nothing extra and also tests that API.

## Consequences

- Tests must work with the production rate limits and with accounts that other runs share. The
  HTTP client waits and sends a request again after a 429 answer, and nobody raises a limit for the
  tests. A full run takes about 1 to 2 minutes, of which up to a minute is waiting.
- Tests clean by name prefix, before and after a run. A resource without a prefix is never
  deleted, so a wrong account in the configuration cannot delete real data. Accounts that the
  registration test creates cannot be found later; this happens only where a mailbox exists.
- The seed is no longer checked in CI. It stays in `docker-compose.yml` for local use.
- A new endpoint needs a row in the coverage table and an environment test in the same pull
  request. Data for it joins the upgrade data set one pull request later, because the old version
  does not have the endpoint yet.
- The old version starts with the `.env` of the branch. A branch that removes a variable which the
  old version needs fails the job, and it would also break a real upgrade.
- The job takes 13 to 40 minutes and only one can run at a time. It runs after every push to `main`,
  but on a pull request only when a migration, the migrator, `docker/` or the workflow changes. A break
  in other code or in the environment tests shows only after the merge.
- The same two phases can run around a deployment to staging or production. That workflow is
  [issue #282](https://github.com/SenswaveLabs/backend/issues/282).
