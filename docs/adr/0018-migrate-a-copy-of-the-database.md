# 0018. Migrate a copy of the database in a separate container

- **Status:** Proposed
- **Date:** 2026-12-29
- **Related:** [issue #104](https://github.com/SenswaveLabs/backend/issues/104),
  [issue #213](https://github.com/SenswaveLabs/backend/issues/213),
  [ADR 0013](0013-black-box-environment-tests.md)

## Context

The API migrated the database when it started and cancelled the migrations after 20 seconds. Each
of the five modules has its own `DbContext`, so a failure between two modules left the database
half migrated, and neither the old nor the new version was sure to work with it.

## Decision

`Senswave.Presentation.Migrator` migrates the database and stops. It runs before the API, from the
public image `senswave-migrator`. The API never migrates.

- `DatabaseMigrator` closes the database for connections, copies it with
  `CREATE DATABASE ... TEMPLATE`, migrates the copy, and swaps the two names in one transaction.
- When a migration fails, it drops the copy, opens the old database again and ends with code 1.
- The old database stays as `<name>_backup` until the next migration.
- Without pending migrations it changes nothing, so it can run before every start.
- A second migrator for the same database fails at once, because of a PostgreSQL advisory lock.
- The roles are part of a migration. The API still writes the legal documents, which come from its
  own files.

## Alternatives considered

- **`pg_dump` before and `pg_restore` after a failure.** The .NET image offers client 16, which
  refuses to dump server 18. A container killed in the middle leaves the database half migrated.
- **One transaction for all modules.** The contexts open their own connections and would have to
  share one. It also leaves no backup after a success.

## Consequences

- A failed migration cannot damage the data, and the old version can keep running.
- The database is not available while the migrator copies and migrates it. When the migrator is
  killed or PostgreSQL stops at that time, the database can stay closed until the migrator runs
  again.
- The server needs disk space for up to three databases, and the database user must be allowed to
  create databases.
- `<name>_backup` is on the same server, so it does not replace an offsite backup. Going back to it
  loses everything written after the migration.
- Settings and rights that were set on the database itself, not on its tables, are not copied.
- The migrator sends logs, traces and metrics as `senswave.migrator`. It keeps every trace, unlike
  [ADR 0014](0014-sampled-traces-and-module-metrics.md), because it runs only once for each update.
- A new `DbContext` must be added to `DatabaseMigrator`.
- Whoever starts the API must run the migrator first. In production it must finish before Compose
  replaces the API: with `depends_on`, Compose removes the old API before the migrator ends.
