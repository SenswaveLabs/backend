# 0016. Answer 403 for a missing right and 404 for no access

- **Status:** Proposed
- **Date:** 2026-12-24
- **Related:** [ADR 0004](0004-one-ordered-access-level.md),
  [issue 294](https://github.com/SenswaveLabs/backend/issues/294)

## Context

ADR 0004 says that a user without access gets 404, the same as for a missing resource. It does not
say what a guest gets who sees a resource but lacks the right for an action, for example a `Display`
guest who renames a home. The modules answered 400 or 404, depending on the endpoint, and the error
codes differed too. A client could not tell a missing right from a wrong request.

## Decision

| Who | Answer |
|-----|--------|
| A user who cannot see the resource | 404 with the same errors as for an id that does not exist |
| A user who sees it but lacks the right | 403 `AccessDenied` |
| A user with the right who sends a wrong request | 400 |

The access service of a module decides between 404 and 403. Handlers pass its errors on. The error
type `Forbidden` gives the status 403.

## Alternatives considered

- **Keep 400 for a missing right.** No change for guests, but 400 also means a wrong request.
- **404 for both.** Hides nothing, because the guest already sees the resource, and it tells the
  client that the resource is gone.

## Consequences

- Statuses and some error codes of existing v1 endpoints change, without a new version of the
  endpoints. This is an accepted exception to the rule that error codes are stable and that a
  breaking change needs a new version. No field changes.
- Mobile app versions that log out on every 403 must be replaced before this is released. A 403 for
  missing consents has its own problem `type`, and only that one may end a session.
- A refused action needs one more check, to choose between 403 and 404.
