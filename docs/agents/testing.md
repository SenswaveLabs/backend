# Testing

Every change in behaviour comes with test code in the same change. A bug fix comes with a test
that fails without the fix.

## Which test to write

| What you changed | Test to write | `Collection` trait |
|------------------|---------------|--------------------|
| Endpoint, handler, repository or consumer | End-to-end test through the API | `EndTest` |
| Rule in `Domain`, such as value parsing or configuration validation | Unit test | `UnitTests` |
| Limit, such as devices per home | End-to-end test with low limits | `LimitsEndTests` |
| Behaviour that needs a real broker | End-to-end test with MQTT | `MqttEndTest` |
| MQTT client itself | Integration test | `MqttIntegrationTests` |
| Database migrator | Integration test with PostgreSQL | `IntegrationTests` |
| Reference between projects | Covered by the architecture tests | `ArchitectureTests` |
| New or changed endpoint, in addition to its end-to-end test | Environment test against a running environment, see [Environment tests](#environment-tests) | `EnvironmentTests` |

Do not write unit tests for endpoints or handlers; see
[ADR 0005](../adr/0005-test-handlers-through-the-api.md).

## How to write it

- Put `[Trait("Collection", "...")]` on every test class. CI and the pre-push hook select tests
  by it, so a class without it never runs there.
- Extend `BaseFeatureTest` in an end-to-end test. It has helpers that sign users in and create
  homes, devices, operations and widgets. Example:
  [GetWidgetTest](../../test/Modules/Senswave.EndTests/Devices/Widgets/GetWidgetTest.cs).
- Put an end-to-end test in `Senswave.EndTests`, in the folder of its module. Put it in
  `Senswave.MqttEndTests` only when it needs a real MQTT broker.
- Wait for a condition, not for a fixed time: use `Wait.Until` / `Wait.For` from
  `Senswave.TestInfrastructure.Helpers`, `WaitForConsumed` / `WaitForPublished` on the MassTransit
  test harness, or `LiveUpdatesRecorder.WaitFor` for SignalR events. Do not add `Task.Delay`.
- Create new data in each test. All tests of a project share one database.
- Each test class has its own host, but all hosts share the database and the email mock. A
  background worker of any host can process data that your test created, so set up mocks for a
  unique value, such as the test's own email, and wait for the result instead of switching a worker
  off. `UpdateSetting` changes the configuration of your test's host only.
- The test environments turn off the rate limiter and the telemetry export, because both keep
  finished hosts in memory and CI runs out of it. ASP.NET Core never disposes the limiter. Only a
  test of the limiter turns it on, in its own host: see `CreateHostWithDefaultRateLimits` in
  `LimitFeatureTest`.
- For an endpoint, cover no login (401), a stranger, a person with shared access, the successful
  case and each error it returns. A stranger gets 404 with the same errors as for a missing id. A person
  who sees the resource but lacks the right gets 403 `AccessDenied`.
- Split the test body with `// Arrange`, `// Act` and `// Assert`.
- The target is 70% code coverage.

## Environment tests

`test/Presentation/Senswave.Presentation.Api.EndTests` tests a running environment from the
outside: the Docker Compose environment, a local one, staging or production. It has no reference to
`src`, so a test cannot read the database or a service of the API. The reasons are in
[ADR 0013](../adr/0013-black-box-environment-tests.md). The table of endpoints and their tests is
in [environment tests coverage](environment-tests-coverage.md).

Rules:

- Use only what a client can use: HTTP, MQTT from the outside, and SignalR.
- Extend `EnvironmentTest`, and put `[Trait("Collection", "EnvironmentTests")]` on the class. The
  three accounts are signed in once by the fixture. A test does not sign in, except the tests of
  the sign-in itself.
- The three accounts take the roles owner, guest and intruder in turn: each test class gets the
  next rotation, because the API limits the requests of each account. Use `Owner`, `Guest` and
  `Intruder` for the clients, and `OwnerSession`, `GuestSession` and `IntruderSession` for the
  account of a role. Never read an account from the settings. A class that needs the same account
  in the same role in every run, such as the upgrade test, overrides `Roles`.
- Make names with `NewName`. They start with the run prefix, so the cleaning can find them.
- Create resources through the helpers (`CreateHome`, `CreateRoom`, `ShareHome`), so the tracker
  deletes them, also when the test fails. A resource without the prefix is never deleted.
- MQTT: `CreateBroker` makes a broker that points to the test broker, as the worker sees it, and
  the tracker stops its client and deletes it. `StartClient` starts the MQTT client of the worker
  and waits until it is connected. `MqttDevice` is a device that connects to the test broker from
  the machine of the test, and publishes or waits for a message. `NewTopic` makes a topic under
  `SENSWAVE_MQTT_TOPIC_PREFIX`. Wait for a message or a state with `Poll.Until`, never with a fixed
  delay.
- Devices: `CreateDeviceHome` makes a broker, a home with a room and the broker as its data source,
  and starts the client when asked. `CreateDevice`, `CreateOperation` (and `CreateBooleanOperation`,
  `CreateNumberOperation`), `CreateWidget` and `CreateDashboard` create in it, and `SetSwitchTile`
  gives the device a Switch tile on an operation. `ShareDevice` gives a friend of the home access to
  one device. `StartClientAndWaitForSubscriptions` starts the client after the operations exist
  and waits until the worker has subscribed to their topics; a test in which the device publishes
  needs it.
- Each device, operation, widget, dashboard, tile and automation has its own tracker entry. Create a
  resource after the one it depends on, and the tracker deletes it first. A test may delete one of them
  earlier, because the tracker accepts 404. Deleting an operation also deletes its widgets and resets the
  tile that uses it. Deleting a device also deletes its operations, widgets, dashboards and sharings.
  Deleting a home also deletes its devices and automations.
- Live updates: `LiveUpdatesClient` connects to the hub with the token of a session, `Initialize`
  joins a home (create the devices first: the hub joins the devices the home has at that moment),
  and `WaitFor` waits for an update of a type. The hub allows 5 `Initialize` calls in 30 seconds on
  one connection.
- A broker address (url and port) is unique across all accounts: a second broker with the same
  address gets 409. So a scenario holds at most one broker (an account may have 2), and the tests
  of one environment must not run in parallel. The upgrade data set has its own broker under a
  second name of the same test broker (`SENSWAVE_MQTT_UPGRADE_HOST_FOR_WORKER`). Without that name it uses the same address, and the
  other tests may only run after `Phase=AfterUpgrade` has deleted the data set.
- A test that changes the state of an account restores it.
- Tests must work with the production rate limits and with accounts that other runs also use. The
  HTTP client waits and sends a request again after a 429 answer. Never raise a limit for the tests.
- Mark a test with `[Trait("Phase", "BeforeUpgrade")]` when it creates the upgrade data set, and
  with `[Trait("Phase", "AfterUpgrade")]` when it checks it. A `BeforeUpgrade` test may call only
  endpoints that the published version has, so data for a new endpoint joins the upgrade data set
  one pull request later.
- Mark a test with `[Trait("Requires", "Mailbox")]` when it needs a mailbox, such as registration.
- A new endpoint gets a row in the coverage table and an environment test in the same pull
  request. An endpoint counts as covered when a test calls it and asserts on the answer.

To run them on the local Docker Compose environment, start it as described in the
[setup guide](../setup.md#environment-tests), then:

```powershell
dotnet test test/Presentation/Senswave.Presentation.Api.EndTests --filter "Collection=EnvironmentTests&Phase!=BeforeUpgrade&Phase!=AfterUpgrade"
```

A full run takes about 10 minutes, and most of that time is waiting on the rate limit of the IP
address. The two upgrade phases are not part of this command. Run them as two separate commands,
in this order, with the environment upgraded in between: first `--filter "Phase=BeforeUpgrade"`,
then `--filter "Phase=AfterUpgrade"` (or the filter of CI). For an environment without a mailbox, use:

```powershell
dotnet test test/Presentation/Senswave.Presentation.Api.EndTests --filter "Collection=EnvironmentTests&Phase!=BeforeUpgrade&Phase!=AfterUpgrade&Requires!=Mailbox"
```

CI runs these tests in `ci-environment.yaml`; see [Tools and CI](tooling.md#github-actions).

## What to run

| When | What |
|------|------|
| After each change | `dotnet build Senswave.slnx`, then the unit and architecture tests |
| Before you hand over the change | [Affected](workflow.md#5-test) end-to-end tests, chosen with a filter |
| After the user has reviewed the change, or when they ask | All end-to-end tests of the changed module |
| On a pull request | CI runs everything |

End-to-end tests are slow and need Docker. When you have not run the tests you wrote, say so.
Commands are in the [setup guide](../setup.md#5-run-the-tests).

Each test host gets its own RabbitMQ virtual host, so test classes that run in parallel do not
take each other's messages.

To measure coverage:

```powershell
dotnet-coverage collect "dotnet test" -f cobertura -o coverage.cobertura.xml
reportgenerator -reports:coverage.cobertura.xml -targetdir:coverage-report -reporttypes:Html
```
