# Development rules

Simple rules taken from the existing code. Follow them in new code. Some older files differ;
do not copy those differences and do not rewrite old files only to match.

## Where code goes

Each module in `src/Modules` has up to four projects. Dependencies point towards the domain.

| Project | What belongs there | Senswave projects it may use |
|---------|--------------------|-----------------|
| `Domain` | Entities, business rules, options, repository and service interfaces | shared projects |
| `Application` | One folder per feature with its handler, plus service implementations | Domain |
| `Infrastructure` | `DbContext`, migrations, repositories, message consumers | Domain, Application |
| `Api` | Endpoints, request and response models, module registration | the whole module |

The architecture tests check the Domain, Application and Infrastructure rows.

**Modules never reference each other.** They exchange messages defined in
`src/Shared/Senswave.Integration`:

- to ask another module for something, send a request with `IRequestClient<T>`;
- to announce a change, publish an event with `IPublishMessageBus` after the change is saved;
- to receive either, write an `IConsumer<T>` in `Infrastructure` and register it in the
  module's infrastructure extensions class.

## Add an endpoint

Use [GetWidget](../src/Modules/Devices/Senswave.Devices.Application/Widgets/Features/GetWidget) as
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
- The error type sets the status code: `Validation` and `Failure` 400, `NotFound` 404,
  `Conflict` 409, `ServerError` 500.
- Accept a `CancellationToken` and pass it to every database and message call.
- Put rules about operations, widgets, tiles and dashboards in `Domain`, so that every feature
  shares them.

## Work with the database

- Every module has its own `DbContext` and PostgreSQL schema. Never read another module's tables.
- Use separate query and command repositories. Read-only queries use `AsNoTracking()`.
- Store dates in UTC: `DateTime.UtcNow`.
- The API applies migrations at startup. Never edit a migration that has been merged.

Add a migration, here for Devices:

```powershell
dotnet ef migrations add <Name> --project src/Modules/Devices/Senswave.Devices.Infrastructure --startup-project src/Presentation/Senswave.Presentation.Api --context DevicesContext
```

Review the generated migration before you merge: renames can be generated as drop and create,
which loses data.

## Log and trace

Use message templates with the identifiers first, not string interpolation:

```csharp
logger.LogWarning("[User: {userId}] [Widget: {widgetId}] Widget not found.", userId, widgetId);
```

Never log passwords, tokens or message bus credentials. Add a trace activity for work that
OpenTelemetry does not cover by itself, such as MQTT; see `IActivityProvider`.

## Write tests

| What you changed | Test to write |
|------------------|---------------|
| Endpoint, handler or repository | End-to-end test through the API |
| Rule in `Domain` | Unit test |
| MQTT client | Integration test |

- Put `[Trait("Collection", "...")]` on every test class. CI and the pre-push check select tests
  by it, so a class without it never runs there. The names are in the
  [setup guide](setup.md#5-run-the-tests).
- For an endpoint, cover: no login (401), a stranger (404), a user with a shared device or home,
  the successful case and each error it returns.
- End-to-end test classes extend `BaseFeatureTest`, which has helpers that create homes,
  devices, operations and widgets. Create new data in each test; the database is shared.

## Before you open a pull request

1. Build the whole solution: `dotnet build Senswave.sln`.
2. Run the tests of the module you changed.
3. Start the title with `feat:`, `fix:` or `chore:`.
4. Do not add or update a package unless it was agreed. Versions live only in
   `Directory.Packages.props`.
