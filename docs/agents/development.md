# Development rules

Simple rules taken from the existing code. Follow them in new code. Some older files differ;
do not copy those differences and do not rewrite old files only to match.

## Where code goes

Each module in `src/Modules` has up to four projects. Dependencies point towards the domain.

| Project | What belongs there | Senswave projects it may use |
|---------|--------------------|-----------------|
| `Domain` | Entities, business rules, options, repository and service interfaces | shared projects |
| `Application` | One folder per feature with its handler, plus services that use only interfaces | Domain |
| `Infrastructure` | `DbContext`, migrations, repositories, message consumers, services that use the database, the message bus or MQTT | Domain, Application |
| `Api` | Endpoints, request and response models, module registration | the whole module |

The architecture tests check the Domain, Application and Infrastructure rows.

**Modules never reference each other.** They exchange messages defined in
`src/Shared/Senswave.Integration`:

- to ask another module for something, send a request with `IRequestClient<T>`;
- to announce a change, publish an event with `IPublishMessageBus` after the change is saved;
- to receive either, write an `IConsumer<T>` in `Infrastructure` and register it in the
  module's infrastructure extensions class.

**Code that saves data never publishes.** A repository saves and returns what changed; the handler,
consumer or service that called it publishes the events after the save succeeded, and publishes
nothing when it failed. A lost event is acceptable, an event about a change that was not stored is
not. The architecture tests check this; see [ADR 0010](../adr/0010-publish-events-after-the-save.md).

## Add an endpoint

Use [GetWidget](../../src/Modules/Devices/Senswave.Devices.Application/Widgets/Features/GetWidget) as
an example. For a feature called `GetWidget`:

| File | Project | Role |
|------|---------|------|
| `GetWidgetQuery` (or `...Command` for a change) | Application | Input: `IQuery<T>` or `ICommand<T>` |
| `GetWidgetValidator` | Application | Checks the input with FluentValidation, runs automatically |
| `GetWidgetHandler` | Application | The work itself |
| `GetWidgetErrors` | Application | Errors this feature can return |
| `GetWidgetEndpoint` | Api | Route, authorization and documented status codes |
| `GetWidgetRequest`, `GetWidgetResponse` | Api | Public JSON contract |
| `GetWidgetExtensions` | Api | Maps between the contract and the application models |

Handlers, validators and endpoints are found automatically. Repositories, services and
consumers must be registered in the extensions class of their project.

Rules for endpoints:

- Keep them thin: build the query or command, send it with `IMediator`, map the result.
- Require `[Authorize(AuthenticationSchemes = "Identity.Bearer")]` unless the endpoint is
  public on purpose.
- Take the user from `IRequestContext`, never from the request.
- Return failures with `result.ToResultsDetails()`.
- Never return a domain entity; map it to a response.
- Do not rename or remove fields of an existing contract. For a breaking change, add a V2
  endpoint with `.MapToApiVersion(2)` and keep V1.

## Write a handler

1. Check access first, with the module's access service. A user without access to a resource
   gets the same "not found" as for a missing one.
2. Load the data and return an error if it is missing.
3. Check limits, taken from the module options, not from constants.
4. Do the work, save it and publish events.

Report expected problems with `Result`, not exceptions:

```csharp
if (widget is null)
    return Result<Widget>.Failure(GetWidgetErrors.WidgetNotFound);
```

- When something you called returns a failure, pass on its `Errors`. Do not replace them with
  a more general error.
- The error type sets the status code: `Validation` and `Failure` 400, `Forbidden` 403, `NotFound` 404,
  `Conflict` 409, `ServerError` 500.
- Accept a `CancellationToken` and pass it to every database and message call.
- Put rules about operations, widgets, tiles and dashboards in `Domain`, so that every feature
  shares them.

## Code style

`.editorconfig` sets the formatting and the style rules. The build checks them, and
`Directory.Build.props` turns every warning into an error; see
[ADR 0007](../adr/0007-build-enforces-code-style.md). Most problems can be fixed automatically:

```powershell
dotnet format Senswave.slnx --severity warn --exclude-diagnostics CS8618
```

Keep the exclusion. Without it, the tool makes every `DbSet` nullable and the build breaks.

Do not hide a warning with `#pragma` or `NoWarn`. When a rule does not fit the code, change it in
`.editorconfig` and write the reason next to it.

These rules describe the rest of the existing style.

**Files and types**

- Use file-scoped namespaces that match the folder. Put one type in each file.
- Take dependencies through a primary constructor and use its parameters directly, without copying
  them to fields.
- Make endpoints `internal sealed` and repositories `internal`.
- Put logic that needs a dependency, such as the message bus, a repository or options, in a class
  that is injected, not in a static class that takes the dependency as a parameter. Give the
  class an interface whenever its signature allows it and put the interface in `Domain`. An
  implementation that talks to the database, the message bus or another outside system is an
  `internal sealed` class in `Infrastructure`; handlers in `Application` use only its interface.
  Without an interface, inject the `internal sealed` class itself.
  The architecture tests check that classes in `Application`, other than handlers, do not use EF
  Core, MQTTnet or a type that publishes or sends messages. Asking another module with
  `IRequestClient` is still allowed there until
  [issue #277](https://github.com/SenswaveLabs/backend/issues/277) replaces it.
  Register it as scoped; use transient or singleton only when there is a reason, such as a
  singleton that keeps state for the whole process. Example:
  [SessionEventsPublisher](../../src/Modules/DataSource/Senswave.DataSources.Infrastructure/Brokers/Sessions/Services/SessionEventsPublisher.cs).
- Keep static classes for code without dependencies: registration extensions, mapping between
  the contract and the application models, and constants.
- Do not write a static helper class, such as `TriggerValue.ToComparable(value)`. Put the logic in
  the domain object that owns the data: a value object, an entity or a typed part such as
  `OperationTrigger`. When it fits no object, write extension methods and put them in the
  `Extensions` folder of the project. Example:
  [AutomationTriggerExtensions](../../src/Modules/Automations/Senswave.Automations.Domain/Extensions/AutomationTriggerExtensions.cs).
- Use a class with `{ get; set; }` properties for commands, queries, requests and responses. Use a
  record for messages in `Senswave.Integration`.
- Give properties a safe default: `string.Empty`, `[]` or `Guid.Empty`.

**Names**

- Name a type after its feature and role: `GetWidgetHandler`, `GetWidgetErrors`.
- Do not add `Async` to our own method names: `GetWidget`, not `GetWidgetAsync`.
- Write private static fields in `PascalCase` and other private fields in `_camelCase`.
- Keep existing misspelled names, such as `Subscribtion`, when they are part of a contract, message
  or database. Spell new names correctly.

**Methods**

- Handle failures first and return early. Do not nest the successful path.
- Do not return `null` to say that something is missing or did not happen. Return `Result` or
  `Result<T>` with a named error, so the caller sees the reason and cannot forget the check. Put
  the errors of one area in a static class, for example
  [AutomationRunErrors](../../src/Modules/Automations/Senswave.Automations.Domain/Runs/AutomationRunErrors.cs).
  This holds for new services, domain objects and new repository methods. Do not use `null` for
  "nothing to do" or "skipped" either: that is a failure with its own error.
- `null` is still correct for a value that is really optional, such as `DateTime? LastTriggeredAtUtc`
  or an optional field of a request, and inside one method, for example after `FirstOrDefault`.
  Older repositories return `null` for a missing row; when you change one, turn it to `Result`.
- Leave out braces only when the body is a single line. Put an empty line between steps.
- Use `var` for local variables and `is null` for null checks.
- Use `switch` expressions to map enums, and always handle the unknown value.
- Use collection expressions: `[]` and `[.. items]`.
- Use a named constant instead of an unexplained number.

**Comments**

- Write no comment by default. This includes `/// <summary>`: do not add one to a type, a member
  or a test when the name already says it.
- Write a comment only when both are true: the reason cannot be read from the code, and a person
  who does not know it will probably break something. Examples: the order in which rows are
  locked, a call that looks removable but is not, a framework behaviour that surprises, a rule
  that another module depends on.
- Explain why, not what. Keep it to one or two lines. A longer reason belongs in an ADR.
- Do not write comments that describe a change, such as "moved from" or "added for". That is
  what the commit message is for.
- Keep `// Arrange`, `// Act` and `// Assert` in tests.

A typical handler body:

```csharp
var canDisplay = await accessService.CanDisplay(request.UserId, request.WidgetId, cancellationToken);

if (!canDisplay)
    return Result<Widget>.Failure(canDisplay.Errors);

var widget = await repository.GetWidgetWithOperation(request.WidgetId, cancellationToken);

if (widget is null)
{
    logger.LogWarning("[WidgetId: {WidgetId}] Widget not found.", request.WidgetId);
    return Result<Widget>.Failure(GetWidgetErrors.WidgetNotFound);
}

return Result<Widget>.Success(widget);
```

## Work with the database

- Every module has its own `DbContext` and PostgreSQL schema. Never read another module's tables.
- Use separate query and command repositories. Read-only queries use `AsNoTracking()`.
- A repository method does one read or one write. When a use case needs several of them in one
  transaction, with rules between the steps, keep the steps in a service and the rules in the
  domain, and use the unit of work of the module for the transaction and the row locks
  ([ADR 0012](../adr/0012-unit-of-work-for-multi-step-transactions.md)).
- `Operation.Values` is empty until a repository loads the last value with `SelectLastValues`. A query
  whose result shows a value or presence must do that
  ([ADR 0017](../adr/0017-limit-the-history-of-operation-values.md)).
- Store dates in UTC: `timeProvider.GetUtcNow().UtcDateTime`. See [Read the clock](#read-the-clock).
- `Senswave.Presentation.Migrator` applies migrations before the API starts
  ([ADR 0018](../adr/0018-migrate-a-copy-of-the-database.md)). Add a new `DbContext` to its
  `DatabaseMigrator`. Never edit a migration that has been merged.

Add a migration, here for Devices:

```powershell
dotnet ef migrations add <Name> --project src/Modules/Devices/Senswave.Devices.Infrastructure --startup-project src/Presentation/Senswave.Presentation.Api --context DevicesContext
```

Review the generated migration before you merge: renames can be generated as drop and create,
which loses data.

## Read the clock

Read the current time only from an injected `TimeProvider`, never from `DateTime.UtcNow` or
`DateTimeOffset.UtcNow`. The hosts register `TimeProvider.System` once, in
`Senswave.Infrastructure`.

- Compare with the clock in the application, not in SQL: pass `now` as a parameter to the query, so
  that tests can move time.
- Rules in `Domain` take `now` as a parameter instead of a `TimeProvider`. Domain services that a
  factory builds from DI, such as the operation types of `OperationFactory`, take the `TimeProvider`.
- Do not set `CreatedAtUtc` or `UpdatedAtUtc`. `AuditTimestampsInterceptor` sets them from the
  `TimeProvider` when changes are saved, and an update never changes `CreatedAtUtc`.
- Set `OccurredAtUtc` of an integration event from the `TimeProvider` where the event is made. The
  property is `required`, so the compiler shows a missing date.
- Wait with `Task.Delay(delay, timeProvider, cancellationToken)` and set timeouts with
  `new CancellationTokenSource(timeout, timeProvider)`.

In tests, move the clock instead of waiting:

- unit tests use `FakeTimeProvider` from `Microsoft.Extensions.TimeProvider.Testing`. Check both
  sides of a limit: one tick before and one tick after;
- end-to-end tests use `Time.Advance(...)`. `TestTimeProvider` is the real clock plus an offset, so
  tokens and background workers of the host keep running. The clock of a host stays moved for
  every test of the class, and all hosts share one database, so put such tests in their own class
  and use only users they create. Example: `InvitationExpiryTests`. Moving the clock past the
  access token lifetime signs the user out; sign in again after `Advance`, as in
  `AuditTimestampsTests`.

## Connect to a broker

The address of a broker comes from a user. Create every MQTT client with the injected
`IMqttClientAdapterFactory`: `mqttFactory.CreateMqttClient(adapterFactory)`. It resolves the host on
each connection, rejects addresses that are not public and connects to the address it checked. Never
call `CreateMqttClient()` without it in `src`.

## Log and trace

Every row has the same form. Everything up to `[Module: ...]` is added for you; you write the rest:

```
[14:03:07 WRN] [ReqId: 0HNABC:00000001] [TraceId: ecd2...] [User: 1] [Module: Homes] [HomeId: 2] Home sharing not found.
```

```csharp
logger.LogWarning("[HomeId: {HomeId}] Home sharing not found.", homeId);
```

- Put each value in its own `[Label: {Label}]`, then one plain sentence that ends with a period and has no
  values in it.
- Label and placeholder are the same `PascalCase` name: `HomeId`, `DeviceId`, `BrokerId`,
  `SessionId`. Use the name that other log calls already use.
- Do not write the request id, the trace id, the module, the time or the user who sent the request.
- Write the id of another person under a name that says who it is, such as `FriendId`. Write `UserId` only
  where nobody is signed in or the message names the user: sign-in, consumers and background jobs.
- Use `ILogger<T>` with the class that logs. The module comes from its namespace.
- `Error`: we failed, for example an exception. `Warning`: an expected problem, such as not found, no
  access or failed validation. `Information`: something changed or finished. `Debug`: details, and
  everything that happens for each device message.
- Pass a caught exception as the first argument, not its message in the text.
- Never log passwords, tokens, message bodies or descriptions of validation errors. Log error codes.
- Turn down a noisy class in `Serilog:MinimumLevel:Override` in `appsettings.json`, not in code.

To follow one request through all modules and the worker, search for its `ReqId`. In Grafana the same value
is the field `CorrelationId`, and the signed-in user is `CurrentUserId`. The API returns the `ReqId` in the
`X-Correlation-Id` header of each answer. A client can connect several requests by sending the same value
in this header.

Add a trace activity for work that OpenTelemetry does not cover by itself, such as MQTT; see
`IActivityProvider`.

## Add metrics

Each module has one `<Module>Metrics` class with a meter named after `SenswaveMeters`. See
[ADR 0014](../adr/0014-sampled-traces-and-module-metrics.md).

- A new meter gets a switch in `OpenTelemetryMetricsOptions`, on by default, and the programs add
  it only when the switch is on. A new module meter goes into `SenswaveMeterNames()`.
- Name instruments `senswave.<area>.<thing>` and give them a unit, such as `s` or `{action}`.
- Use attributes with a few fixed values: enums mapped by a `switch`, or the error code in
  `error.type` (`SenswaveMeters.ErrorType`). Never use ids, counts or free text as attributes.
- A gauge that needs the database goes into `StatisticsWorker` and `StatisticsMetrics` of the
  statistics worker program. Never query the database in a gauge callback or in the API.
- Record durations in seconds with `SenswaveMeters.DurationBuckets`.
- **Every new endpoint or consumer that sends a value to a device** adds a `DeviceActionSource`
  and records `DevicesMetrics.RecordAction`. `ActionService` already does this for its methods.
  Tell the people who keep the Grafana dashboard about the new source.

## Write tests and record decisions

Add tests in the same change: end-to-end tests for endpoints and handlers, unit tests for rules in
`Domain`. See [Testing](testing.md).

When a change makes a technical decision that others must follow, or that is hard to reverse, add a
[decision record](../adr/README.md#when-to-write-one).

## Before you open a pull request

1. Build the whole solution: `dotnet build Senswave.slnx`. It must have no errors.
2. Run the tests of the module you changed, including the end-to-end tests.
3. Start the title with `feat:`, `fix:` or `chore:`.
4. Do not add or update a package unless it was agreed. Versions live only in
   `Directory.Packages.props`.
