# AGENTS.md

Senswave is a smart home platform for people who build their own MQTT devices. This repository is
its backend: a REST API, live updates and a worker that keeps MQTT connections open. The mobile
app is its main client.

**Stack:** .NET 10, Minimal API, MediatR, FluentValidation, EF Core with PostgreSQL, MassTransit
with RabbitMQ or in memory, SignalR, OpenTelemetry, xUnit with Testcontainers.

**Shape:** a modular monolith. Modules are in `src/Modules`, shared code in `src/Shared`, runnable
programs in `src/Presentation`, tests in `test`.

## Workflow

1. **Research** the code, documents and decisions that the change touches.
2. **Ask** the user what the code cannot answer.
3. **Plan:** write a plan and wait for the user to approve it.
4. **Implement** the plan task by task with subagents.
5. **Test:** write tests, and run those that the change can affect.
6. **Hand over** the uncommitted changes for review.

Small, clear edits skip steps 2 and 3. Details are in the
[development workflow](docs/agents/workflow.md).

## Every change includes

1. **Code** that follows the [development rules](docs/agents/development.md).
2. **Tests** in the same change: end-to-end for endpoints and handlers, unit for domain rules. See
   [testing](docs/agents/testing.md).
3. **An ADR** when the change makes a technical decision that others must follow or that is hard to
   reverse. See [when to write one](docs/adr/README.md#when-to-write-one).
4. **Updated documents** when the change makes one of them wrong.

Then run `dotnet build Senswave.slnx`, the unit tests and the affected end-to-end tests, and leave
the changes for the user to review. Say what you did not run.

## Rules

- Commit, push and open pull requests only when the user asks. Never merge or release.
- Never rename or remove a field of an existing API contract.
- Modules never reference each other; they use messages from `src/Shared/Senswave.Integration`.
- Do not add or update packages without permission.
- Never put secrets in the repository.
- Follow `.editorconfig`. The build fails on every warning, so fix the cause instead of hiding it.
- Titles of commits and pull requests start with `feat:`, `fix:` or `chore:`.

## Skills

Use these when they are installed. [How to install them](docs/agents/tooling.md#skills).

| Skill | When |
|-------|------|
| `caveman` | Every chat reply. Code, commits, pull requests and documents use normal sentences |
| `superpowers` | The steps of the [workflow](docs/agents/workflow.md) |
| `dotnet/skills` | Writing C# code and tests. [Which one to use](docs/agents/workflow.md#skills-for-writing-code) |

The rules in this file come first when a skill says otherwise.

## Read only what the task needs

| When the task involves | Read |
|------------------------|------|
| Planning or doing more than a small edit | [Development workflow](docs/agents/workflow.md) |
| Users, features, main concepts or permissions | [Product context](docs/agents/product.md) |
| Modules, data flow, the API contract or live updates | [Architecture and API](docs/agents/architecture.md) |
| Writing or changing code, code style, migrations or messages | [Development rules](docs/agents/development.md) |
| Writing or running tests | [Testing](docs/agents/testing.md) |
| Commands, Docker, secrets or CI | [Tools and CI](docs/agents/tooling.md) |
| Why something is built this way | [Decision records](docs/adr/README.md) |
| Setting up a computer or deploying | [Setup guide](docs/setup.md) |
