# OTS Software Integration Design

This document provides the integration and usage design for all Off-The-Shelf (OTS) software
items used by the ReviewCenter.

## Scope

OTS items are third-party tools and libraries consumed by the project. This document covers the
integration pattern and usage design for each item. The internal design of OTS items is out of
scope; only how this project integrates and uses each item is documented.

OTS items fall into two categories. Runtime OTS items ship with the product (or, for git, are run by it), and each
unit that uses one declares the dependency in the architecture model (`docs/sysml2/model/ots.sysml`). OTS tools
build, test, and document the product and never ship; they are the parts of the toolchain
(`docs/sysml2/model/tools.sysml`) shown below.

![Toolchain](ToolchainView.svg)

## Runtime OTS Items

The following runtime OTS items have integration design documentation:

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

The following OTS tools have integration design documentation:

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

## References

N/A
