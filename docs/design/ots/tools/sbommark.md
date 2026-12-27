## SbomMark

This document describes the integration and usage design for the `SbomMark` OTS software item.

### Purpose

SbomMark (`DemaConsulting.SbomMark.Tool`) is chosen to give every ReviewCenter release its software bill of materials
(SBOM): a CycloneDX 1.6 and an SPDX 2.3 document that describe the self-contained executable, the components it ships,
and its files. Consumers can use them to inventory the dependencies of a release and to match them against
vulnerability and license data. ReviewCenter is not a NuGet package, so the MSBuild extension that embeds the SBOMs
during `dotnet pack` does not apply; the command-line tool describes the published folder instead.

### Features Used

- Generation of the SBOMs of a folder (`sbommark generate --folder`) from the files of the publish output and the
  restore graph of the web application project (`project.assets.json`), one CycloneDX and one SPDX file per platform
- A decoration file (`src/DemaConsulting.ReviewCenter/sbom-decoration.yaml`) that states the license of
  ReviewCenter itself and credits the author of the source-only Polyfill package
- Generation-time conformance evaluation (`--conformance ntia-2021`) and a random SBOM identity under a namespace base
  owned by this repository (`--namespace-base`, `--random-identity`)
- Conformance checking of the CycloneDX and the SPDX SBOM (`sbommark check --profile ntia-2021`, and
  `bsi-tr-03183-2` for information)
- The dependency report (`sbommark report`) included in the build notes
- Built-in self-validation suite (`--validate`)

### Integration Pattern

SbomMark is consumed as a dotnet tool restored from `.config/dotnet-tools.json`. The CI build job runs
`dotnet sbommark --validate --results artifacts/sbommark-self-validation-{os}.trx` before the build. After
`dotnet publish` of the self-contained executable it runs `dotnet sbommark generate --folder` on the published folder
with the subject name `reviewcenter-{rid}` and the version of the build, naming the project assets of the web
application for the platform, and writes `reviewcenter-{rid}.{version}.cdx.json` and `.spdx.json` next to the release
archive. It then runs `dotnet sbommark check <file> --profile ntia-2021` on both files; every finding fails the build.
A further informational step runs `dotnet sbommark check <file> --profile bsi-tr-03183-2` and never fails the job. The
build job then runs `dotnet fileassert --results artifacts/fileassert-sbommark-{os}.trx sbommark`, which asserts that
both SBOMs exist and name the components of the executable, and uploads the SBOMs with the release archives, so the
release workflow attaches them to the GitHub release. The build-docs job downloads the Windows release files and runs
`dotnet sbommark report` on the CycloneDX SBOM, grouped by license and including transitive and build-time
components, writing `docs/build_notes/generated/sbom.md` for the build notes. Each invocation is a single process
call with no persistent state.
