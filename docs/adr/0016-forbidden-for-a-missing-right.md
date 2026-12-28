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
| A user who has not accepted the current legal documents | 451 `NoConsents` |

The access service of a module decides between 404 and 403. Handlers pass its errors on. The error
type `Forbidden` gives the status 403.

Missing consents answered 403 before. They have their own status, so a client can tell from the
status alone whether to ask for consents or to explain a missing right.

## Alternatives considered

- **Keep 400 for a missing right.** No change for guests, but 400 also means a wrong request.
- **Keep 403 for missing consents and compare the problem `type` or the error code.** No change of
  the status, but every client must read the body of each 403 to know what it means.
- **404 for both.** Hides nothing, because the guest already sees the resource, and it tells the
  client that the resource is gone.

## Consequences

- Statuses and some error codes of existing v1 endpoints change, without a new version of the
  endpoints. This is an accepted exception to the rule that error codes are stable and that a
  breaking change needs a new version. No field changes.
- Mobile app versions that log out on every 403 must be replaced before this is released. Those
  versions also ignore 451, so they show a general error until the next start asks for consents.
- The web app asks for consents only on 403. It must accept 451 before this is released.
- A refused action needs one more check, to choose between 403 and 404.
