# Setup guide

This guide takes you from an empty computer to a running backend and passing tests, then
explains how a change reaches staging and production.

1. [Install the tools](#1-install-the-tools)
2. [Get the code](#2-get-the-code)
3. [Start everything in Docker](#3-start-everything-in-docker)
4. [Run the API from source](#4-run-the-api-from-source)
5. [Run the tests](#5-run-the-tests)
6. [Deploy](#6-deploy)
7. [Fix common problems](#7-fix-common-problems)

Commands are for PowerShell and run from the repository root unless stated otherwise.

## 1. Install the tools

| Tool | Version | What it is for |
|------|---------|----------------|
| [Git](https://git-scm.com) | any recent | Code and the pre-push check |
| [.NET SDK](https://dotnet.microsoft.com/download) | 10.0 | Building, running and testing |
| [Docker Desktop](https://www.docker.com/products/docker-desktop/) or Docker Engine | with Compose v2 | Local environment, integration and end-to-end tests |
| `dotnet-ef` | 10.x | Only for database migrations: `dotnet tool install -g dotnet-ef` |

Check the result:

```powershell
dotnet --version         # 10.0.x
docker compose version   # v2.x
```

## 2. Get the code

```powershell
git clone https://github.com/SenswaveLabs/Release-Backend.git
cd Release-Backend
git config core.hooksPath .githooks
dotnet build Senswave.slnx
```

The `git config` line turns on the pre-push check. Git does not turn on hooks by itself, so run
it once in every clone. From then on, each `git push` builds the solution and runs the unit
tests, and is blocked if either fails.

The check uses the files in your working directory, including changes you have not committed.
To skip it for one push, use `git push --no-verify`.

## 3. Start everything in Docker

This is the quickest way to get a working backend, for example for the mobile app.

```powershell
cd docker
Copy-Item .env.template .env      # macOS/Linux: cp .env.template .env
docker compose up -d --build
```

The first build takes several minutes. Then open <http://localhost:7070/api/version>. It
should show a version such as `{"version":"1.0.0"}`.

| Address | What is there |
|---------|---------------|
| `http://localhost:7070` | API |
| `http://localhost:7001/api/health` | API health |
| `localhost:7002` | PostgreSQL |
| `http://localhost:7004` | RabbitMQ management |
| `http://localhost:7006` | Traces and logs (Aspire dashboard). The login link is in `docker logs Senswave.Telemetry` |
| `http://localhost:7777` | Emails sent by the API |
| `localhost:7007` | MQTT broker (Mosquitto) |

The seed container creates test accounts for local use. CI does not run it:

| Email | Password | Starts with |
|-------|----------|-------------|
| `user@gmail.com` | `User123456!` | a broker, home, devices and automations |
| `user1@gmail.com` | `User123456!` | nothing |
| `admin@gmail.com` | `Admin123456!` | nothing, admin role |

To use Swagger at `http://localhost:7070/swagger`, set `ASPNETCORE_ENVIRONMENT=Development` in
`docker/.env` and run `docker compose up -d` again.

Stop the environment with `docker compose down`. Add `--volumes` to also delete the database.

Ports and passwords are in `docker/.env`. Never commit that file. For HTTPS, see
[Running Docker](../docker/README.md).

## 4. Run the API from source

Use this when you want to debug or change code often. Docker runs only the database and the
helper services.

1. In `docker/.env`, set the ports that the launch profile expects:

   ```ini
   DATABASE_PORT=5432
   SMTP_EXTERNAL=6065
   TELEMETRY_OTLP_GRPC_PORT=18888
   ```

2. Start the services:

   ```powershell
   cd docker
   docker compose up -d senswave.database senswave.mail senswave.telemetry
   cd ..
   ```

3. Start the API:

   ```powershell
   dotnet run --project src/Presentation/Senswave.Presentation.Api --launch-profile "Single Deployment - Local Development"
   ```

Open <http://localhost:8080/swagger>. The API applies database migrations when it starts. In
this profile, messages stay in memory, so you need neither RabbitMQ nor the separate worker.

Store secrets, such as the Google client secret, outside the repository:

```powershell
dotnet user-secrets set "Modules:Users:Auth:Google:ClientSecret" "<value>" --project src/Presentation/Senswave.Presentation.Api
```

## 5. Run the tests

| Kind | What it checks | Needs Docker | Command |
|------|----------------|--------------|---------|
| Unit | Domain logic | no | `dotnet test Senswave.slnx --filter "Collection=UnitTests"` |
| Architecture | References between projects | no | `dotnet test Senswave.slnx --filter "Collection=ArchitectureTests"` |
| Integration | MQTT clients with a real broker | yes | `dotnet test Senswave.slnx --filter "Collection=MqttIntegrationTests"` |
| End-to-end | The API over HTTP | yes | `dotnet test Senswave.slnx --filter "Collection=EndTest"` |
| End-to-end, MQTT | The API with a real broker | yes | `dotnet test Senswave.slnx --filter "Collection=MqttEndTest"` |
| End-to-end, limits | Limits such as homes per user | yes | `dotnet test Senswave.slnx --filter "Collection=LimitsEndTests"` |

Tests that need Docker start and remove their own containers. You do not need to start the
environment from step 3; Docker only has to be running.

End-to-end tests live in two projects, split by the environment they need:

| Project | Tests | Containers |
|---------|-------|------------|
| `test/Modules/Senswave.EndTests` | API, live updates (SignalR), limits | PostgreSQL, RabbitMQ |
| `test/Modules/Senswave.MqttEndTests` | Everything that needs a real MQTT broker | PostgreSQL, RabbitMQ, Mosquitto |

Each project has a folder per module. While you work, run one module or one class:

```powershell
dotnet test test/Modules/Senswave.EndTests --filter "FullyQualifiedName~Senswave.EndTests.Devices"
dotnet test test/Modules/Senswave.EndTests --filter "FullyQualifiedName~GetWidgetTest"
```

Visual Studio, Rider and other test runners work too.

### Environment tests

These tests check a running environment from the outside, through HTTP only. They do not start
containers. Use the local Docker Compose environment from step 3, or any other environment.

| Kind | What it checks | Needs a running environment | Command |
|------|----------------|-----------------------------|---------|
| Environment | The API of a running environment, and an upgrade between two versions | yes | `dotnet test test/Presentation/Senswave.Presentation.Api.EndTests --filter "Collection=EnvironmentTests&Phase!=BeforeUpgrade&Phase!=AfterUpgrade"` |

On the local environment:

1. Start it: `docker compose up -d --build` in `docker`. The tests wait until the API is healthy.
2. Copy `test/Presentation/Senswave.Presentation.Api.EndTests/environment.env.template` to
   `environment.env` in the same folder. The template holds the values of the local environment,
   and git ignores `environment.env`.
3. Run the command above. The tests create the three accounts when they do not exist, because the
   local environment has a mailbox (smtp4dev).

On another environment, set the variables below in the shell or in `environment.env`. A variable in
the shell wins over the file.

| Variable | Meaning |
|----------|---------|
| `SENSWAVE_API_URL` | Address of the API. Required |
| `SENSWAVE_HEALTH_URL` | Health endpoint, which has its own port. Optional; without it the tests wait for `api/version` |
| `SENSWAVE_OWNER_EMAIL`, `SENSWAVE_OWNER_PASSWORD` | The owner account. Required |
| `SENSWAVE_GUEST_EMAIL`, `SENSWAVE_GUEST_PASSWORD` | The account that receives sharings. Required |
| `SENSWAVE_INTRUDER_EMAIL`, `SENSWAVE_INTRUDER_PASSWORD` | The account without access. Required |
| `SENSWAVE_MAILBOX_URL` | API of smtp4dev. Empty means that no mailbox exists |
| `SENSWAVE_RUN_PREFIX` | Prefix of the resources of ordinary tests. Default `e2e-run-` |
| `SENSWAVE_UPGRADE_PREFIX` | Prefix of the upgrade data set. Default `e2e-upgrade-` |
| `SENSWAVE_READY_TIMEOUT_SECONDS` | How long to wait for the environment to be ready. Default 180 |
| `SENSWAVE_MQTT_HOST_FOR_WORKER`, `SENSWAVE_MQTT_PORT_FOR_WORKER` | Address of the MQTT broker as the worker of the environment reaches it. The tests write it into the brokers they create. Required |
| `SENSWAVE_MQTT_HOST_FOR_TESTS`, `SENSWAVE_MQTT_PORT_FOR_TESTS` | Address of the same broker as the machine that runs the tests reaches it. Required |
| `SENSWAVE_MQTT_USERNAME`, `SENSWAVE_MQTT_PASSWORD` | Credentials of the broker, used by the worker and by the tests. Required |
| `SENSWAVE_MQTT_UPGRADE_HOST_FOR_WORKER` | A second name of the same broker for the upgrade data set, because the API allows one broker for each address. Different from the host above. Needed only for the two upgrade phases |
| `SENSWAVE_MQTT_TOPIC_PREFIX` | Prefix of the topics of the tests. Default `e2e/` |

The MQTT broker has two addresses because two programs reach it. On the local environment the
worker is in the Docker network and uses `mqtt:1883`, and the tests use `localhost:7007`; the second
name `mqtt-upgrade` is a network alias of the `senswave.mqtt` service in `docker/docker-compose.yml`.
On another environment (staging, production) the broker must be reachable from the worker of that
environment under the "for worker" address, and from the machine that runs the tests under the
"for tests" address. The address must belong to the tests: no real user may use it, because a
broker address is unique across all accounts and a second broker with it gets 409. The tests start
MQTT clients of the worker and publish to the broker, so use a broker made for tests.

The three accounts must be accounts made for tests. The tests delete the homes and other
resources whose names start with the prefixes, on these accounts. Never use the account of a real
person. Without a mailbox each account must already exist, with a confirmed email and the right
password, and the tests with the trait `Requires=Mailbox` must be left out; the filter for that is in
[testing](agents/testing.md#environment-tests).

The upgrade test runs the tests with `Phase=BeforeUpgrade` on one version, replaces the version
without removing the database, and runs the rest. The two phases are two separate commands, never
one run. To try it locally, start the published images with
`docker compose -f docker-compose.yml -f docker-compose.latest.yml up -d`, run
`--filter "Phase=BeforeUpgrade"`, build and start the branch with `docker compose up -d --build`,
then run `--filter "Phase=AfterUpgrade"` (or the filter of CI,
`Collection=EnvironmentTests&Phase!=BeforeUpgrade`).

Every pull request runs the unit, architecture, integration and end-to-end kinds in GitHub Actions
(`ci.yaml`). A pull request to `main` also runs the upgrade and environment tests
(`ci-environment.yaml`). Neither runs the seed.

## 6. Deploy

| Where | When | What is deployed | Workflow |
|-------|------|------------------|----------|
| Staging | on every merge to `main` | API and worker images | [staging-deploy.yml](../.github/workflows/staging-deploy.yml) |
| Production API | when a GitHub release is published, or manually with a release tag | API only | [prod-deploy.yml](../.github/workflows/prod-deploy.yml) |
| Production worker | manually with a release tag | Worker only | [prod-worker-deploy.yml](../.github/workflows/prod-worker-deploy.yml) |

The worker keeps the MQTT connections open, so it is deployed separately. When a release
changes the worker or the messages it exchanges with the API, deploy both.

### Release to production

1. Check that the change works on staging.
2. Publish a GitHub release with a new version tag, for example `v1.2.3`. This deploys the API.
3. If the worker changed, run **Production - Deploy Senswave DataSource Worker** in GitHub
   Actions with the same tag.

The API workflow backs up the database, starts the new version and waits up to two minutes for
it to become healthy. If it does not, the workflow restores the database and the previous
version, then fails. Backups older than seven days are deleted.

### What the workflows need

All deployments run on a self-hosted GitHub runner that has Docker, an image registry at
`localhost:5000` and SSH access to the production server.

| GitHub setting | Type | Value |
|----------------|------|-------|
| `PORTAINER_STAGING_API_WEBHOOK_URL` | secret | Webhook that updates staging |
| `VPS_HOST`, `VPS_USER` | secret | Production server address and user |
| `VPS_SSH_PORT` | secret | Optional, 22 by default |
| `VPS_SSH_KEY_PATH` | variable | Path of the SSH private key on the runner |

The production server has no image registry, so the workflows copy each image to it as a file.
The server needs these files in `/opt/senswave-api`:

| File | Content |
|------|---------|
| `docker-compose.yml` | The services and container names below |
| `.env` | Application settings, including `PostgreSql__Database` and `PostgreSql__Username` |
| `.backup-passphrase` | Password that encrypts database backups. Keep a copy elsewhere: without it, backups cannot be restored |

The workflows depend on these names:

| Service | Image | Container |
|---------|-------|-----------|
| `senswave.api` | `senswave-api:${IMAGE_TAG:-latest}` | `Senswave.Api.Production`, with a health check |
| `senswave.datasource.worker` | `senswave-data-source-worker:${IMAGE_TAG:-latest}` | `Senswave.DataSource.Worker.Production` |
| the database | PostgreSQL | `Senswave.Database.Production` |

## 7. Fix common problems

| What you see | What to do |
|--------------|------------|
| `Verify Docker daemon access...` in a test | Start Docker. If it runs, pull `postgres:17.6` and `rabbitmq:4.1.3-management`, because the first download can exceed the time limit |
| `port is already allocated` | Change that port in `docker/.env` |
| Build fails because a `.dll` is used by another process | Stop the API you started from source |
| `A compatible .NET SDK was not found` | Install the .NET 10 SDK; `global.json` requires it |
| The API stops right after the start | Check in its log that it can reach PostgreSQL on the expected port |
| The pre-push check does not run | Run `git config core.hooksPath`. It should print `.githooks` |
