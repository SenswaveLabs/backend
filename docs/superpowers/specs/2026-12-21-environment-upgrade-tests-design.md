# Environment tests and the upgrade test in CI

Design for issue 272, "CI - Environment Test Upgrade".

## Goal

CI must show that the current branch can replace the version that runs today, with the data of
that version in the database. Today `ci-environment.yaml` only starts an empty Docker Compose
environment and waits for the seed.

The change adds two things:

1. A test project that tests the API from the outside, against a running environment: the Docker
   Compose environment in CI, a local one, staging or production.
2. An upgrade job in CI: start the published `:latest` images, create data, replace the images
   with the ones built from the branch, and test again on the same database.

## Decisions

| Topic | Decision |
|-------|----------|
| Data before the upgrade | The tests create it through the API of the old version. The old version needs no seed |
| Test technology | xUnit project `test/Presentation/Senswave.Presentation.Api.EndTests`, plain `HttpClient` |
| Data after the upgrade | Tests find it by fixed names. No state file between the phases |
| Coverage | Each endpoint has a successful call with an assertion. A call inside another test counts |
| Old API versions | The eight v1 endpoints that have a v2 twin stay and are tested |
| Access checks | One matrix test for each resource group, not for each endpoint |
| MQTT | The tests act as a device with their own MQTT client. A Mosquitto broker joins `docker-compose.yml` |
| Accounts | Three fixed accounts from configuration: owner, guest, intruder |
| Registration | Tested only where a mailbox is available. The tests read the email and call the confirmation endpoint |
| Parallelism | None. All tests run one after another |
| Seed | Not part of the CI job any more. It stays in `docker-compose.yml` for local use |
| Rate limits | CI uses the production values and nobody raises them for the tests. The anonymous limit (10 calls, 5 more each 30 seconds) is lower than the calls of one run, so the HTTP client of the tests waits and retries after a 429 answer |
| Other environments | Stage 1 makes a manual run possible. A workflow for staging and production is a later issue |
| Shared test code | New project `test/Shared/Senswave.TestContracts` with the response models and paths |

Out of scope:

- Images of the landing page and the front end. A browser test of the whole registration path
  belongs to the front-end repository.
- `auth/login/google`, which needs a real Google token.
- Removing any endpoint.

## Delivery in stages

The whole API has about 98 endpoints. One specification covers them; each stage has its own plan
and pull request. Pull requests of later stages can be stacked on the earlier ones.

| Stage | Content | Issue |
|-------|---------|-------|
| 1 | Foundation, upgrade job, Users and Homes | 272 |
| 2 | DataSources with MQTT: brokers, subscriptions, clients, sessions, the data source of a home | 279 |
| 3 | Devices with MQTT: devices, operations, widgets, dashboards, sharings, actions, live updates | 280 |
| 4 | Automations with MQTT | 281 |
| 5 | Workflow that runs the tests on staging and production | 282 |
| 6 | Decide whether the eight v1 endpoints can be removed | 283 |

The rest of this document describes the foundation and stage 1.

## Projects

```text
test/Shared/Senswave.TestContracts/                    new, no reference to src
  Models/                                              moved from TestInfrastructure/TestSetup/Models
  Paths.cs                                             moved from TestInfrastructure/TestEnvironments/Common
test/Shared/Senswave.TestInfrastructure/               gets a reference to TestContracts
test/Presentation/Senswave.Presentation.Api.EndTests/  new
  Environment/     EnvironmentSettings, EnvFile, TestAccount
  Infrastructure/  EnvironmentFixture, EnvironmentCollection, EnvironmentTest, ApiSession,
                   RateLimitHandler, Poll, ResourceTracker, Sweeper, MailboxClient,
                   ConfirmationLink (MqttDevice, LiveUpdatesClient come in later stages)
  Users/  Homes/   tests of stage 1
  Upgrade/         the two upgrade phases
  environment.env.template
```

- The moved files keep their namespaces, so the existing test files need no change.
- `GetHomeResponse` uses a type from `Senswave.Homes.Api`. That dependency is removed, because
  `TestContracts` references nothing in `src`.
- `Senswave.Presentation.Api.EndTests` references only `Senswave.TestContracts`, MQTTnet,
  `Microsoft.AspNetCore.SignalR.Client` and xUnit. All of them are already in
  `Directory.Packages.props`. The compiler then stops a test from reading the database or a
  service of the API, which would fail on a real environment.
- Both new projects join `Senswave.slnx`.

`MqttDevice` and `LiveUpdatesClient` are written in the stage that first needs them.

## Configuration

Values come from environment variables. An optional file `environment.env` next to the project
supplies defaults; a small parser in the project reads it. An environment variable overrides the
file. The file is ignored by git; `environment.env.template` is committed and holds the values of
the local Docker Compose environment.

| Variable | Meaning |
|----------|---------|
| `SENSWAVE_API_URL` | Address of the API |
| `SENSWAVE_HEALTH_URL` | Health endpoint, which listens on its own port. Optional; without it the tests wait for `api/version` |
| `SENSWAVE_OWNER_EMAIL`, `SENSWAVE_OWNER_PASSWORD` | The owner account |
| `SENSWAVE_GUEST_EMAIL`, `SENSWAVE_GUEST_PASSWORD` | The account that receives sharings |
| `SENSWAVE_INTRUDER_EMAIL`, `SENSWAVE_INTRUDER_PASSWORD` | The account without access |
| `SENSWAVE_MAILBOX_URL` | API of smtp4dev. Empty means that no mailbox is available |
| `SENSWAVE_MQTT_HOST_FOR_WORKER`, `SENSWAVE_MQTT_PORT_FOR_WORKER` | The broker as the worker reaches it |
| `SENSWAVE_MQTT_HOST_FOR_TESTS`, `SENSWAVE_MQTT_PORT_FOR_TESTS` | The broker as the tests reach it |
| `SENSWAVE_MQTT_USERNAME`, `SENSWAVE_MQTT_PASSWORD` | Credentials of the broker |
| `SENSWAVE_RUN_PREFIX` | Prefix of resources of ordinary tests. Default `e2e-run-` |
| `SENSWAVE_UPGRADE_PREFIX` | Prefix of the upgrade data set. Default `e2e-upgrade-` |

When a required variable is missing, the fixture stops the run before the first test, with one
error that names the variable. The MQTT variables become required in stage 2.

## Traits

| Trait | On | Purpose |
|-------|----|---------|
| `Collection=EnvironmentTests` | Every test class | `ci.yaml` and the pre-push hook select other values, so they never run these tests |
| `Phase=BeforeUpgrade` | Tests that create the upgrade data set | Run on the old version |
| `Phase=AfterUpgrade` | Tests that check the upgrade data set | Run on the new version |
| `Requires=Mailbox` | Registration, email confirmation, account deletion | Run only where smtp4dev exists |

All classes are in one xUnit collection and test parallelisation is off for the assembly.

## Fixture

`EnvironmentFixture` runs once for a test run:

1. Reads and validates the configuration.
2. Waits until the health endpoint reports a healthy API, or until `GET api/version` answers when
   no health address is configured.
3. Signs in each of the three accounts. When the sign-in fails and a mailbox is configured, it
   registers the account, confirms the email, accepts the consents and signs in again. When no
   mailbox is configured, it stops with an error that names the account.
4. Removes leftovers of earlier runs; see [Cleaning](#cleaning).
5. Keeps the tokens for the run. A run is much shorter than the one-hour life of an access
   token. The session does not refresh an expired token yet: that cannot be tested until token
   lifetimes can be set (issue 289).

The fixture signs in each account once. Tests do not sign in themselves, except the tests of the
sign-in. This keeps the number of calls to the rate-limited `auth` endpoints low. The plan counts
these calls against the production limit.

### Email confirmation

The confirmation email holds a link `{ConfirmationUrl}?userId=...&code=...`. In production the
landing page reads the two values and calls `GET api/v2/auth/confirmEmail`. `MailboxClient` does
the same: it waits for the message to the address in the API of smtp4dev, takes `userId` and
`code` from the link, and calls the endpoint. The domain of the link does not matter.

## Base class

`EnvironmentTest` gives every test:

- `Owner`, `Guest` and `Intruder`: `HttpClient` instances with a token; `Anonymous` without one.
- Scenario helpers such as `CreateHome`, `CreateRoom` and `ShareHome`. Each returns the identifier
  and registers the resource in `ResourceTracker`.
- Names made of the run prefix and a short random part, so two runs on one account do not collide.

A test that changes the state of an account, such as `users/settings` or the current home, saves
the value first and restores it while cleaning.

## Cleaning

The accounts are shared between runs and have the production limits (for example 2 brokers and
5 homes for a user), so every run cleans after itself and before itself.

**After each test.** `ResourceTracker` deletes the resources of the test in reverse order, also
when an assertion failed. A failed deletion is written to the test output and does not hide the
failure of the test.

**At the start of a run.** The fixture deletes leftovers by prefix on all three accounts:

| Run | Deleted at the start |
|-----|----------------------|
| `Phase=BeforeUpgrade` | Run prefix and upgrade prefix; the phase then creates the data set from nothing |
| `Phase=AfterUpgrade` | Run prefix only; the phase checks the upgrade data set and deletes it at the end |
| No phase | Run prefix only; the upgrade data set is left alone |

A resource without a test prefix is never deleted. A wrong email in the configuration then cannot
delete the data of a real user. When resources without a prefix fill a limit of an account, the
create call fails and the test shows the limit error of the API. The API does not expose the
limits, so the fixture cannot check them before the run.

A scenario holds at most one broker and one home at a time, which leaves room for the upgrade
data set.

Accounts that the registration tests create cannot be found later, because the API has no list
of users. Such an account stays when the test is interrupted. This happens only where a mailbox
exists, which is the CI environment; its database is removed at the end of the job.

## Upgrade phases

- `Phase=BeforeUpgrade` creates a data set with fixed names under the upgrade prefix and leaves
  it. In stage 1: a home, a room, a home sharing for the guest, and user settings.
- `Phase=AfterUpgrade` finds the data set by name, reads it through every API version, edits it,
  checks the access of the guest, and deletes it. When the data set is missing, the test fails
  with a message that says to run the first phase.
- A `BeforeUpgrade` test can use only endpoints that exist in the old version. Data for an
  endpoint that a pull request adds joins the data set in the next pull request.
- Every later stage adds its data to the data set.

The same two phases can run around a production deployment: the first before it, the second
after it.

## Docker Compose

- `docker/docker-compose.yml`: new service `senswave.mqtt` with `eclipse-mosquitto:2`, host name
  `mqtt`, port `${MQTT_PORT}:1883` and a health check. Its configuration is in `docker/mosquitto/`.
- `docker/.env.template`: `MQTT_PORT=7007`.
- New `docker/docker-compose.latest.yml`: replaces the build of `senswave.api` and
  `senswave.datasource.worker` with the images `ghcr.io/senswavelabs/senswave-api:latest` and
  `ghcr.io/senswavelabs/senswave-data-source-worker:latest`. The registry is public.

The old version starts with the `.env` of the branch. A branch that removes a variable which the
old version needs fails the job; such a change would also break a real upgrade.

## CI job

`ci-environment.yaml` keeps its triggers, its runner and the `backend-seed` concurrency group,
which protects the fixed ports. The job is renamed to "Upgrade and environment tests". Steps:

1. Check out, set up .NET and the NuGet cache as `ci.yaml` does, create `.env` and
   `environment.env` from their templates.
2. Pull the `:latest` images and start the API, the worker, the database, RabbitMQ, smtp4dev and
   Mosquitto. The seed does not start.
3. In one step and in parallel: run the tests with `Phase=BeforeUpgrade`, and build the images of
   the branch for the API and the worker. The step waits for both and fails when either fails.
   The build log is always printed.
4. Upgrade: `docker compose up -d` with the images of the branch. The volumes stay, and the API
   migrates the database when it starts.
5. Run the other tests: `Collection=EnvironmentTests` without `Phase=BeforeUpgrade`. This
   includes the ordinary tests, `Requires=Mailbox` and `Phase=AfterUpgrade`. The fixture waits for
   the health check, so the job has no waiting loop of its own.
6. Always: print the container logs, upload the test results, `docker compose down --volumes`.

A failed migration shows in step 5: the API never becomes healthy, and step 6 prints its log.

To confirm in the plan:

- An override file removes `build` with `!reset`, which needs Docker Compose 2.24 or later. The
  fallback is `up --no-build` with `image` set.
- The exact `dotnet test` filter that selects tests without the `BeforeUpgrade` phase.

## Tests of stage 1

| Class | Scenario | Endpoints |
|-------|----------|-----------|
| `EnvironmentHealthTests` | The environment is up | `/api/health`, `api/version`, both `.well-known` files |
| `AuthTests` | Sign in, refresh the token; a call without a token returns 401 | `auth/login`, `auth/refresh` |
| `RegistrationTests` (`Requires=Mailbox`) | Register, read the email, confirm, accept consents, sign in, delete the account | `auth/register`, `auth/confirmEmail`, `users/consents`, `DELETE users/account` |
| `UserTests` | Read the profile, change the settings and restore them | `GET users`, `PATCH users/settings` |
| `LegalTests` | Terms and privacy policy have content | `legal/terms`, `legal/privacy` |
| `HomeTests` | Create, read, list in v1 and v2, edit, read the current home, read icons, delete | Seven `homes` endpoints |
| `RoomTests` | Create, read, list, edit, delete | Five `rooms` endpoints |
| `HomeSharingTests` | Invite, accept as the guest, list, leave; invite again and delete as the owner | Five `homes/sharings` endpoints |
| `HomeAccessTests` | Guest with `Display` reads and cannot edit; guest with `Manage` edits; the intruder gets 400 on read, edit and delete of the home and 404 on the rooms list | Access matrix for homes and rooms |
| `UpgradeTests` | The two phases | Home, room, sharing, settings |

Not in stage 1:

- `PUT` and `DELETE homes/{homeId}/datasource` need a broker; stage 2.
- The other endpoints of `MapIdentityApi` (password reset, two-factor, `manage/info`): decided
  when the Users coverage is completed, not in this issue.

## Documents

| Document | Change |
|----------|--------|
| `docs/agents/testing.md` | New row for the `EnvironmentTests` trait; rules for these tests |
| `docs/agents/tooling.md` | The workflow table matches `.github/workflows` |
| `docs/setup.md` | How to run the tests on the local environment and on another one |
| `docker/README.md` | Mosquitto and `docker-compose.latest.yml` |
| `docs/agents/environment-tests-coverage.md` | New: table of endpoint and test, gaps marked with their stage |
| New ADR | Black-box environment tests on the Docker Compose environment, and the upgrade test in CI |

Rule added to `testing.md`: a new endpoint gets a row in the coverage table and an environment
test in the same pull request.

## Verification

- `dotnet build Senswave.slnx`, the unit tests and the architecture tests.
- The new tests on a local `docker compose up`.
- A local upgrade from `:latest` to the branch with both phases.
- The workflow itself runs first on the pull request.
