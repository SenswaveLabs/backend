# Overview

- Senswave is Smart Home platform for DIY devices 
- User defines DataSources that send the data to system sytem is responsible for parsing and storing this data
- System allows to create configuratble UI with widget and dashboards
- Operations define Device functions 
- User aggregates Devices in Homes and rooms
- Homes can be shared with different level of permissions - RBAC
- Users can create Automations in home as automatic operation to invoke when something happens

## Read only what the task needs

| When the task involves | Read |
| --- | --- |
| Adding or changing code, endpoints, migrations, messages or tests | [Development rules](docs/development.md) |
| Setting up a computer, running the backend, test commands or deployment | [Setup guide](docs/setup.md) |
| Docker ports, HTTPS or environment variables | [Running Docker](docker/README.md) |

Keep these documents current in the same commit as the change they describe.

## Code

- using .NET 10
- using Minmal Api
- modular monolit repository 
- corss-cutting concerns are in  - `src/Shared`
- modules with functions are at `src/Modules`
- projects with containers are in - `src/Presentation`
- Senswave can be configured to work with RabbitMq or In Memory Database
- Senswave uses PostgreSQL as database
- Currently External Cache is not used
- Solution Should support HA in the future for main processing parts
- you should consider introducing OpenTelemetry in custom code.

## Development

- always verify build at level of the `Senswave.sln`
- for changes in module at least run test from this module
- use `dotnet build` for building code
- use `dotnet test` for testing code and always run all test in module you make changes
- use to get coverage `dotnet-coverage collect "dotnet test" -f cobertura -o coverage.cobertura.xml`
- use to get coverate report `reportgenerator -reports:coverage.cobertura.xml -targetdir:coverage-report -reporttypes:Html`

### Tools

Run commands from the repository root.

| Tool | Why | How |
| --- | --- | --- |
| `dotnet build` | Proves that all modules still compile together | `dotnet build Senswave.sln` |
| `dotnet test` | Runs tests; select the kind with the `Collection` trait | `dotnet test Senswave.sln --filter "Collection=UnitTests"`, other kinds in the [setup guide](docs/setup.md#5-run-the-tests) |
| Docker | Integration and end tests start their own containers (Testcontainers) | Must be running. Do not stop or remove containers you did not start |
| Docker Compose | Full local environment with seeded accounts | `docker compose up -d --build` in `docker`. Never use `down --volumes` without permission, it deletes the local database |
| `dotnet ef` | Creates migrations; never write or edit them by hand when the tool can do it | Command in the [development rules](docs/development.md#work-with-the-database) |
| Swagger | Shows the real API contract of the running code | `/swagger`, only in the `Development` environment |
| `gh` | Reads issues, pull requests and CI results of `SenswaveLabs/Release-Backend` | `gh issue view <number> --json title,body,comments` |
| Pre-push hook | Quick check before code leaves the computer: build and unit tests | `git config core.hooksPath .githooks`, once per clone. Do not skip it with `--no-verify` unless the user asks |
| `dotnet-coverage`, `reportgenerator` | Measure code coverage | Commands above |

### Development Environment Setup

- use `dotnent dev-certs https -t` to generate and accept certificates for developments
- use `dotnet user-secrets init` to initialize storing secrets
- use `dotnet user-secrets set "Modules:Users:Auth:Google:ClientSecret" "<value>"` for adding secret

### Development Module Conventions

- Module is splited mainly into 4 projects
    - Domain 
        - contains base models like entities, service interfaces, repositories interfaces
        - implements basic business logic for complex modules
    - Application 
        - main bussines logic is implemented here splited into folders with feature names
        - contains service implementations, features handlers using Mediator pattern
        - uses validation based on FluentValidatin
    - Infrastructure 
        - contains database mode definition repositories 
        - ocassional services implementations 
        - contains cross module communication implementation basing on MassTransit
    - Api 
        - REST service definitions
        - dtos models for transporting with extensions for parsing responses
        - uses IMediator to create requests for business flows

### Testing Instructions

- tests are in `test`
- modules tests are in `test/Modules`
- shared logic tests are in `test/Shared`
- Final Api tests are in `test/Presentation`
- tests are splitted by modules
- there are 3 types of tests 
    - `Unit` - testing certain functions with minimal setup
    - `Integration` - testing functionalites requiring containers
    - `End` - API tests for Modules
- code coverage target is `70%`
- no unit tests for endpoints or feature handlers - cover them with `End` tests through the API
- unit tests are only for domain logic, e.g. operations, widgets and dashboards (value parsing, configuration validation, layout rules)

### API Contract Guidelines

- REST request DTOs (`*Request` classes in `Api` projects) represent a public contract — existing fields must never be renamed or removed, only new fields can be added
- When application commands evolve (e.g. renamed fields), map old DTO field names to new command field names in the `*Extensions` mapping class

### Code style Guidelines

- use `.editorconfig` suggestions

### Security

- don't use new libraries without permission
- don't update libraries by the way

## Integration

### Pull Requests

- if tests fail notify
- don't merge on your own
- merge request tile examples
    - `fix: <info>` - for fixing a bug
    - `feat: <info>` - for new features
    - `chore: <info>` - for maintenance tasks

### Github Workflows

- `dev-tests.yaml` - testing solution, docker build with every pull request
- `staging-deploy.yml` - after merging to main automatically updates staging server
- `prod-worker-deploy.yml` - builds and deploys worker to production
- `prod-deploy.yml` - builds and deploys api to production 

### Production Updates

- production updates are created only manually with strict versioning