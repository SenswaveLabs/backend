# 0007. Let the build enforce the code style

- **Status:** Proposed
- **Date:** 2026-12-17
- **Related:** [development rules](../agents/development.md#code-style)

## Context

`.editorconfig` described the code style, but every rule was only a suggestion. The build did not
check it, so the code had drifted: unused usings, two ways to name private fields and three
`[Fact]` methods that were private. Nullable warnings were visible in the build and stayed there.

## Decision

`Directory.Build.props` applies to every project. It checks the code style during the build, uses
the recommended .NET analyzers and turns warnings into errors.

`.editorconfig` makes every style rule a warning and lists the exceptions with a reason. The
existing code was changed to follow the rules in the same change.

Package vulnerabilities (`NU1901` to `NU1904`) stay warnings. `AnalysisLevel` is fixed to 10.0.

## Alternatives considered

- **Errors only in CI.** Local builds would stay quiet, and problems would appear after the push.
- **A check with `dotnet format` in CI.** One more slow step, and it does not cover nullable
  warnings.
- **StyleCop or another analyzer package.** Adds a dependency. The rules in the SDK are enough.

## Consequences

- The IDE, the pre-push hook, CI and the Docker build all apply the same rules.
- Reviews do not need to discuss formatting.
- An unused using or variable stops the build, also while you are still experimenting. For one
  local build, use `-p:TreatWarningsAsErrors=false`.
- A new exception goes to `.editorconfig` with a reason, not to `#pragma` in many files.
- Upgrading to a new .NET version means raising `AnalysisLevel` and fixing what it finds.
