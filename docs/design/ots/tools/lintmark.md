## LintMark

This document describes the integration and usage design for the `LintMark` OTS software item.

### Purpose

LintMark (`DemaConsulting.LintMark`) lints and auto-fixes the Markdown files of the repository, so the documentation
compiled into the release documents keeps a consistent structure and formatting.

### Features Used

- Linting of Markdown files against the rules in `.lintmark.yaml`
- Auto-fix of fixable problems in place (`--fix`)
- Built-in self-validation suite (`--validate`)

### Integration Pattern

LintMark is consumed as a dotnet tool restored from the tool manifest. `lint.ps1` runs `dotnet lintmark` and fails
the lint gate on any finding; `fix.ps1` runs `dotnet lintmark --fix` locally on the changed Markdown files, or on the
whole repository. Tool qualification evidence is produced in the CI quality-checks job by
`dotnet lintmark --validate --results artifacts/lintmark-self-validation.trx`.
