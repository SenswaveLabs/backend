# Development workflow

How a change goes from an idea to a reviewed result. The steps are written for AI agents, and
people can follow them too.

## Choose the size first

| Change | Steps |
|--------|-------|
| Small and clear: a typo, a rename, a one-file fix | 1, 4, 5, 6. No questions and no written plan |
| Bug with an unknown cause | Use `systematic-debugging` to find the cause, then 4, 5, 6 |
| New feature, several modules, a new contract or a migration | All steps |

When you are not sure, use all steps.

## 1. Research

Understand the current behaviour before you suggest anything.

- Read the issue, the code it touches and a similar existing feature.
- Read the documents from the table in [AGENTS.md](../../AGENTS.md#read-only-what-the-task-needs)
  and the [decision records](../adr/README.md) about the same area.
- List the modules, contracts, messages, tables and tests that the change can affect.

**Result:** a short summary of facts with links to files. Mark every assumption.

## 2. Questions

Use `brainstorming`.

- Ask only what the code and documents cannot answer: goals, limits, edge cases, permissions.
- Ask one question at a time. Offer two or three options and recommend one.
- Say what you will assume about the rest.

**Result:** the user has answered, and no open question can change the design.

## 3. Plan

Use `writing-plans`. Save the plan as `docs/plans/YYYY-MM-DD-short-title.md`. Git ignores this
folder, because a plan is out of date once the work is done. Move lasting decisions to an
[ADR](../adr/README.md#when-to-write-one).

The plan contains:

1. The goal, and what is out of scope.
2. The chosen design, and the alternatives that were rejected.
3. Changes to contracts, messages, the database and permissions.
4. Small tasks in order. Each names its files, its tests and how to check that it is done.
5. The tests that the change can affect, from [step 5](#5-test).

**Result:** the user approves the plan. Do not write code before that.

## 4. Implement

Use `subagent-driven-development`: one new subagent for each task, then a review of its result
before the next task starts.

- Give the subagent its task, the [development rules](development.md) and the skills it needs.
- Run tasks in parallel only when they do not touch the same files.
- Write the test first with `test-driven-development`.
- Write code with the [`dotnet/skills`](#skills-for-writing-code) that match the task.
- Stop and ask the user when the plan turns out to be wrong. Do not change the design silently.
- Do not commit between tasks, even when a skill says so. Only the user decides about commits.

Without subagents, do the same tasks one by one and review each result yourself.

**Result:** every task is done and reviewed, and `dotnet build Senswave.sln` has no errors.

## 5. Test

1. Add or update the tests described in [testing](testing.md).
2. Find the existing tests that the change can affect:

   | What changed | Affected tests |
   |--------------|----------------|
   | Rule in `Domain` | Unit tests of the module, and end-to-end tests of features that use the rule |
   | Endpoint, handler or repository | End-to-end tests of that feature |
   | Message in `Senswave.Integration` | End-to-end tests of the sender, of each consumer, and `Senswave.Modules.EndTests` |
   | Entity or migration | All end-to-end tests of the module |
   | Shared project, package or build setting | All tests |

3. Run the unit and architecture tests, then the affected end-to-end tests. Use a filter to
   choose the classes, and run one project at a time.
4. When a test fails, find the cause. Do not change the test only to make it pass.

**Result:** the affected tests pass, or you know exactly which do not and why.

## 6. Hand over

Use `verification-before-completion`. Update the documents that the change makes wrong. Then tell
the user:

- what changed and why;
- which tests ran, with their results, and which did not run;
- what to check during review, such as a migration or a contract.

Leave the changes uncommitted. Commit only when the user asks.

## Skills for writing code

`dotnet/skills` are .NET skills from Microsoft. The rules of this repository come first when a
skill says otherwise.

| Work | Skill |
|------|-------|
| Any C# code, or choosing a skill | `dotnet:csharp-expert` |
| Change the structure but not the behaviour | `dotnet:csharp-refactoring` |
| Endpoint | `dotnet-aspnetcore:dotnet-webapi` |
| EF Core query or repository | `dotnet-data:optimizing-ef-core-queries` |
| Write or fix tests | `dotnet-test:test-authoring` |
| Choose a test filter or measure coverage | `dotnet-test:dotnet-test-runner` |
| Review tests | `dotnet-test:test-review` |
| Build files, such as `Directory.Build.props` | `dotnet-msbuild:directory-build-organization` |

The skills for the steps, such as `brainstorming`, come from `superpowers`. See
[how to install both](tooling.md#skills). When a skill is not installed, follow the step without
it and say so.
