# AGENTS.md

Senswave is a smart home platform for people who build their own MQTT devices. This repository is
its backend: a REST API, live updates and a worker that keeps MQTT connections open. The mobile
app is its main client.

**Stack:** .NET 10, Minimal API, MediatR, FluentValidation, EF Core with PostgreSQL, MassTransit
with RabbitMQ or in memory, SignalR, OpenTelemetry, xUnit with Testcontainers.

**Shape:** a modular monolith. Modules are in `src/Modules`, shared code in `src/Shared`, runnable
programs in `src/Presentation`, tests in `test`.

## Every change includes

1. **Code** that follows the [development rules](docs/agents/development.md).
2. **Tests** in the same change: end-to-end for endpoints and handlers, unit for domain rules. See
   [testing](docs/agents/testing.md).
3. **An ADR** when the change makes a technical decision that others must follow or that is hard to
   reverse. See [when to write one](docs/adr/README.md#when-to-write-one).
4. **Updated documents** when the change makes one of them wrong.

Then run `dotnet build Senswave.sln` and the unit tests, and leave the changes for the user to
review. Run end-to-end tests after the review or when asked. Say what you did not run.

## Rules

- Commit, push and open pull requests only when the user asks. Never merge or release.
- Never rename or remove a field of an existing API contract.
- Modules never reference each other; they use messages from `src/Shared/Senswave.Integration`.
- Do not add or update packages without permission.
- Never put secrets in the repository.
- Follow `.editorconfig`.
- Titles of commits and pull requests start with `feat:`, `fix:` or `chore:`.

## Skills

Use these when they are installed:

| Skill | When |
|-------|------|
| `caveman` | Every chat reply. Code, commits, pull requests and documents use normal sentences |
| `superpowers` | Larger work: a new feature, a change in several modules, or a bug with an unknown cause |

For larger work with `superpowers`, go in this order: `brainstorming`, `writing-plans`,
`test-driven-development`, `verification-before-completion`. For a bug, start with
`systematic-debugging`. Skip them for small, clear edits. The rules in this file come first when a
skill says otherwise.

## Read only what the task needs

| When the task involves | Read |
|------------------------|------|
| Users, features, main concepts or permissions | [Product context](docs/agents/product.md) |
| Modules, data flow, the API contract or live updates | [Architecture and API](docs/agents/architecture.md) |
| Writing or changing code, code style, migrations or messages | [Development rules](docs/agents/development.md) |
| Writing or running tests | [Testing](docs/agents/testing.md) |
| Commands, Docker, secrets or CI | [Tools and CI](docs/agents/tooling.md) |
| Why something is built this way | [Decision records](docs/adr/README.md) |
| Setting up a computer or deploying | [Setup guide](docs/setup.md) |
