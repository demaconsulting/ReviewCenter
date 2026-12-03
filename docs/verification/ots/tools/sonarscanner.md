## SonarScanner Verification

This document provides the verification evidence for the SonarScanner OTS software item. Requirements
for this OTS item are defined in the SonarScanner OTS Software Requirements document.

### Required Functionality

SonarScanner submits the static analysis and the coverage of the build to SonarCloud, and records the submitted
analysis task in its `report-task.txt` file.

### Verification Approach

SonarScanner has no self-validation, so it is verified by the evidence of its CI run. After the
`dotnet dotnet-sonarscanner end` step, the CI build job runs
`dotnet fileassert --results artifacts/fileassert-sonarscanner-{os}.trx sonarscanner` on Windows and Ubuntu,
which asserts that the scanner wrote its `report-task.txt` file with the identifier of the analysis task it
submitted to SonarCloud. SonarMark then reports the quality gate of that analysis in the Code Quality document.

### Test Scenarios

#### SonarScanner_AnalysisSubmitted

**Scenario**: The CI build job has run the SonarScanner begin and end steps around the build and the tests.

**Expected**: A `report-task.txt` file under `.sonarqube/` contains `ceTaskId=`.

**Requirement coverage**: `ReviewCenter-OTS-SonarScanner-Analysis`.
