## TextLint Verification

This document provides the verification evidence for the TextLint OTS software item. Requirements
for this OTS item are defined in the TextLint OTS Software Requirements document.

### Required Functionality

TextLint reports the misspelled words of the files configured in `.textlint.yaml`, and accepts the technical
terms of its dictionary.

### Verification Approach

TextLint is verified by its self-validation. The CI quality-checks job runs
`dotnet textlint --validate --results artifacts/textlint-self-validation.trx`, which exercises the built-in test
suite and records the results for ReqStream. The same job then runs `lint.ps1 -All`, which spell-checks the
configured files and fails the build on any reported word.

### Test Scenarios

#### TextLintTool_CheckCleanFile

**Scenario**: A file without spelling errors is checked.

**Expected**: Nothing is reported and the tool exits 0.

**Requirement coverage**: `ReviewCenter-OTS-TextLint-SpellCheck`.

#### TextLintTool_CheckMisspelling

**Scenario**: A file with a misspelled word is checked.

**Expected**: The word is reported and the tool exits 1.

**Requirement coverage**: `ReviewCenter-OTS-TextLint-SpellCheck`.

#### TextLintTool_CheckSettingsFile

**Scenario**: Files are checked with a settings file.

**Expected**: The files and options of the settings file are used.

**Requirement coverage**: `ReviewCenter-OTS-TextLint-SpellCheck`.

#### TextLintTool_CheckTechnicalTerms

**Scenario**: A file with words listed in the technical term dictionary is checked.

**Expected**: The listed words are accepted.

**Requirement coverage**: `ReviewCenter-OTS-TextLint-SpellCheck`.
