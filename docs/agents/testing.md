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
| Reference between projects | Covered by the architecture tests | `ArchitectureTests` |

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
- For an endpoint, cover no login (401), a stranger (404), a person with shared access, the
  successful case and each error it returns.
- Split the test body with `// Arrange`, `// Act` and `// Assert`.
- The target is 70% code coverage.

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
