## TestResults Verification

This document provides the verification evidence for the TestResults OTS software item. Requirements for this OTS item
are defined in the TestResults OTS Software Requirements document.

### Required Functionality

DemaConsulting.TestResults writes test results as TRX text and as JUnit XML text, with the name and the outcome of each
test, records a test that was not executed as not executed in TRX and as skipped in JUnit XML, and records the duration
of each test. A passing test confirms that the self-validation gets all of this from the library.

### Verification Approach

DemaConsulting.TestResults has no self-validation mode and is verified by the project's own tests, which run the real
library in memory through the `Validation` unit. Each scenario names a specific test method that depends on the library
under verification. A passing pipeline run for all scenarios constitutes evidence that all four requirements are
satisfied.

### Test Scenarios

#### Validation_Run_WithTrxResultsFile_WritesTrxFile

**Scenario**: The self-validation runs one passing check with a results file whose name ends with `.trx`.

**Expected**: The file holds TRX text with the `<TestRun` element, the name of the check, and the outcome Passed.

**Requirement coverage**: `ReviewCenter-OTS-TestResults-Trx`.

#### Validation_Run_WithXmlResultsFile_WritesXmlFile

**Scenario**: The self-validation runs one passing check with a results file whose name ends with `.xml`.

**Expected**: The file holds JUnit XML text with the `<testsuites` element and the name of the check.

**Requirement coverage**: `ReviewCenter-OTS-TestResults-JUnit`.

#### Validation_Run_SkippedCheck_ReportsSkippedAndDoesNotFail

**Scenario**: The self-validation runs a check that finds nothing to check, once with a TRX file and once with a JUnit
XML file.

**Expected**: The TRX text records the check as `NotExecuted`, and the JUnit XML text records it with a `<skipped`
element.

**Requirement coverage**: `ReviewCenter-OTS-TestResults-NotExecuted`.

#### Validation_Run_SlowCheck_RecordsDurationInResults

**Scenario**: The self-validation runs a check that takes at least 150 ms with a JUnit XML file.

**Expected**: The test case of the check carries a `time` value of at least 0.14 seconds.

**Requirement coverage**: `ReviewCenter-OTS-TestResults-Duration`.
