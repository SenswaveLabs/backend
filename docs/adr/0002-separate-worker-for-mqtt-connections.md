# 0002. Keep MQTT connections in a separate worker

- **Status:** Accepted
- **Date:** 2025-11-24, recorded 2026-12-16
- **Related:** pull request 131

## Context

The backend keeps a long-lived MQTT connection for each user's broker. When these connections live
in the API process, every API deployment or restart drops them, and data sent in that time can be
lost. The original reasons were not written down; this section is based on the code and the
deployment workflows.

## Decision

`Senswave.Presentation.DataSource.Worker` holds the MQTT connections. It shares the
`Senswave.DataSources.BrokerConnection` project with the API and talks to it through RabbitMQ.

`Modules:DataSource:Brokers:IsCluster` selects the setup: `true` uses the worker, `false` keeps
the connections in the API, for development. The worker has its own, manual production
deployment.

## Alternatives considered

- **Connections in the API.** Still supported for development, where one process is simpler.

## Consequences

- The API can be deployed without breaking MQTT connections.
- The worker and the API can run different versions at the same time, so messages between them
  must stay compatible, and a change on both sides needs two deployments.
- Docker and production need RabbitMQ.
- Code in `BrokerConnection` must work in both setups and must not use the database directly.
