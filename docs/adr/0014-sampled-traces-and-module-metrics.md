# 0014. Sample 1 % of traces and give each module its own metrics

- **Status:** Proposed
- **Date:** 2026-12-21
- **Related:** issue #286

## Context

Every trace was kept (`AlwaysOnSampler`), which costs too much once telemetry goes to Grafana Cloud.
Metrics covered only HTTP, the runtime and live updates, so nobody could see how many people use
the app, how many values they send to devices or what automations do. Grafana Cloud bills for
every active time series, so attributes with many values are expensive. Live updates already put
group and recipient counts into attributes.

## Decision

- Both programs use `ParentBasedSampler(TraceIdRatioBasedSampler)` with
  `Diagnostics:OpenTelemetry:TraceSampleRatio`, 0.01 by default. A trace continued in the worker
  follows the decision of the API.
- Each module creates its own meter named `Senswave.<Module>` (see `SenswaveMeters`) through
  `IMeterFactory`, in a `<Module>Metrics` class registered as a singleton.
- Every exported meter has a switch in `Diagnostics:OpenTelemetry:Metrics`
  (`OpenTelemetryMetricsOptions`), for example `Diagnostics__OpenTelemetry__Metrics__Devices=false`.
  The programs read the switches at startup, so a change needs a restart. All meters are on by
  default except MassTransit, whose counters and histograms for every consumer and message type
  make thousands of series. The statistics worker skips a module whose meter
  is off.
- Instruments are named `senswave.<area>.<thing>`. Attribute values come from a small, fixed set:
  enums mapped by a `switch`, or error codes in `error.type`. Ids, counts and free text are never
  attributes; counts go to a histogram.
- Gauges that need the database (registered and active users, number of devices, homes, automations,
  brokers) come from a separate program, `Senswave.Presentation.Statistics.Worker` (image
  `senswave-statistics-worker`). One `StatisticsWorker` reads the counts of all modules every
  `StatisticsRefreshSeconds` (300 by default) and records them on the meters of the modules. It does
  nothing when OpenTelemetry is disabled.
- That program runs as **one instance**, so the API can scale without reporting every count twice. It
  has no HTTP server and no health check, which keeps its deployment simple. Event metrics (counters
  and histograms) stay in the API and the data source worker, where the events happen.
- Active users come from `User.LastActiveAtUtc`, saved by `UserActivityMiddleware` at most once every
  10 minutes for each user.

## Alternatives considered

- **Keep every trace and sample in a collector.** There is no collector today; tail sampling can
  be added in Grafana Alloy later without changing the code.
- **Count active users in memory.** Lost on restart and wrong with more than one API instance.
- **User id as a metric attribute.** One time series per user.
- **Query the database inside gauge callbacks.** Callbacks run on the exporter thread and would
  block it on the database.
- **Statistics workers in the API.** Each API instance would report the same counts, so dashboards
  would need `max()` instead of `sum()`, and the database would get the same queries from every
  instance.
- **One API instance elected with a PostgreSQL advisory lock.** No new program, but more code, and
  the other instances must report no value rather than zero.

## Consequences

- Grafana shows users, device actions, automation outcomes and MQTT traffic without log queries.
- Only 1 % of failed requests have a trace. Errors are still in logs and metrics.
- A new endpoint or consumer that sends a value to a device must record
  `senswave.devices.actions` with a new `DeviceActionSource`.
- One more column and one small `UPDATE` per user every 10 minutes.
