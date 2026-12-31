# Tools and CI

Run commands from the repository root.

| Tool | Why | How |
|------|-----|-----|
| `dotnet build` | Proves that all modules still compile together | `dotnet build Senswave.slnx` |
| `dotnet format` | Fixes formatting and most style errors | `dotnet format Senswave.slnx --severity warn --exclude-diagnostics CS8618` |
| `dotnet test` | Runs tests; select the kind with the `Collection` trait | `dotnet test Senswave.slnx --filter "Collection=UnitTests"` |
| Docker | Integration and end-to-end tests start their own containers | Must be running. Do not stop or remove containers you did not start |
| Docker Compose | Full local environment with test accounts, a Mosquitto MQTT broker and a mailbox (smtp4dev) | `docker compose up -d --build` in `docker`. Never use `down --volumes` without permission: it deletes the local database |
| `dotnet ef` | Generates migrations, so that they match the model | See [development rules](development.md#work-with-the-database) |
| Swagger | Shows the API contract of the running code | `/swagger`, only in the `Development` environment |
| `gh` | Reads issues, pull requests and CI results | `gh issue view <number> --json title,body,comments` |
| Pre-push hook | Builds and runs unit tests before code leaves the computer | `git config core.hooksPath .githooks`, once per clone |
| `dotnet-coverage`, `reportgenerator` | Measure code coverage | See [testing](testing.md#what-to-run) |

Do not skip the pre-push hook with `--no-verify` unless the user asks.

## Skills

In Claude Code, install the skills from the [workflow](workflow.md) once per computer:

```text
/plugin marketplace add dotnet/skills
/plugin install dotnet@dotnet-agent-skills
/plugin install dotnet-aspnetcore@dotnet-agent-skills
/plugin install dotnet-data@dotnet-agent-skills
/plugin install dotnet-msbuild@dotnet-agent-skills
/plugin install dotnet-test@dotnet-agent-skills
/plugin install superpowers@claude-plugins-official
```

In VS Code with GitHub Copilot, `.vscode/settings.json` already adds the `dotnet/skills`
marketplace. Type `/plugins` in the chat to install from it.

## Secrets

Keep secrets in `dotnet user-secrets` or `docker/.env`, never in the repository. Commands are in
the [setup guide](../setup.md#4-run-the-api-from-source).

## Issue and pull request templates

`.github/ISSUE_TEMPLATE` has forms for a bug, a feature and a task. `.github/pull_request_template.md`
fills the description of a new pull request. The mobile and frontend repositories have the same
set, so make a change that is not specific to this one in all three.

`gh issue create --body` and `gh pr create --body` skip the templates. Read the matching file first
and use its headings. Report vulnerabilities as described in the
[security policy](../../.github/SECURITY.md), never in an issue.

## GitHub Actions

| Workflow | When | What |
|----------|------|------|
| `ci.yaml` | pull request to `main`, push to `main` | Builds, runs the tests and measures coverage |
| `ci-environment.yaml` | push to `main`, pull request to `main` that changes a migration, the migrator, `docker/`, the environment tests or this workflow, manual | Starts the images of the newest release (the highest `vX.Y.Z` tag; `:latest` when the registry has no images of it), runs the `BeforeUpgrade` environment tests, replaces the images with the ones built from the branch on the same database, which the migrator of the branch migrates first, and runs the other environment tests. The seed does not run |
| `images-main.yaml` | push to `main` | Builds and pushes the images `:<commit-sha>` and `:latest` |
| `images-weekly.yaml` | Sundays, manual | Rebuilds `main` from scratch and pushes `:<commit-sha>` and `:latest` |
| `images-release.yaml` | published release | Builds the images and tags them with the release tag |
| `images-cleanup.yaml` | Sundays, manual | Keeps the 20 newest versions of each image; never deletes release images and `:latest` |

This repository has no deploy workflows. Merging and releases are done only by people.
