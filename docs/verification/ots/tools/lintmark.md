## LintMark Verification

This document provides the verification evidence for the LintMark OTS software item. Requirements
for this OTS item are defined in the LintMark OTS Software Requirements document.

### Required Functionality

LintMark reports the Markdown files of the repository that violate the rules of `.lintmark.yaml`, and rewrites
the fixable problems in place when `fix.ps1` runs it locally.

### Verification Approach

LintMark is verified by its self-validation. The CI quality-checks job runs
`dotnet lintmark --validate --results artifacts/lintmark-self-validation.trx`, which exercises the built-in test
suite and records the results for ReqStream. The same job then runs `lint.ps1 -All`, which lints every Markdown
file of the repository and fails the build on any finding.

### Test Scenarios

#### LintMark_CleanFileNoFindings

**Scenario**: A clean Markdown file is linted.

**Expected**: Nothing is reported.

**Requirement coverage**: `ReviewCenter-OTS-LintMark-Lint`.

#### LintMark_ViolationsReported

**Scenario**: A Markdown file with rule violations is linted.

**Expected**: The violations are reported.

**Requirement coverage**: `ReviewCenter-OTS-LintMark-Lint`.

#### LintMark_ConfigurationHonored

**Scenario**: A Markdown file is linted with a configuration file.

**Expected**: The rules of the configuration are applied.

**Requirement coverage**: `ReviewCenter-OTS-LintMark-Lint`.

#### LintMark_FixRewritesToCanonicalForm

**Scenario**: A Markdown file with fixable problems is fixed.

**Expected**: The file is rewritten to its canonical form.

**Requirement coverage**: `ReviewCenter-OTS-LintMark-Fix`.
