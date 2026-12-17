# 0004. Use one ordered access level and hide resources without access

- **Status:** Accepted
- **Date:** 2026-12-02, recorded 2026-12-16
- **Related:** [pull request 241](https://github.com/SenswaveLabs/Release-Backend/pull/241),
  [pull request 242](https://github.com/SenswaveLabs/Release-Backend/pull/242)

## Context

Access to a device depends on the home owner, the home sharing and the device sharing. Handlers
repeated these rules or made several separate checks for one request. Models carried separate
`CanAct`, `CanManage` and `IsOwner` flags. A user without access got 400.

## Decision

`AccessLevel` in `Senswave.Abstractions` is the one description of access:
`None < Display < Act < Manage < Owner`. Each level includes the lower ones.

The rules for devices live only in `DeviceAccessService`. Handlers ask it and never work out
access themselves.

A user without access gets 404, the same as for a resource that does not exist.

## Alternatives considered

- **Separate flags.** Used before. Every reader had to know how they relate.
- **Copy home sharings into Devices.** Would avoid a message to Homes. Left as a possible separate
  change.

## Consequences

- A rule changes in one place, and lists can check many devices with one query.
- Strangers cannot find out which resources exist.
- A 404 can also mean missing access, so logs must say which one it was.
- Permissions that do not fit one ordered scale would need a new decision.
