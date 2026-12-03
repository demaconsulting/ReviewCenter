## YamlLint Verification

This document provides the verification evidence for the YamlLint OTS software item. Requirements
for this OTS item are defined in the YamlLint OTS Software Requirements document.

### Required Functionality

YamlLint reports the YAML files of the repository that violate the rules of `.yamllint.yaml`, and repairs the
fixable problems in place when `fix.ps1` runs it locally.

### Verification Approach

YamlLint is verified by its self-validation. The CI quality-checks job runs
`dotnet yamllint --validate --results artifacts/yamllint-self-validation.trx`, which exercises the built-in test
suite and records the results for ReqStream. The same job then runs `lint.ps1 -All`, which lints every YAML file of
the repository and fails the build on any reported problem.

### Test Scenarios

#### YamlLintTool_LintDetectsProblems

**Scenario**: A file with rule violations is linted.

**Expected**: The problems are reported and the tool exits 1.

**Requirement coverage**: `ReviewCenter-OTS-YamlLint-Lint`.

#### YamlLintTool_LintAcceptsCleanFile

**Scenario**: A clean file is linted.

**Expected**: Nothing is reported and the tool exits 0.

**Requirement coverage**: `ReviewCenter-OTS-YamlLint-Lint`.

#### YamlLintTool_LintHonorsConfiguration

**Scenario**: A file is linted with a configuration file that sets rule levels.

**Expected**: The rule levels of the configuration are applied.

**Requirement coverage**: `ReviewCenter-OTS-YamlLint-Lint`.

#### YamlLintTool_FixRepairsProblems

**Scenario**: A file with fixable problems is fixed with `--fix`.

**Expected**: The file is repaired and then lints clean.

**Requirement coverage**: `ReviewCenter-OTS-YamlLint-Fix`.
