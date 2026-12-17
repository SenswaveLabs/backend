# 0001. Build a modular monolith whose modules talk through messages

- **Status:** Accepted
- **Date:** 2024-04-27, recorded 2026-12-16
- **Related:** commits `bdaf0b23`, `c1794925`

## Context

The backend covers separate areas: users, homes, data sources, devices, automations and live
updates. They need clear borders, but the project is too small to operate a separate service for
each. The original reasons were not written down; this section is based on the code.

## Decision

All modules are deployed together in one API. Each module has its own projects, `DbContext` and
PostgreSQL schema.

A module never references another module. It sends requests and events defined in
`Senswave.Integration` through MassTransit. The transport is RabbitMQ or memory, chosen by
`MessageBus:Type`.

The projects inside a module depend only towards `Domain`. Tests in `Senswave.ArchitectureTests`
check this.

## Alternatives considered

None were recorded.

## Consequences

- A module can be changed, tested or moved to its own process without touching the others. The
  MQTT worker already uses this, see [0002](0002-separate-worker-for-mqtt-connections.md).
- Development needs no message broker.
- Reading data from another module costs a message, not a database join. Some data, such as the
  home owner, is therefore copied into other modules and must be kept up to date.
- There is no transaction across modules. A handler that changes two modules must undo its first
  step when the second fails, as `CreateOperation` does with its subscription.
