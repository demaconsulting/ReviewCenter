# ReviewCenter Architecture

## Purpose

ReviewCenter is a self-hosted DEMA Consulting web service for performing formal code reviews in regulated projects.
It fits the Continuous Compliance approach: review evidence is produced, stored, and published as a routine part of
the delivery pipeline rather than assembled by hand at the end of a project.

- **What is reviewed**: reviewers examine a set of files, the "current files", optionally shown as a delta against an
  earlier "baseline" review.
- **Review activities**: reviewers discuss code in threaded comments anchored to a file or line range, answer a
  project checklist (Pass/Fail/N/A plus notes), and sign the outcome using 21 CFR Part 11 / EU Annex 11 style
  electronic signatures that require re-authentication.
- **Stakeholders**: authors, reviewers (primary and alternate), project admins, system admins, auditors, and CI
  pipelines running ReviewMark.
- **ReviewMark relationship**: ReviewMark (a separate DEMA tool) acts as the CLI front-end. It creates reviews
  through the API and consumes completed review evidence through its existing `evidence-source: type: url`
  index.json mechanism.

## Scope

**Included**:

- the ReviewCenter server software package (one System)
- the in-repo ReviewCenter.Puppet agent tool (development tooling, not distributed)
- tests: unit, subsystem, Playwright end-to-end system tests, and ReviewMark fingerprint/index contract tests

**Excluded or deferred**:

- ReviewMark itself (a separate repository and product)
- the PDF evidence export and PDF/A (deferred; the review record is viewed as a web report for now)
- EF Core migrations (deferred; schema created directly for now)
- AI-assisted review (deferred; likely an Azure OpenAI Service account)
- outgoing webhooks and git-host status posting
- multi-instance/high-availability deployment
- OpenTelemetry
- multi-tenancy (one organization per instance; separate instances per project are also allowed)
- additional login methods (LDAP, SAML, Windows)

Expected scale is small: under 50 users and tens of concurrent reviews per instance.

## Technology Stack

- **Platform and language**: C# on .NET 10 (net10.0 only).
- **Web**: ASP.NET Core with a Blazor Server (interactive server rendering) UI. The diff viewer uses the Monaco editor
  through JS interop, in side-by-side diff mode with line-range decorations for comment anchors.
- **Data**: EF Core with SQLite, PostgreSQL and SQL Server providers, selected in appsettings.json. File snapshots are
  stored in the database.
- **Identity**: ASP.NET Core Identity for local accounts (password policy, optional TOTP MFA) and OpenID Connect for
  external identity providers. ASP.NET Data Protection encrypts secrets at rest.
- **Git**: git CLI on the host, via a bare mirror cache.
- **Email**: SMTP.
- **Logging**: Microsoft.Extensions.Logging structured logging.
- **Testing**: xUnit v3. Playwright for .NET (headless Chromium), wrapped by the test-support Puppeting library, is used
  for the browser system tests and by the Puppet tool.
- **Distribution**: self-contained, single-file executables (plus wwwroot assets) for win-x64 and linux-x64. There is
  no NuGet dotnet-tool package any more.
- **Hosting**: single instance behind a reverse proxy (nginx/IIS/Traefik) that terminates TLS, using ASP.NET
  forwarded-headers middleware.
- **Compliance tooling**: ReqStream, ReviewMark, SysML2Tools, PrintMark, SbomMark.

## Software Structure

ReviewCenter is delivered as one Software Package containing one System. The System is divided into the Subsystems
shown below. Units are defined within each Subsystem during detailed design.

```text
ReviewCenter (Software Package: self-contained executables win-x64 / linux-x64)
└── ReviewCenterSystem
    ├── Web (Blazor Server UI)
    │   ├── Pages - dashboard/inbox, projects, review list, review workspace, report view,
    │   │           project admin, system admin, personal access tokens
    │   ├── DiffViewer - Monaco interop; current files vs optional baseline review; line-range anchors
    │   ├── CommentThreads - threads anchored to file / line range; replies, @mentions, resolve/reopen
    │   ├── ChecklistPanel - Pass / Fail / N/A answers + notes
    │   ├── ChecklistEditor - project checklist authoring (versioned)
    │   ├── SignOff - verdict, signature manifest, re-authentication ceremony
    │   └── ReviewReport - read-only review record (the evidence view)
    ├── Api - REST (unversioned, OpenAPI published): create Draft review (upload | git ref + expected
    │         fingerprint), review status, evidence index.json for ReviewMark
    ├── Identity
    │   ├── LocalAccounts - ASP.NET Core Identity, password policy, optional TOTP MFA
    │   ├── OidcLogin - external identity provider login, claim mapping
    │   ├── ReAuthentication - fresh credential proof for signing (password+MFA, or OIDC
    │   │                      prompt=login/max_age=0 with auth_time check)
    │   ├── PersonalAccessTokens - per-user, hashed at rest, expiring, revocable; never valid for signing
    │   └── Authorization - system admin; per-project roles (project admin, author, reviewer-eligible)
    ├── Core (separate assembly)
    │   ├── Domain - Project, ChecklistTemplate/Version, RoleSlot, Review, FileSet, FileSnapshot,
    │   │            CommentThread, ChecklistAnswer, Verdict, Signature, ReviewLink (rework-of / baseline)
    │   ├── ReviewLifecycle - rule-driven state machine
    │   ├── Fingerprint - ReviewMark-compatible content fingerprint
    │   ├── RecordDigest - canonical serialization + SHA-256 of the review record
    │   ├── Signing - signature manifest, digest binding, invalidation
    │   ├── AuditTrail - append-only, hash-chained change log
    │   ├── DomainEvents - feeds AuditTrail, Notifications, future Reporting
    │   └── Notifications - event to recipient rules
    ├── Storage - EF Core DbContext; SQLite / PostgreSQL / SQL Server; snapshots in DB
    ├── ContentSources
    │   ├── UploadSource - uploaded bytes stored verbatim
    │   └── GitSource - git CLI, bare mirror cache, applies .gitattributes text/eol (LF checkout)
    ├── Evidence - ReviewMark-compatible index.json; report data for the ReviewReport view
    ├── Messaging - in-app inbox; SMTP email (built-in templates, per-user opt-out)
    └── Hosting - startup, appsettings binding + startup validation, forwarded headers,
                  structured logging, CLI verbs (serve; migrate reserved for later)

Test support and development tooling (in repo, not distributed)
├── ReviewCenter.Puppeting - in-process Playwright browser for the system tests (test/)
└── ReviewCenter.Puppet - persistent-browser CLI for AI agents, built on Puppeting (tools/)

OTS: ASP.NET Core, Blazor, EF Core + providers, ASP.NET Core Identity, Monaco editor, git CLI,
     Playwright, xUnit v3
External systems: ReviewMark, OIDC identity provider, git hosts, SMTP server, reverse proxy
```

### Subsystem Responsibilities

**Web** is the Blazor Server user interface. It renders pages, the Monaco-based diff viewer, comment threads, the
checklist panel and editor, the sign-off ceremony, and the read-only review report. It contains no business rules; all
state changes go through Core services and are authorized by Identity.

**Api** exposes the unversioned REST surface used by ReviewMark and other automation. It creates Draft reviews from an
upload or from a git reference with an expected fingerprint, reports review status, and serves the evidence
index.json. It authenticates callers with personal access tokens and never creates or signs anything on behalf of a
human reviewer.

**Identity** owns authentication and authorization. It provides local accounts, OpenID Connect login, the
re-authentication proofs required for signing, personal access tokens, and the system and per-project role checks. It
does not know about review content.

**Core** is a separate, non-distributed assembly holding the domain model and all rules: the review lifecycle state
machine, the content fingerprint, the record digest, signing and signature invalidation, the hash-chained audit
trail, domain events, and notification rules. Core has no dependency on the web framework, which gives the project a
clean test boundary.

**Storage** implements persistence with an EF Core DbContext over SQLite, PostgreSQL, or SQL Server, chosen in
configuration. It stores file snapshots in the database alongside the review record.

**ContentSources** turns an external reference into an immutable set of file snapshots behind one abstraction.
UploadSource keeps uploaded bytes verbatim. GitSource uses the git CLI and a bare mirror cache and applies
`.gitattributes` text and eol rules to reproduce an LF checkout.

**Evidence** produces the ReviewMark-compatible index.json and the report data behind the ReviewReport view. It reads
completed reviews and never modifies them.

**Messaging** delivers notifications to the in-app inbox and, with built-in templates and per-user opt-out, by SMTP
email. It consumes domain events and has no other inputs. The e-mail side is implemented: the settings, the SMTP and
file senders, the confirmation of an address with a code, the choice of a notification mode, and the worker that mails
the news of the inbox (see Implementation Status); it is off by default.

**Hosting** composes the application: startup, appsettings binding with startup validation, forwarded-headers
handling, structured logging, and the command-line verbs (`serve` now; `migrate` reserved for later).

### Review Lifecycle

```text
Draft → Open → Concluding (verdict proposed: Pass | Fail) → Signing → Closed (Pass | Fail)
  any change to signed content invalidates all signatures and returns the review to Concluding
Closed(Fail) ──rework-of──▶ new Review
```

A review is created as Draft (typically through the API), then a human assigns reviewer slots and opens it. Reviewers
comment and answer the checklist while it is Open. A verdict is proposed in Concluding, and signatures are collected
in Signing. The review is Closed only when every required signature carries the current record digest. A closed Fail
review is final; follow-up work is a new review linked to it by a rework-of reference. The state machine is rule
driven so that future workflows can be added without restructuring it.

Implementation note (ballots): the shipped lifecycle is simpler than this target design. The only stored state is
`Draft`; there are no Open, Concluding, or Signing states, and the outcome is derived. Each reviewer slot answers the
checklist in its own ballot, which is a draft until the reviewer submits it. The submitted ballots are consolidated
into agreed, disputed, and pending checks, and that standing yields a provisional outcome. When every slot has signed
the current record digest, the review is concluded as Approved or Rejected (the shipped names for Pass and Fail).
An agreed Fail does not block signing, but a Rejected review needs a written conclusion text; a disputed check or an
open thread does block it. A concluded review is locked, and a project administrator can reopen it with a reason,
which is why a concluded Rejected review is not final in the shipped product. Follow-up work is a new review that
follows the earlier one.

### Puppet

ReviewCenter.Puppet is a small Playwright-based helper (`puppet start`, then one `puppet <command>` per shell call)
that keeps one persistent headless browser open so AI agents can drive the real user interface during development.
It is a minimal helper and is kept as small and simple as possible; see `tools/puppet/README.md`. It is not part of the
system design: like other test tooling it has no requirements, design, or verification documents and is verified by
its automated tests.

- **Selectors**: the UI exposes stable `data-testid` attributes.
- **Shared engine**: the browser automation is the Puppeting test-support library
  (`test/DemaConsulting.ReviewCenter.Puppeting`). The system tests create its `PuppetBrowser` in-process and call its
  methods; the Puppet CLI hosts the same class in its daemon. Regulated evidence (the system tests) therefore never
  depends on the non-regulated CLI.

## Architectural Decisions

1. **Single software package**: there is one software package. Core is a separate assembly, but it is a Subsystem and
   is not distributed. Reason: only the server consumes it, and the separate assembly gives a test boundary.
2. **ReviewMark as the CLI**: there is no ReviewCenter CLI client. Reason: avoids duplicating ReviewMark's review-set
   and fingerprint knowledge.
3. **Puppet is dev tooling**: Puppet is in-repo development tooling and is not shipped. Reason: it exists to let
   agents exercise the UI, and end users have no need for it. The system tests use the Puppeting library, not the CLI.
4. **Self-hosted, single organization per instance**: deployment is self-hosted with one organization per instance and
   many projects, and projects may also run separate instances. Reason: small scale, and regulated users host their
   own evidence.
5. **Blazor Server UI with Monaco**: Blazor Server plus Monaco. Reason: everything stays in C#, and Monaco provides a
   mature diff view.
6. **Three database providers, snapshots in the DB**: SQLite, PostgreSQL, and SQL Server are supported, with file
   snapshots stored in the DB. Reason: small scale and simple backup.
7. **Local accounts plus OIDC, Part 11 style signatures**: local accounts plus OIDC, with Part 11 / Annex 11 style
   signatures. Reason: regulated projects need attributable and binding approval. Details:
   - **Manifest**: printed name, UTC date/time, and meaning (for example "Reviewer - QA slot", "Author").
   - **Re-authentication**: required for every signature.
   - **Audit trail**: a hash-chained audit trail.
8. **Role-slot reviewer model**: the project defines role slots, and each slot has a primary and alternates; any one of
   them may fill it. The author also signs. Reason: projects need named responsibilities without blocking on one
   person's availability.
9. **The verdict is what is signed**: a Fail verdict is a valid, final record that later rework reviews reference. A
   Pass verdict requires no Fail checklist answers and all threads resolved. Reason: failed reviews are legitimate
   evidence. Implementation note (ballots): the shipped outcomes are Approved and Rejected, derived from the agreed
   ballots. An agreed Fail answer does not block signing; it makes the outcome Rejected, which needs a conclusion
   text. Unanswered or disputed checks and every open thread block signing, whichever the outcome. A
   Rejected review can be reopened by a project administrator, so it is not final.
10. **Per-project checklists**: one checklist per project, authored in the UI and versioned. Each review freezes the
    checklist version it uses. Reason: later edits must never alter past evidence.
11. **Two content sources behind one abstraction**: upload and git share one interface. Reason: callers should not
    care where files originate, and both must yield identical immutable evidence. Details:
    - **Upload**: bytes are used verbatim.
    - **Git**: the git CLI applies .gitattributes eol rules and assumes an LF checkout, matching the recommended
      `* text=auto eol=lf`.
    - **Snapshot at creation**: git content is snapshotted into the DB when the review is created. Reason: evidence
      never depends on the repository staying reachable.
    - **Fingerprint check**: the caller supplies the expected fingerprint, and a mismatch rejects creation.
12. **A review certifies only the current files**: the baseline is an optional reading aid chosen by picking a prior
    review. It defaults to the latest closed review with the same review-set id and is never part of the evidence
    claim. The baseline reference IS included in the record digest, for transparency. Reason: the evidence claim
    stays simple (these files were reviewed), while the record still shows what the reviewers were shown.
13. **Two-digest model**: a content fingerprint and a record digest. Reason: one digest links evidence to the code in
    CI, which has only the files; the other binds signatures to the full record, as Part 11 requires. Details:
    - **Content fingerprint**: uses ReviewMark's exact algorithm. Each file's raw bytes are hashed with SHA-256 and
      written as lowercase hex. The hex strings are sorted by ordinal comparison, concatenated with no separator,
      UTF-8 encoded and SHA-256 hashed again, giving 64 lowercase hex characters. It is content-only and ignores
      paths. It identifies WHICH files were reviewed and is published in index.json.
    - **Record digest**: SHA-256 over a canonical serialization of the review id, content fingerprint, baseline
      reference, file list (path + hash), checklist version, answers and notes, thread contents and states, verdict,
      and signature meaning. It is WHAT each signer approved. Implementation note (ballots): the shipped digest is
      versioned (`ReviewCenter record v2`; nothing of an earlier version was released). It binds the source and
      changes, the frozen checklist, the consolidated standing of the submitted ballots, the conclusion text, the
      comments included in the report, and the reopen count. Drafts, justifications, answerers, and times are not
      covered, and neither is whether a thread is open. A separate ballots fingerprint
      (`ReviewCenter ballots v1`) identifies the submitted ballots in the attestation appendix; it is not signed.
    - **Approval condition**: the review is complete only when all signatures carry the current record digest. Any
      change clears all signatures.
14. **Fingerprint algorithm ownership**: the fingerprint algorithm is duplicated in ReviewCenter and guarded by
    contract tests with known vectors. Reason: ReviewMark keeps it internal.
15. **Personal access tokens**: any user, including admins, can create PATs. An admin places one in CI as a secret for
    ReviewMark (basic credentials via env vars). PATs act as their user, are hashed at rest, expire and are
    revocable, and can never sign. Reviews created through the API start as Draft until a human assigns slots and
    opens them in the UI. Reason: automation can start a review, but only people can take part in it.
    Implementation note (slice 9a): a token is sent as a bearer token and is accepted only on `/api`; a token never
    opens a page and the cookie is ignored on `/api`. "Can never sign" is enforced in `SigningService` (which also
    refuses a token for reviewer slots), not only in the routes. A token is looked up by its SHA-256 hash, and its
    separate, random display id is only a label for the lists and the audit trail.
    Implementation note (slice 9b): ReviewMark can send only HTTP Basic credentials, so `/api` also accepts a token as
    the password of HTTP Basic credentials (the user name is ignored). It is the same token with the same checks,
    throttle and audit record, a refusal is the same generic 401 (which now offers both schemes), and Basic is still
    never valid for signing or for a page.
16. **Unversioned API**: the API is unversioned. It is protected by a committed OpenAPI snapshot (CI fails on
    unintended diffs) and by ReviewMark contract tests (index.json schema, fingerprint vectors). Reason: there is a
    single known consumer, and the snapshot and contract tests make breaking changes visible. Implementation note
    (slice 9a): the snapshot is `docs/api/openapi.json`, compared with the generated document by a test; the ReviewMark
    contract tests (slice 9b) check the `index.json` against a committed golden file and the fingerprint against an
    independent implementation of the ReviewMark algorithm.
17. **Evidence is a web report for now**: the review record is a web report view. Reason: it delivers usable evidence
    sooner than a PDF pipeline. Details:
    - **Report**: evidence is a web report view for now.
    - **index.json**: entries have `id`, `fingerprint`, `date`, `result` (pass|fail) and `file`. Implementation note
      (slice 9b): `file` points to the signed attestation PDF (the API address, built from the request), not to the
      report; only `pass` entries exist, because a review with a failed answer cannot be completed; and only completed
      reviews that were planned from a review-set are listed, one entry for each id and fingerprint.
    - **PDF**: PDF/A export is deferred, and the library choice is open (PDFsharp went commercial).
18. **Database migrations deferred**: no EF migrations for now; the schema is created directly. There will be an
    explicit `migrate` CLI verb later. Tests run on SQLite only. Reason: the product is pre-release, so there is no
    deployed data to upgrade.
19. **Git credentials**: kept in an admin-only repository registry (a repository has a location and an optional user
    name and token; projects pick a registered repository), encrypted at rest with ASP.NET Data Protection, with the
    key ring stored outside the DB. The token is write-only in the UI and reaches git only through the environment of
    the git child process. The key ring is protected at rest by Windows DPAPI or by an operator-supplied certificate;
    where neither is available (Linux and macOS) only the permissions of its folder protect it, with a warning at every
    start, and losing it makes the stored tokens unreadable. Reason: a database leak alone must not expose repository
    credentials.
20. **Hosting**: single instance behind a reverse proxy that terminates TLS. Re-authentication is application-level,
    so the proxy does not affect it. Forwarded headers must be configured so redirect URLs and cookies use the public
    HTTPS origin. Database backups are the operator's responsibility. Logging is structured only. Reason: this
    matches the small-scale, self-hosted deployment model and keeps operations simple.
21. **Distribution**: self-contained single-file net10.0 executables for win-x64 and linux-x64, with no NuGet tool.
    The CI/release pipeline builds them natively on each OS, packages them as a zip (Windows) or tar.gz (Linux) with a
    SHA-256 checksum, runs `--validate` and a `serve` smoke test against the extracted executable, and attaches the
    archives to the GitHub release. Reason: operators install a service, not a developer tool, and should not need a
    .NET runtime.
22. **Notifications**: in-app inbox plus SMTP email only. Reason: these cover the review workflow at this scale, and
    webhooks and git-host status posting are out of scope.
23. **Designed-in extension points**: ReviewLifecycle is a rule-driven state machine (future workflows, rounds,
    sign-off order). DomainEvents and AuditTrail are the data source for future reporting and metrics. AI-assisted
    review is a future API participant, flagged as AI and never able to sign. Reason: deferred features should not
    require restructuring the core.

## Implementation Status

The architecture above is the target design; the slices below are implemented, and where a shipped behavior differs
from the target design, an implementation note says so:

- **Implemented, slice 1 (platform)**: Hosting (the ASP.NET Core server host and its logging), Web (the Blazor Server
  home page with a health endpoint), the command-line interface (`serve`, `--urls`, and the template options), and
  the Puppet developer tool (`tools/puppet`), a minimal helper that drives the web interface through one persistent
  headless Chromium, one command per invocation.
- **Implemented, slice 2 (projects and reviews)**: Core (`Fingerprint`, `ProjectService`, `ReviewService`) in its own
  assembly, `DemaConsulting.ReviewCenter.Core`, with no dependency on the web or the database; Storage (EF Core
  with SQLite, `ReviewStore`, `DatabaseSetup`, schema created with `EnsureCreated`, no migrations; SQLite only, with
  the provider chosen by `Database:Provider` as the seam for PostgreSQL and SQL Server); and three Web pages
  (`/projects`, `/projects/{id}`, `/projects/{id}/reviews/{id}`). A review is created from uploaded files, is in the
  `Draft` state only, and has a ReviewMark-compatible content fingerprint (known answers verified against the
  ReviewMark `--elaborate` output). Upload limits are 2 MiB per file, 200 files and 20 MiB per review, and only the
  file name of an uploaded file is kept. Every interactive element has a `data-testid`, so tests and the Puppet can
  address it. The files are documented in `docs/design`, `docs/verification`, `docs/reqstream` and `docs/sysml2`.
- **Temporary limitation**: there is no authentication; the server has a single anonymous operator. Identity (decisions
  on roles and sign-off) comes in a later slice, and the server must only be exposed on `localhost` or a trusted
  network until then.
- **Implemented, slice 7a-1 (git content source)**: the repository registry (`RepositoryService`, admin-only
  `/repositories` page, write-only encrypted tokens, disable and enable only), the file selection patterns
  (`SelectionMatcher`), revision validation (`RevisionValidator`), and the ContentSources subsystem (`GitRunner`,
  `GitSource`, `CredentialProtector`), which reads repositories through the installed git into bare mirrors. The Data
  Protection key ring and the git cache are kept beside the database by
  default.
- **Implemented, slice 7a (reviews from a git repository)**: a review can be created from the files that changed between
  an optional baseline revision and a head revision of a registered repository and match a selection. The changed
  files (path, change kind, baseline and head content), both resolved commits, and the selection are frozen in the
  database, so nothing is read from the repository afterwards; a selection with no changed file is refused
  (`NothingToReview`). The fingerprint covers the files at the head; the record digest also binds the
  source, the selection, and every change; line comments are refused on deleted files. The project page has an upload
  or repository source choice, and the review page shows the change kind of each file and a Head or Baseline view of a
  modified file (no diff highlighting). The 7a-1 note that reviews do not use the repository registry no longer
  applies. Development databases created before this slice must be recreated (no migrations).
- **Implemented, slice 7b-1 (planning core)**: the Core `ReviewPlanner` plans the reviews that a head revision needs
  from the `reviews:` list of the repository's `.reviewmark.yaml` (read by the ContentSources `ReviewMarkConfigParser`,
  with the single new OTS dependency YamlDotNet): a full review, the changes since a given revision, or the changes
  since the last approved review of the same review-set, with a fallback to a full review when that baseline is not an
  ancestor (a new `IsAncestorAsync` on the git session) or the selection changed. A review records its review-set id,
  and the record digest also binds it. The plan page is slice 7b-2.
- **Implemented, slice 7b-2 (plan page)**: the Web `PlanPage` at `/projects/{id}/plan` (linked from the project page
  when a repository is enabled) takes a repository, a head revision, and a baseline choice (none, a given revision, or
  the last approved review), shows one summary sentence, the sets that need a review first (ticked), the sets that
  cannot be planned and those already filed only when present, and the empty sets collapsed, and creates the ticked
  reviews with a result for each. The review page shows the review-set of a planned review. The planner now turns an
  unexpected fault of one review into a failed result with a generic message, so the other reviews of the batch are
  kept.
- **Implemented, slice 7c (diff viewer and deep links)**: the Core `LineDiff` (Myers line diff, bounded by 10,000 lines
  per side and 2,000 changed lines) and `ReviewService.GetDiffAsync` give the review page a side-by-side Diff view for a
  changed file, with unchanged lines collapsed and a plain "too large" fallback. A thread is anchored to the Head or the
  Baseline side (`ThreadSide`, stored with the thread, shown as "Before" or "After"), and the record digest also binds
  the side. Links address one file, line (`?line=`, `&side=baseline`), or thread
  (`/reviews/{id}/threads/{n}`), survive a sign-in (`ReturnUrl`, open-redirect safe), and the address follows the
  selection (`replaceUrl`). Development databases created before this slice must be recreated.
- **Implemented, slice 8 (signed PDF attestation)**: the Evidence subsystem (`PdfDocumentWriter`,
  `AttestationRenderer`, `AttestationSigner`, `AttestationKeyProvider`, `AttestationService`, `AttestationEndpoint`)
  makes a signed PDF of a concluded review (Approved or Rejected; a Rejected one is marked REJECTED) at
  `/projects/{id}/reviews/{reviewId}/attestation.pdf`, signed with a
  self-signed key (development and test) or a certificate from a certificate store, and records `attestation.generated`.
  The PDF carries the findings and included comments, the conclusion and a ballots appendix; a comment that was not
  included is never printed.
  Azure Key Vault and an RFC 3161 time stamp authority are planned, not implemented.
- **Implemented, slice 9a (personal access tokens and /api)**: any signed-in user creates, lists and revokes personal
  access tokens on the account page (a name, 30, 90 or 365 days, at most 20 active tokens, the value shown once, only
  its hash stored; the Core `PersonalAccessTokenService` and the Storage `PersonalAccessTokenStore`). The new Api
  subsystem (`ApiTokenAuthentication`, `ApiEndpoints`, `ApiDocument`) serves a JSON API under `/api` that accepts a
  token and nothing else: it lists projects and reviews, reads a review, creates a Draft review from files or from the
  changes of a registered repository (flagged on the review as created through the API, with its creator), and downloads
  the attestation of a complete review. The OpenAPI document is served at `/api/openapi.json` and a committed snapshot
  (`docs/api/openapi.json`) is compared with it in a test. A token never signs and never opens a page; the former is
  enforced in the Core `SigningService`, not only in the routes. The API masks the details of a review for the actor of
  a token like the UI does (a token is never the lead or an auditor, so it sees the standing only after its owner has
  submitted a ballot, or when the review has a single slot or is concluded), and the review resource carries the outcome
  and the thread counts per kind. Development databases created before this slice must be recreated (no migrations).
- **Implemented, slice 9b (evidence index for ReviewMark)**: `GET /api/projects/{projectId}/evidence/index.json` serves
  the completed reviews of a project as the ReviewMark evidence index (the new Evidence unit `EvidenceIndexService`):
  only `pass` entries, only reviews planned from a review-set, one entry for each id and fingerprint, in a fixed order,
  with the absolute address of the attestation as `file`. The `/api` routes also accept HTTP Basic credentials with the
  token as the password, so ReviewMark can read the index with its `evidence-source` credentials. ReviewMark contract
  tests (a golden file and an independent fingerprint check) and a user guide section cover it. Reviews created by
  upload, by a manual repository choice or through the API have no review-set id and are not listed; an optional
  review-set id in the API is a possible follow-up.
- **Implemented, slice 10a (project-based access control)**: a user sees a project only as a member (project role
  `User` or `ProjectAdmin`) or as a system administrator; a project that is hidden looks like a project that does not
  exist on every page, on the API and for signing. Only a system administrator creates projects. Access is resolved
  again on every request, so a change of a membership takes effect with the next call. Development databases created
  before this slice must be recreated (no migrations).
- **Implemented, slice 10b (project members)**: a project admin (or a system administrator) manages the members of the
  project on the project page, with no user list: a member is added by the exact user name (one generic answer for a
  missing or disabled user, throttled to 10 failures in 10 minutes per actor, failures audited as
  `project.member-add-failed`), or by creating a local account for the project, which gets a generated temporary
  password shown once (stored only as a hash, never audited) and the must-change-password flag
  (`Users.MustChangePassword`): until the user changes the password no project access, token or signature is granted
  and the cookie is replaced by a restricted one. The rule that a project keeps at least one enabled project admin is
  enforced inside the store's serializable audit transaction. A project audit trail page (`/projects/{id}/audit`)
  shows the events of that project only, and the review page marks an assignee who is no longer a member. Development
  databases created before this slice must be recreated (no migrations; the new `Users.MustChangePassword` column).
- **Implemented (e-mail notifications, first part)**: the Messaging subsystem has the settings of the `Notifications`
  section (off by default, and not read while off; every value is bounded and checked at the start, with a message that
  names the setting and never the password), two senders (SMTP, and a file sender that writes `.eml` files for
  demonstrations), and the confirmation of an e-mail address: a user enters an address on the Account page, the server
  mails a six-digit code (stored only as a salted hash, valid for 30 minutes, 5 attempts, 60 seconds between mails,
  at most 3 mails a day for a user and for an address), and the user types it back. The address is visible only to its
  owner; the audit trail records that an address was entered, confirmed, or removed, without the address or the code.
  Two new tables hold this, `NotificationPreferences` and `NotificationSendLog`; the schema is still created directly,
  so a database that was created before this slice must be recreated before notifications are turned on (the server
  refuses to start with notifications on and without the tables). The opt-in `ReviewCenter_ConfiguredNotifications`
  check of `--validate --check-config` examines the settings without any network.
- **Implemented (e-mail notifications, mails about reviews)**: a user with a confirmed address chooses a notification
  mode on the Account page: no e-mail (the default), a daily summary, or every change. A background worker, registered
  for the web host only and only while the feature is on with a transport, runs a pass at the polling interval
  (`Notifications:PollSeconds`). For each user with a mode it reads the inbox as that user (so masking and visibility
  hold: a mail never tells more than the user sees after the sign-in, and a hidden ballot stays hidden), finds the items
  that are new, and mails them: in the mode Every after a quiet batch window (`BatchWindowSeconds`), in the mode Daily
  once for each local date from the digest hour (`DigestHour`, `TimeZone`). A mail names the kind of news, the project,
  and the review (the title when `IncludeTitles` is on) and links to the review, which needs a sign-in; it never holds
  comments, answers, verdicts, or outcomes. Turning a mode on starts after a baseline, so no backlog is mailed. Each
  item is mailed once; delivery is at-least-once (a failed send is retried five times with growing waits, and a crash
  between the send and the record can repeat one mail). A cap per user (24 a day) and for the server
  (`MaxMailsPerHour`) defers mail. An actor that signed in with an API token never receives mail or sets a mode. The
  mode is audited without the address. The table `NotifiedItems` and the columns of the mode and the dispatch state are
  new, so a database of the first part of the e-mail notifications must be recreated too (the server refuses to start
  with notifications on and without them).
- **Planned and deferred**: database migrations, further database providers, and the rest of Core and
  Storage that the target design describes. They have no code, requirements,
  design documents, or verification documents yet (the Api subsystem and the review lifecycle, with ballots, signing,
  and conclusion, are implemented), so the
  SysML2 model and the design documentation describe the implemented items only and are deliberately partial.
- **Pipeline**: the CI/release pipeline builds net10.0 only and publishes the self-contained win-x64 and linux-x64
  executables (see decision 21). The Core assembly is bundled into the single-file executable; the native SQLite
  library (`e_sqlite3.dll` or `libe_sqlite3.so`) stays a separate file beside the executable, next to the web assets,
  so the archive must be kept together. CI installs Chromium so the browser system tests run and are linked to their
  requirements. The release workflow attaches the archives and checksums to the GitHub release.

## Open Concerns

1. 🟡 **MEDIUM** PDF evidence library: the choice is deferred. Needs a non-commercial-license library that can write
   the Keywords metadata and eventually PDF/A.
2. 🟡 **MEDIUM** Database migrations: deferred, so there is no upgrade path until implemented. Schema changes before
   then require recreating the database. `EnsureCreated` also has a known race if two server instances start on a new
   database at the same time; run a single instance (decision 20).
3. 🟡 **MEDIUM** GitSource fidelity: verify early that the git CLI filter approach reproduces the CI checkout bytes,
   including LFS and binary files.
4. ✅ **RESOLVED** ReviewMark `file` field: ReviewMark (2.0.0, unchanged since 1.4.0) only prints `file`, and the index
   points it at the PDF attestation. The contract tests cover the schema and the matching rules.
5. 🟢 **LOW** Provider coverage: testing on SQLite only leaves PostgreSQL/SQL Server provider differences unverified.
6. 🟢 **LOW** AI-assisted review: deferred, with identity and role details to be designed.
