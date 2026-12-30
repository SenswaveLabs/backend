# Database migrator

Design for issue 104, "Database Migrator", and issue 213, "Update Prod to user migrator".

## Goal

Migrations run in their own public container before the API starts. When a migration fails, the
database and the version that runs now stay as they were. The API no longer runs migrations.

Today the API migrates when it starts. It cancels the migrations after 20 seconds, and a migration
that fails between two modules leaves the database half migrated. The production scripts also save
the new image tag before they know that the new version works.

## Decisions

| Topic | Decision |
|-------|----------|
| Protection of the data | Migrate a copy of the database, then swap the names |
| Copy | `CREATE DATABASE ... TEMPLATE`, so no PostgreSQL client is needed in the image |
| Rollback of a failed migration | Drop the copy. The original was never changed |
| Backup after a success | The old database stays as `senswave_backup` until the next migration |
| Role seeding and the legal check | Stay in the API. They are not migrations |
| Logs | Console only |
| Production | The maintainer adds the migrator by hand. It always uses the image `latest` |
| Packages | No new ones |

### Alternatives considered

- **`pg_dump` before, `pg_restore` after a failure.** The .NET base image offers client 16, which
  refuses to dump server 18.7. It needs another package source, and a container that is killed in
  the middle leaves the database half migrated.
- **One transaction for all modules.** Each of the five contexts opens its own connection, so they
  would have to change to share one. It also leaves no backup after a success.

## How the migrator works

The names use `senswave` as the example. They come from `PostgreSql__Database`. All steps on whole
databases run on a connection to the `postgres` database.

1. Create `senswave` when it does not exist, as `MigrateAsync` does today. Otherwise allow
   connections to it, in case an earlier run was killed while it was locked.
2. When no context has pending migrations, exit with code 0. Nothing is locked or copied.
3. Forbid new connections to `senswave` and close the open ones.
4. Drop a leftover `senswave_next`, then copy `senswave` to `senswave_next`.
5. Run the migrations of all five contexts on `senswave_next`.
6. Drop the old `senswave_backup`. In one transaction, rename `senswave` to `senswave_backup` and
   `senswave_next` to `senswave`. Exit with code 0.

When step 3, 4, 5 or 6 fails: allow connections to `senswave` again, drop `senswave_next`, log the
error and exit with code 1.

`senswave_backup` stays closed for connections, so nothing writes to it by accident.

Tested on PostgreSQL 18.7 with plain SQL: the lock, the copy with a session open, the swap in one
transaction, and the recovery after a killed run. The EF Core part is covered by the tests below.

## Code

New project `src/Presentation/Senswave.Presentation.Migrator` with three files:

- `Program.cs` reads the configuration, runs the migrator and returns the exit code.
- `DatabaseMigrator.cs` holds the steps above.
- `appsettings.json` has the same `PostgreSql` section as the other programs.

It references the five `Infrastructure` projects. The contexts need only `PostgreSqlOptions` and a
`TimeProvider`, so the migrator creates them directly:

```csharp
private static DbContext[] CreateContexts(IOptions<PostgreSqlOptions> options) =>
[
    new UsersContext(options, TimeProvider.System),
    new HomesContext(options, TimeProvider.System),
    new DataSourcesContext(options, TimeProvider.System),
    new DevicesContext(options, TimeProvider.System),
    new AutomationsContext(options, TimeProvider.System)
];
```

- Pooled connections of the migrator would block the copy and the rename, so it clears the Npgsql
  pools before both.
- The copy and the migrations have no command timeout.
- Database names are quoted, because the tests use names with capital letters.

Changes in existing code:

- `DatabaseContextInitializer` loses the loop with `MigrateAsync` and keeps the initializers.
- The three test environments run `DatabaseMigrator` before `DatabaseContextInitializer`. The
  end-to-end tests then use the same code as production.

An API that starts on an empty database fails at the legal check and stops, as it does today when
the database is not available.

## Docker and CI

| File | Change |
|------|--------|
| `src/Presentation/Senswave.Presentation.Migrator/Dockerfile` | New, like the statistics worker, without the log folder. Runs as `$APP_UID` |
| `docker/docker-compose.yml` | New service `senswave.migrator`, after a healthy database. The API and the statistics worker wait for `service_completed_successfully` |
| `docker/docker-compose.latest.yml` | The migrator uses the published image |
| `images-main.yaml`, `images-weekly.yaml`, `images-release.yaml` | New job for `senswave-migrator` |
| `images-cleanup.yaml` | New job for `senswave-migrator` |
| `ci-environment.yaml` | Builds the migrator of the branch and shows its log |

**Upgrade test.** The releases up to v1.1.2 have no migrator image, and their API migrates by
itself. The migrator of the branch must not run before them, because the test would then start from
the new schema. In `docker-compose.latest.yml` the image is
`${SENSWAVE_MIGRATOR_IMAGE:-ghcr.io/senswavelabs/senswave-migrator:${SENSWAVE_BASE_TAG:-latest}}`.
When the registry has no migrator for the chosen tag, the workflow sets the variable to
`hello-world`, which does nothing and exits with code 0. The fallback can be removed after the
first release with a migrator.

## Production, `infra` repository

The maintainer adds the migrator to production by hand. It always uses the image `latest`:

```yaml
  migrator:
    image: ghcr.io/senswavelabs/senswave-migrator:latest
    pull_policy: always
    profiles: [migrate]
    networks:
      - database
    env_file:
      - .env
```

`update.sh` and `update-api.sh` get one line, after the images are pulled and before the first tag
is saved in `.env`:

```sh
docker compose run --rm migrator
```

- The scripts use `set -e`, so they stop when the migrator fails. The old version keeps running.
- The line is needed in `update-api.sh`, because it starts the API with `--no-deps`, which skips
  every `depends_on`.
- The migrator is not a `depends_on` of the API. In a test, Compose removed the old API container
  before the migrator failed, and no API was left.
- `latest` can have migrations that an older API tag does not know. Deploy the API as `latest`, or
  as a release made from the newest commit of `main`.

The old API runs while the migrator works. Its requests fail while the database is locked. For a
few seconds after the swap it runs on the new schema.

### Rollback

| Situation | What to do |
|-----------|------------|
| The migration failed | Nothing. The old version still runs, and `.env` still has its tag |
| The migrator was killed, or PostgreSQL stopped while it worked | Run the migrator again. The database can be closed for connections until then |
| The new version is broken, and the old one works with the new schema | Run the script with the old tag. The migrator finds nothing to do, unless `main` has newer migrations |
| The new version is broken, and the old one needs the old schema | Stop the backend, swap the names back by hand, then start the old version. **Everything written after the update is lost** |

## Limits

- The disk needs space for up to three databases while the migrator runs: the original, the copy
  and the last backup. The production dump was about 272 KB in December 2026.
- `senswave_backup` is on the same server. It does not replace the nightly offsite backup.
- Settings made with `ALTER DATABASE ... SET` and rights granted on the database are not copied.
  Check that production has none before the first rollout.
- The database user must be allowed to create databases and close connections. Production uses
  `postgres`.
- Only one migrator may run at a time. The `prod-backend` concurrency group ensures this for
  GitHub Actions. Nothing stops a second run by hand on the server.

## Tests

New project `test/Presentation/Senswave.Presentation.Migrator.IntegrationTests` with a PostgreSQL
container and the trait `Collection=IntegrationTests`, which `ci.yaml` already runs.

| Test | Expected result |
|------|-----------------|
| Missing or empty database | All five schemas exist and no migration is pending |
| Database with data from an older migration | The data is there after the migration, and `senswave_backup` has the old schema |
| Second run | The database is the same one as before (same `oid`), so nothing was copied |
| Another session is open | The migration succeeds |
| A migration fails | Exit code 1. The data and the migration history are unchanged, the database accepts connections, and `senswave_next` does not exist |
| An earlier run was killed | The next run succeeds |

The failing migration needs no code only for tests: the test migrates to an older version and
creates a table that the next migration also wants to create.

The upgrade test in CI covers a real upgrade from the newest release. The change
in `infra` is not part of these tests.

## Documents

| Document | Change |
|----------|--------|
| New ADR 0018 | Migrate a copy of the database in a separate container |
| `docs/adr/0013-black-box-environment-tests.md` | The migrator migrates, not the API |
| `docs/agents/architecture.md` | The migrator in the list of programs |
| `docs/agents/development.md`, `docs/setup.md` | Run the migrator before the API when working from source |
| `docs/agents/tooling.md`, `docker/README.md` | The new image and service |

## Delivery

1. Pull request in `backend` for issue 104.
2. After the merge, a person checks that the package `senswave-migrator` is public in GHCR.
3. The maintainer adds the migrator to production (issue 213) **before** the next API update.
   After step 1, `latest` has an API that does not migrate.
4. A person publishes the release and runs "Prod - Backend".
