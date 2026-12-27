# Project Overview

- **project-name**: ReviewCenter
- **organization**: DEMA Consulting
- **project-tagline**: Web-based code review for regulated projects
- **description**: DEMA Consulting ASP.NET Core web service, with a companion command-line interface,
  for performing formal code reviews of file sets against earlier revisions, using project-specific
  checklists, threaded review comments, and re-authenticated reviewer sign-off.
- **languages**: C#
- **technologies**: .NET, ASP.NET Core, xUnit, ReqStream, ReviewMark, SysML2Tools, PrintMark, SbomMark
- **packages**: none (no NuGet package; ships as the self-contained executable `reviewcenter` per platform, from
  `DemaConsulting.ReviewCenter`)
- **dotnet**: `net10.0`; self-contained, so users need no installed .NET runtime
- **tests**: `xUnit v3`, `Microsoft.Testing.Platform`, bUnit, Playwright (headless Chromium);
  `{Subsystem}/{Unit}Tests.cs`, `{Subsystem}/{Subsystem}SubsystemTests.cs`, `ReviewCenterSystemTests.cs`
- **naming**: `ReviewCenter-{Item}-{Feature}`; `{Class}_{Method}_{Scenario}_{Result}`

# Project Structure

```text
├── docs/
│   ├── build_notes/
│   ├── code_quality/
│   ├── code_review_plan/
│   ├── code_review_report/
│   ├── design/
│   ├── requirements_doc/
│   ├── requirements_report/
│   ├── reqstream/
│   ├── sysml2/
│   ├── theme/
│   ├── user_guide/
│   └── verification/
├── benchmarks/
├── src/
│   └── DemaConsulting.ReviewCenter/
├── test/
│   ├── DemaConsulting.ReviewCenter.Tests/
│   ├── DemaConsulting.ReviewCenter.SystemTests/
│   ├── DemaConsulting.ReviewCenter.Puppeting/
│   └── DemaConsulting.ReviewCenter.Puppeting.Tests/
└── tools/
    ├── puppet/
    └── puppet.Tests/
```

# Puppet (Agents Working on `tools/puppet`)

The Puppet is a minimal helper that lets an AI drive and screenshot the UI. Keep it as small and simple as possible:
no production-grade hardening, no process-identity/race engineering, best-effort cleanup only, few tests. Do not grow
it beyond what an agent needs for its look, decide, act loop (one persistent browser, one command per shell call).
See `tools/puppet/README.md`.

The browser automation itself lives in the test-support library `test/DemaConsulting.ReviewCenter.Puppeting/`; the
CLI in `tools/puppet` only adds the daemon, the control channel, and the argument parsing around it. The system tests
(`test/DemaConsulting.ReviewCenter.SystemTests/`) are requirement evidence and must use the library in-process, never
the CLI or anything else under `tools/`. The Puppet CLI is not part of the system design (no requirements, design, or
verification documents); its tests live in `tools/puppet.Tests/`.

# Language and Spelling (ALL Agents)

Always use **US English** spelling in all output (code, comments, documentation,
commit messages, and reports).

# Reference Template

This repository follows a reference template for structure and file conventions.

- **template-url**: `https://github.com/demaconsulting/Agents/raw/refs/heads/template`
- **Repository map**: `{template-url}/repository-map.md`
- **Template files**: `{template-url}/{file-path}` for files described in the map; `AGENTS.md`, `.github/`, and
  `scripts/` come from the Agents release zip instead

# Codebase Navigation (ALL Agents)

When working with source code, design, or requirements artifacts, query the SysML2
architecture model under `docs/sysml2/` first (see the `sysml2tools-query` skill) to
understand software structure, purpose, and relationships. Fall back to
`docs/design/introduction.md` for the human-facing narrative, folder layout, and
companion artifact locations, and use it as the primary map when the model doesn't
yet cover something.

# Key Configuration Files

- **`.config/dotnet-tools.json`** - Local tool manifest for Continuous Compliance tools
- **`.editorconfig`** - Code formatting rules
- **`.clang-format`** - C/C++ formatting (if applicable)
- **`.textlint.yaml`** - Spell-check configuration and technical term dictionary (TextLint)
- **`.lintmark.yaml`** - Markdown formatting rules (LintMark)
- **`.yamllint.yaml`** - YAML lint rules (`dotnet yamllint`; see `dotnet yamllint help`)
- **`.reviewmark.yaml`** - File review definitions and tracking
- **`nuget.config`** - NuGet package sources (if .NET)
- **`requirements.yaml`** - Root requirements file with includes
- **`docs/sysml2/`** - SysML2 architecture model; authoritative source for software structure
- **`fix.ps1`** - Applies the auto-fixers (dotnet format, LintMark, YAML); a fixer run always exits 0.
  Requires a scope; see `pwsh ./fix.ps1 -Help`.
- **`build.ps1`** - Builds the solution and runs the tests. Requires a scope (`-All` is the full build);
  see `pwsh ./build.ps1 -Help`.
- **`lint.ps1`** - Runs the lint checks (`-All` is the CI merge gate). Requires a scope; see
  `pwsh ./lint.ps1 -Help`.
- **`AGENT-NOTES.md`** - Facts agents discovered in this repository; the orchestrator agent alone manages its entries
  (template-sync may only create the file or restore missing section headings).
- **`scripts/ProjectScripts.psm1`** - PowerShell module with the scoping logic the three scripts share.
  Delivered by the Agents release zip and shared verbatim across repositories: never edit it here
  (see *Project Scripts*).

# Standards Application (ALL Agents Must Follow)

Before any work, read and apply the relevant standards from `.github/standards/` per this matrix:

- **Any code**: `coding-principles.md`
- **C# code**: `coding-principles.md`, `csharp-language.md`
- **Any tests**: `testing-principles.md`
- **C# tests**: `testing-principles.md`, `csharp-testing.md`
- **Requirements**: `requirements-principles.md`, `software-items.md`, `reqstream-usage.md`
- **Design docs**: `software-items.md`, `design-documentation.md`, `technical-documentation.md`
- **Verification docs**: `software-items.md`, `verification-documentation.md`, `technical-documentation.md`
- **Diagrams in documentation**: `diagram-documentation.md` (and the `canvasnet` skill for tooling)
- **Review configuration**: `software-items.md`, `reviewmark-usage.md`
- **Software structure**: `sysml2-modeling.md`
- **Any documentation**: `technical-documentation.md`
- **Reading PDF or Office documents**: the `docdown` skill
- **Project scripts** (changing `build.ps1`, `lint.ps1`, `fix.ps1`, or `scripts/`): `project-scripts.md`
- **Producing or restyling PDF documents** (`printmark.yaml`, themes, cover, TOC, PM diagnostics): the `printmark` skill
  (and `technical-documentation.md` for the document structure)
- **Requirements wording and splitting**: also follow "Atomic Requirements" in `CONTRIBUTING.md`

Load only the standards your task needs.

# Repository-Specific Standards Exceptions

The files in `.github/standards/` are shared verbatim across repositories. This repository applies these accepted
exceptions on top of them:

## Tests Whose Contract Is a Runtime or Timing Observation (`testing-principles.md`, "Assert Observable Behavior")

The rule lists garbage-collector reachability and timing among the things a test must not assert. These
requirement-linked tests remain, because the observation is the contract itself and not a construction detail:

- `ValidationRunner_ExecuteAsync_AbandonedCheckThrowsLater_ExceptionIsObserved` (`SelfTest/ValidationTests.cs`) forces
  a collection through `ForcedGarbageCollection`: an unobserved task exception is only raised, through the public
  `TaskScheduler.UnobservedTaskException` event, when the finalizer of the task runs, so the requirement that the
  runner observes the exception of an abandoned check cannot be seen any other way. It can only miss a regression
  (if the collector does not finalize the task), never fail on a correct runner.
- `Validation_Run_SlowCheck_ReportsElapsedTime` and `Validation_Run_SlowCheck_RecordsDurationInResults`
  (`SelfTest/ValidationTests.cs`) check that the reported time of a check that waits 150 ms is at least 140 ms: the
  elapsed time is the output under test, and only a lower bound is asserted, which a slow machine cannot break.

Everything else follows the rule: performance and memory properties are design properties, recorded in the design
documents and measured by the opt-in benchmarks in `benchmarks/`. New tests MUST follow the rule.

# Agent Delegation Guidelines

Handle simple tasks directly; delegate to specialized agents only for:

- **Pre-PR lint cleanup** (fix all lint issues before pull request) → Call the lint-fix agent
- **Scoped fixes with no new user-visible behavior** (PR review comments, doc
  corrections, known bug fixes with defined root cause) → Call the developer agent
- **Light quality checking** (basic validation) → Call the quality agent
- **Any change introducing new user-visible behavior** (features, enhancements,
  new commands or options) → Call the implementation agent
- **Formal bug resolution** (complex debugging, unknown root cause) → Call the implementation agent
- **Formal reviews** (compliance verification, detailed analysis) → Call the formal-review agent
- **Structural audit**: (repository layout vs. template) → Call the template-sync agent
- **Implementation planning only** (review a plan before committing to implementation) → Call the planning agent

# Agent Reporting (Specialized Agents Must Follow)

Specialized agents MUST generate a completion report:

1. Save to `.agent-logs/{agent-name}-{subject}-{unique-id}.md`
   where `{subject}` is a kebab-case task summary (max 5 words) and
   `{unique-id}` is a short unique suffix (e.g., 8-char hex or timestamp)
2. Start with `**Result**: (SUCCEEDED|FAILED|INCOMPLETE)` as the first metadata field
3. Include the agent-specific report sections defined in each agent's prompt
4. Return the summary to the caller, naming any surprise that cost effort (tool quirk, false positive, or a gap in
   the agents or standards) so the orchestrator can record it

Result semantics for orchestrator decision-making:

- **SUCCEEDED**: Work completed and all quality gates applicable to that agent's scope met
- **FAILED**: Work could not be completed or quality gates not met
- **INCOMPLETE**: Work cannot proceed without information only the user can
  provide (implementation, planning, and template-sync agents)

# Formatting (After Making Changes)

After making changes, run the auto-fix pass. It **always exits 0**; do not respond to its output.

```pwsh
pwsh ./fix.ps1 -Changed   # during development: only the fixers for the changed file types
pwsh ./fix.ps1 -All       # everything; run before the pull request
```

Full lint compliance is a **pre-PR step**: invoke the lint-fix agent once before the pull request.

## CI Quality Tools

CI runs `lint.ps1 -All` which checks: lintmark, textlint, yamllint, dotnet format,
reqstream, versionmark, reviewmark, sysml2tools, and the source rules (audit actions and API reads).

# Efficient Validation (ALL Agents)

Full `build.ps1 -All` and `lint.ps1 -All` runs can take many minutes: run them once, not after every edit.

- **While iterating**, use `-Changed` (or `lint.ps1`/`fix.ps1 -Check`, or `build.ps1 -Project` where the repository's
  `build.ps1 -Help` lists it) so only the affected work runs; add `-DryRun` to see the selection without running
  anything
- **Before handing back**, run the full gates your agent requires once (`build.ps1 -All`,
  `lint.ps1 -All`); re-run them only if you change files after they pass
- **Documentation-only changes** need no build
- Scripts and DEMA tools are self-describing: run a script with `-Help` (e.g. `pwsh ./build.ps1 -Help`) for its
  options, and `dotnet <tool> --help` / `dotnet <tool> help <topic>` before reading tool source; never guess
- Never report a targeted check as the full gate - state which full gates ran in your report

# Scoped Validation (ALL Agents Must Follow)

`build.ps1 -Changed` (or `-Project Core,SystemTests`; `-Help` lists the names) selects the test projects a change
affects through the project reference graph (short names such as `Core` and `SystemTests` resolve by the shared module;
`App`, the web application, is the only alias, in `$ProjectAliases`), which includes `benchmarks/` (built only) and
`tools/` (the Puppet tests run). A build-wide file (solution, project, props/targets, `global.json`, `.editorconfig`,
`nuget.config`, tool manifest, `build.ps1`, `scripts/ProjectScripts.psm1`) runs everything; documentation-only changes
build nothing. `docs/api/openapi.json` is read by a test at run time and is listed in `$RuntimeReads` in `build.ps1`;
keep it in step if another test starts reading a repository file. The browser system tests use headless Chromium and
skip locally when it is missing; CI installs it and requires it.

# Scope Discipline (ALL Agents Must Follow)

- Never read, lint, or modify files in a `generated/` folder (build outputs)
- Modify only files the task requires; list them before changing anything and justify any file outside that list
- No speculative refactoring or drive-by fixes: report pre-existing issues in files you are not modifying

# Right-Sized Work (ALL Agents)

Work in steps, one pull request each unless the user combines them. A step is one coherent capability that can be tried,
reviewed and accepted alone (never a layer, file, or chore), built and verified in one agent pass: typically a few
hundred to a few thousand changed lines including tests and docs; at most one subsystem of new design. Merge steps
whose process (planning, gates, review) outlasts their work or that are not usable alone; split only steps too big for
one pass or mixing independent capabilities. A YAML linter is 2-4 steps (parser + rule engine + first rules + CLI;
remaining rules; fix/format mode; config compatibility and docs), not 20; a multi-user GUI operating system is dozens.

# Protected Configuration Files

Modify these only when the task requires it, preserving the design intent documented in their header comments:

- `.reviewmark.yaml`, `.textlint.yaml`, `.editorconfig`
- `.lintmark.yaml`, `.yamllint.yaml`
- `requirements.yaml`

# Project Scripts

`build.ps1`, `lint.ps1`, and `fix.ps1` belong to the project: extend them as it grows. Add project-specific
steps, update tool versions, and add optional parameters that focus a run (for example one library in a
multi-library repository, or headless tests without GUI automation). Two rules keep them trustworthy:

- Run with no arguments, each script prints an error and its usage and exits 1 (a scope must be chosen).
  `-All` must still do the script's full job (CI and the agents rely on that); slow or
  environment-dependent test tiers may be opt-in switches of `build.ps1`.
- Never remove or weaken a check to make lint or tests pass.

The shared scoping logic lives in `scripts/ProjectScripts.psm1`, delivered by the Agents release zip (extracted into the
repository root; source of truth: `src/scripts/ProjectScripts.psm1` in the Agents repository) and byte-identical to
that copy: never edit it in a repository. Repository-specific
behavior belongs in the scripts' `[PROJECT-SPECIFIC]` blocks. See `project-scripts.md`.

# Continuous Compliance Overview

This repository follows the [Continuous Compliance](https://github.com/demaconsulting/ContinuousCompliance)
approach. Tools: **ReqStream** (requirements traceability), **ReviewMark** (file review enforcement),
**BuildMark** (tool versions), **VersionMark** (version tracking), **SbomMark** (SBOM generation, verification, and
reports).
