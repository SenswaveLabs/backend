# 0006. Let the backend decide which widgets fit an operation

- **Status:** Proposed
- **Date:** 2026-12-16
- **Related:** [issue 167](https://github.com/SenswaveLabs/Release-Backend/issues/167)

## Context

Not every widget works with every operation. A switch needs a Boolean operation, and a slider needs
a number with a range. The backend checked this only when a widget was created, so a client had to
copy the rules or let the user fail. The user also needs to know why a widget is not offered.

## Decision

`GET /api/v1/devices/widgets/types?operationId=...` returns the available widget types and the
unavailable ones with their reasons.

`WidgetTypeAvailabilityResolver` in `Senswave.Devices.Domain` decides. Each widget class lists its
`SupportedOperationTypes`, which widget creation uses too. Requirements on the configuration, such
as `IRangeCharacteristic.ValidateRange`, belong to the operation.

## Alternatives considered

- **Rules in each client.** They would differ between clients and change only with an app update.
- **Try to create the widget and read the error.** Needs a complete widget configuration, which the
  user has not filled in yet.

## Consequences

- Clients show the right choices and reasons without knowing the rules.
- A new widget type must be added to the resolver, or the endpoint will not list it.
- Reason codes are part of the public contract and must stay stable.
- "Available" means that the type fits. Creating the widget can still fail, for example because of
  its name, step or the widget limit.
