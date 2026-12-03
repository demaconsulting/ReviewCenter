## SelfTest

### Verification Approach

The `SelfTest` subsystem is verified by integration tests defined in `SelfTestSubsystemTests.cs`. The workflows that
must see the real checks read the outcome of one shared in-process run of the real default validation
(`RealValidationRun`), which goes through `Program.Run` with a real `Context`, `--validate`, `--depth 3`, a TRX results
file, and a log file, both in folders that do not exist before the run; the suite pays for the real checks once there,
and once more in the process-level system test. The workflows that only need results files (JUnit, both formats,
unsupported extension) use `Validation.Run` with instant stand-in checks. No mocking is applied; `Context`, `Program`,
and `PathHelpers` all execute their real implementations. Temporary directories are used for result file output to keep
tests isolated and leave no permanent file-system side-effects.

### Test Environment

N/A - standard test environment. The real run needs `git` on the path, as the tool itself does.

### Acceptance Criteria

- All integration tests pass with zero failures.
- The real validation completes with exit code 0, ten tests passed, none skipped or failed, each
  line showing its elapsed time. A hung check is caught by the per-check deadline, which the
  `ValidationRunner` tests verify; how long the real run takes is not measured by a test.
- The real validation never creates the configured database and never runs or records the opt-in
  `ReviewCenter_ConfiguredDatabase`, `ReviewCenter_ConfiguredKeys` and `ReviewCenter_ConfiguredNotifications` checks.
- TRX and JUnit XML result files are generated with the correct XML root elements when valid
  file paths are supplied, and a skipped test is recorded as not executed.
- An unsupported result file extension produces exit code 1 and no file is created.
- The missing folders of the results file and the log file are created by the real run.
- A results file whose folder name is taken by a file produces one `Failed to write results file:` line on stderr and
  exit code 1.

### Test Scenarios

**SelfTestSubsystem_ValidationWorkflow_NoResultFiles_CompletesSuccessfully**:
The shared real run completes without error, exit code is 0, the validate flag is set, the
summary shows ten tests passed, and each of the ten `ReviewCenter_` tests has a passed line
with its elapsed time. This scenario is tested by
`SelfTestSubsystem_ValidationWorkflow_NoResultFiles_CompletesSuccessfully`.

**SelfTestSubsystem_ValidationWorkflow_WithTrxFile_GeneratesResults**: The shared real run
wrote a TRX file containing the `<TestRun` XML element and ten passed results with the names
of the ten tests, and none failed or not executed. This scenario is tested by
`SelfTestSubsystem_ValidationWorkflow_WithTrxFile_GeneratesResults`.

**SelfTestSubsystem_ValidationWorkflow_DefaultRun_IsHermetic**: The real run, in a process whose
environment configures a database file that does not exist, does not create that file, and
neither the log nor the TRX mention the configured-database check. This scenario is tested by
`SelfTestSubsystem_ValidationWorkflow_DefaultRun_IsHermetic`.

**SelfTestSubsystem_ValidationWorkflow_RealProcessRun_LeavesNoTemporaryFiles**: The real
`--validate` process runs with a private empty `TEMP` folder; it exits with code 0 and the
folder is empty afterwards. This scenario is tested by
`SelfTestSubsystem_ValidationWorkflow_RealProcessRun_LeavesNoTemporaryFiles`.

**SelfTestSubsystem_ValidationWorkflow_RealProcessRun_ListensOnEphemeralLoopbackPort**: The real
process runs with all-interface listen addresses on one port in its environment; it exits with
code 0, the host check reports a loopback address `127.0.0.1` with a port from 1 to 65535, and
that port is not the configured one. This scenario is tested by
`SelfTestSubsystem_ValidationWorkflow_RealProcessRun_ListensOnEphemeralLoopbackPort`.

**SelfTestSubsystem_ValidationWorkflow_RealProcessRun_ReadsNoDeploymentConfiguration**: The real
process runs with invalid `appsettings.json` files and an environment that names another
environment and provider; it exits with code 0, ten of ten checks pass, none fails and no
`ReviewCenter_Configured` check appears in the output. This scenario is tested by
`SelfTestSubsystem_ValidationWorkflow_RealProcessRun_ReadsNoDeploymentConfiguration`.

**SelfTestSubsystem_ValidationWorkflow_RealProcessRun_TouchesNoConfiguredDatabaseOrKeyRing**: The
real process runs with a database, key ring and certificate configured in a sentinel folder; it
exits with code 0, the output holds no configured-database or configured-keys check, and the
sentinel folder is still empty. This scenario is tested by
`SelfTestSubsystem_ValidationWorkflow_RealProcessRun_TouchesNoConfiguredDatabaseOrKeyRing`.

**SelfTestSubsystem_ValidationWorkflow_WithJUnitFile_GeneratesResults**: `Validation.Run` is
called with stand-in checks and a context whose `ResultsFile` points to a temporary `.xml` path;
a JUnit XML file containing the `<testsuites` XML element and the check names is created and
exit code is 0. This scenario is tested by
`SelfTestSubsystem_ValidationWorkflow_WithJUnitFile_GeneratesResults`.

**SelfTestSubsystem_ValidationWorkflow_WithBothResultFiles_GeneratesBothResults**: Two separate
`Validation.Run` calls with a passing and a skipped stand-in check are made, one targeting a
`.trx` path and one targeting a `.xml` path; both files are created with the correct root XML
elements, the TRX records `NotExecuted`, the JUnit file records `<skipped`, and exit code is 0
for each run. This scenario is tested by
`SelfTestSubsystem_ValidationWorkflow_WithBothResultFiles_GeneratesBothResults`.

**SelfTestSubsystem_ValidationWorkflow_WithUnsupportedExtension_EmitsErrorAndNoFile**:
`Validation.Run` is called with a context whose `ResultsFile` has a `.bad` extension; no file
is created at the specified path, `context.ExitCode` is 1, and an error message identifying the
unsupported format is written via `context.WriteError`. This scenario is tested by
`SelfTestSubsystem_ValidationWorkflow_WithUnsupportedExtension_EmitsErrorAndNoFile`.

**SelfTestSubsystem_ValidationWorkflow_ResultsInMissingFolder_GeneratesResults**: The shared real run, whose TRX
results file and log file were in folders that did not exist before the run, exits with code 0, the folders exist
afterwards, and the TRX file contains the `<TestRun` XML element. This scenario is tested by
`SelfTestSubsystem_ValidationWorkflow_ResultsInMissingFolder_GeneratesResults`.

**SelfTestSubsystem_ValidationWorkflow_ResultsFolderBlocked_EmitsErrorWithExitCodeOne**: `Validation.Run` is called
with a stand-in check and a context whose `ResultsFile` is below an existing file; `context.ExitCode` is 1 and
standard error holds exactly one line, which starts with `Failed to write results file:`. This scenario is tested by
`SelfTestSubsystem_ValidationWorkflow_ResultsFolderBlocked_EmitsErrorWithExitCodeOne`.
