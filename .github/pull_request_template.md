<!-- Start the title with feat:, fix: or chore:. Delete the comments before you open the pull request. -->

## What and why

<!-- What was wrong or missing, and what does this change do about it? -->

## Related issues

<!-- "Closes #123" closes the issue on merge. Name issues in other repositories as SenswaveLabs/mobile#123. -->

## Changes for clients and releases

<!-- Changed answers, status codes or messages, migrations, new settings, and what must be released
     first. Write "None" when nothing changes. -->

## Tests

<!-- What you ran and the result. Also say what you did not run. -->

## Checklist

- [ ] `dotnet build Senswave.slnx` has no errors or warnings.
- [ ] New or changed behaviour has tests, and the affected tests pass.
- [ ] No field of an existing API contract is renamed or removed.
- [ ] Documents are up to date, and a lasting technical decision has an [ADR](https://github.com/SenswaveLabs/backend/blob/main/docs/adr/README.md#when-to-write-one).
- [ ] There are no secrets in the changes.
