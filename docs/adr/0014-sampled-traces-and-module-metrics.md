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
  `IMeterFactory`, in a `<Module>Metrics` class registered as a singleton. The programs export
  `Senswave.*`, so a new meter needs no change in the programs. MassTransit metrics are exported too.
- Instruments are named `senswave.<area>.<thing>`. Attribute values come from a small, fixed set:
  enums mapped by a `switch`, or error codes in `error.type`. Ids, counts and free text are never
  attributes; counts go to a histogram.
- Gauges that need the database (active users, number of devices, homes, automations) are filled by
  a `StatisticsWorker` every `StatisticsRefreshSeconds`, and the gauge only returns the last value.
  The workers do nothing when OpenTelemetry is disabled. Every API instance reports the same value,
  so dashboards use `max()`, not `sum()`.
- Active users come from `User.LastActiveAtUtc`, saved by `UserActivityMiddleware` at most once per
  `Modules:Users:Activity:TrackingIntervalMinutes` (10 by default) for each user.

## Alternatives considered

- **Keep every trace and sample in a collector.** There is no collector today; tail sampling can
  be added in Grafana Alloy later without changing the code.
- **Count active users in memory.** Lost on restart and wrong with more than one API instance.
- **User id as a metric attribute.** One time series per user.
- **Query the database inside gauge callbacks.** Callbacks run on the exporter thread and would
  block it on the database.

## Consequences

- Grafana shows users, device actions, automation outcomes and MQTT traffic without log queries.
- Only 1 % of failed requests have a trace. Errors are still in logs and metrics.
- A new endpoint or consumer that sends a value to a device must record
  `senswave.devices.actions` with a new `DeviceActionSource`.
- One more column and one small `UPDATE` per user every 10 minutes.
