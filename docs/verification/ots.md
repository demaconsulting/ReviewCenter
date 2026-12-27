# OTS Software Verification

This section provides verification evidence for all Off-The-Shelf (OTS) software items
used by the ReviewCenter.

## Scope

Each OTS item is verified by a combination of:

- The OTS tool's own self-validation suite (where the tool supports `--validate`), run in CI
- Pipeline output assertions performed by FileAssert on documents produced by the tool
- Integration evidence from the project's own tests for libraries and frameworks that have no self-validation mode
  (ASP.NET Core, bUnit, Entity Framework Core, FileSystemGlobbing, git, Microsoft.AspNetCore.OpenApi,
  Microsoft.AspNetCore.Authentication.OpenIdConnect, OpenIddict, Otp.NET, MailKit, Playwright,
  System.Security.Cryptography.Pkcs, TestResults, xUnit, and YamlDotNet)
- For SonarScanner, which has no self-validation, a FileAssert check of the analysis task it recorded

Internal OTS tool design is out of scope; only integration and usage evidence is documented.

## Runtime OTS Items

The following runtime OTS items have verification evidence in this section:

- ASP.NET Core (*aspnetcore.md*) — web application platform and Blazor Server component framework
- Entity Framework Core (*efcore.md*) — object-relational mapper and SQLite provider used for persistence
- git (*git.md*) — source control program that the ContentSources subsystem runs to read repositories (a runtime
  prerequisite of the server, not shipped with it)
- MailKit (*mailkit.md*) — mail library used by the Messaging subsystem to send e-mail and to build the messages
- Microsoft.AspNetCore.OpenApi (*openapi.md*) — OpenAPI document generator used by the Api subsystem
- Microsoft.AspNetCore.Authentication.OpenIdConnect (*openidconnect.md*) — OpenID Connect sign-in handler used by the
  Identity subsystem
- Otp.NET (*otpnet.md*) — one-time password library used by the Identity subsystem for the second factor
- System.Security.Cryptography.Pkcs (*pkcs.md*) — CMS signing library used to sign the PDF attestations
- TestResults (*testresults.md*) — test results library that writes the self-validation results
- YamlDotNet (*yamldotnet.md*) — YAML library that reads the review-sets of the configuration file of a repository

## OTS Tools

The following OTS tools have verification evidence in this section:

- BuildMark (*tools/buildmark.md*) — build-notes documentation tool
- bUnit (*tools/bunit.md*) — Blazor component testing library and in-memory test host
- CanvasNet (*tools/canvasnet.md*) — hero image rendering and comparison tool
- FileAssert (*tools/fileassert.md*) — document assertion tool
- FileSystemGlobbing (*tools/filesystemglobbing.md*) — glob pattern library used by the tests as a reference for the
  selection matcher
- LintMark (*tools/lintmark.md*) — Markdown lint and auto-fix tool
- OpenIddict (*tools/openiddict.md*) — OpenID Connect server library used by the tests as a fake identity provider
- Playwright (*tools/playwright.md*) — browser automation library used by the system tests
- PrintMark (*tools/printmark.md*) — Markdown-to-PDF document compiler
- ReqStream (*tools/reqstream.md*) — requirements traceability tool
- ReviewMark (*tools/reviewmark.md*) — file review enforcement tool
- SarifMark (*tools/sarifmark.md*) — SARIF report conversion tool
- SbomMark (*tools/sbommark.md*) — SBOM generation, checking, and reporting tool
- SonarMark (*tools/sonarmark.md*) — SonarCloud quality report tool
- SonarScanner (*tools/sonarscanner.md*) — SonarCloud static analysis scanner
- SysML2Tools (*tools/sysml2tools.md*) — architecture model validation and diagram rendering tool
- TextLint (*tools/textlint.md*) — spell-checking tool
- VersionMark (*tools/versionmark.md*) — tool-version documentation tool
- xUnit (*tools/xunit.md*) — unit-testing framework
- YamlLint (*tools/yamllint.md*) — YAML lint and auto-fix tool
