# 0003. Put the API version only in the URL

- **Status:** Accepted
- **Date:** 2026-12-04, recorded 2026-12-16
- **Related:** [pull request 248](https://github.com/SenswaveLabs/Release-Backend/pull/248)

## Context

Clients could choose the API version in the URL or with the `X-Api-Version` header. Two ways to
say the same thing can disagree, and the header does not show in logs, links or Swagger. The
mobile app is updated later than the backend, so several versions must work side by side.

The pull request records the change, not its reasons; the reasons above are our reading.

## Decision

The API reads the version only from the URL: `/api/v1/...`, `/api/v2/...`. Each endpoint declares
its version with `MapToApiVersion`.

A breaking change gets a new endpoint in a higher version. The old endpoint stays.

## Alternatives considered

- **URL and header.** Used before. Removed as a breaking change.

## Consequences

- The address alone tells which code handles a request.
- Clients that used the header had to change.
- Old and new versions live side by side in the code, usually with a `V2` suffix, until no
  supported app uses the old one.
- The worker still accepts the header for its own diagnostic endpoints.
