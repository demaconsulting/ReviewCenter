## SbomMark Verification

This document provides the verification evidence for the `SbomMark` OTS software item. Requirements for this OTS item
are defined in the SbomMark OTS Software Requirements document.

### Required Functionality

SbomMark writes a CycloneDX 1.6 and an SPDX 2.3 SBOM for the published folder of the self-contained ReviewCenter
executable, checks both against a conformance profile, and reports the components that the executable ships.

### Verification Approach

SbomMark is verified by three complementary layers of evidence. First, the CI build job runs
`dotnet sbommark --validate --results artifacts/sbommark-self-validation-{os}.trx`, exercising SbomMark's built-in
self-validation suite and recording the results for ReqStream.

Second, after `dotnet publish` the CI build job runs `dotnet sbommark generate --folder` on the published folder of
each platform and then `dotnet sbommark check <file> --profile ntia-2021` on both the CycloneDX and the SPDX SBOM.
Every command exits with an error on any finding, so an SBOM that lacks an NTIA 2021 minimum element fails the build.
An informational step also runs `dotnet sbommark check <file> --profile bsi-tr-03183-2`; it reports the BSI TR-03183-2
status and never fails the job.

Third, the CI build job runs `dotnet fileassert --results artifacts/fileassert-sbommark-{os}.trx sbommark`, which
asserts that exactly one CycloneDX 1.6 and one SPDX 2.3 SBOM exist for the platform and name the components of the
executable. The build-docs job's dependency report, checked by the build-notes FileAssert tests, adds pipeline
evidence that `sbommark report` reads the SBOM of the executable.

### Test Scenarios

#### SbomMarkTool_GenerateBothFormats

**Scenario**: SbomMark self-validation generates the SBOMs of a package.

**Expected**: Writes both a CycloneDX and an SPDX document, and both load.

**Requirement coverage**: `ReviewCenter-OTS-SbomMark-Generate`.

#### SbomMark_ReleaseSboms

**Scenario**: After `sbommark generate --folder`, FileAssert checks the SBOM files next to the release archive of the
platform.

**Expected**: Exactly one `reviewcenter-{rid}.*.cdx.json` file that names CycloneDX and the components of the
executable (for example `pkg:nuget/MailKit@`), and exactly one `reviewcenter-{rid}.*.spdx.json` file that names
SPDX-2.3.

**Requirement coverage**: `ReviewCenter-OTS-SbomMark-Release`.

#### SbomMarkTool_CheckFailsOnFinding

**Scenario**: SbomMark self-validation checks an SBOM against a license policy that denies the license of the package.

**Expected**: `check` reports the finding and exits with 1, so a check with a finding fails its CI step.

**Requirement coverage**: `ReviewCenter-OTS-SbomMark-Check`.

#### SbomMarkTool_CheckPassesCleanDocument

**Scenario**: SbomMark self-validation checks an SBOM that has no finding.

**Expected**: `check` reports no finding and exits with 0, so a conforming SBOM passes its CI step.

**Requirement coverage**: `ReviewCenter-OTS-SbomMark-Check`.

#### SbomMarkTool_CheckAndReportBothFormats

**Scenario**: SbomMark self-validation checks and reports on both a CycloneDX and an SPDX SBOM.

**Expected**: Both formats are read, so the CycloneDX and the SPDX SBOM of an executable can be checked.

**Requirement coverage**: `ReviewCenter-OTS-SbomMark-Check`.

#### SbomMarkTool_ReportDependencies

**Scenario**: SbomMark self-validation writes the dependency report of a package.

**Expected**: The report names the dependency of the package.

**Requirement coverage**: `ReviewCenter-OTS-SbomMark-Report`.

#### SbomMark_ReportBuildDependencies

**Scenario**: After `sbommark report` on the SBOM of the Windows executable, FileAssert checks the report that the
build notes include.

**Expected**: The report has the headings "Dependency Report" and "Shipped Components" and names a shipped component.

**Requirement coverage**: `ReviewCenter-OTS-SbomMark-Report`.

### Requirements Coverage

- **`ReviewCenter-OTS-SbomMark-Generate`**: SbomMarkTool_GenerateBothFormats
- **`ReviewCenter-OTS-SbomMark-Release`**: SbomMark_ReleaseSboms
- **`ReviewCenter-OTS-SbomMark-Check`**: SbomMarkTool_CheckFailsOnFinding, SbomMarkTool_CheckPassesCleanDocument,
  SbomMarkTool_CheckAndReportBothFormats
- **`ReviewCenter-OTS-SbomMark-Report`**: SbomMarkTool_ReportDependencies, SbomMark_ReportBuildDependencies
