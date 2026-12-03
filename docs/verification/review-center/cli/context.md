### Context

#### Verification Approach

`Context` is verified with unit tests defined in `ContextTests.cs`. `Context` depends on .NET BCL types
(`Console`, `StreamWriter`) and on `PathHelpers` for creating the log folder; these are used as they are, so no
mocking or test doubles are required.
Tests call `Context.Create` with controlled argument arrays, inspect the resulting properties
and exit codes, and verify output written to captured streams.

#### Test Environment

N/A - standard test environment.

#### Acceptance Criteria

- All unit tests pass with zero failures.
- All flag properties are correctly set for each recognized argument.
- `ArgumentException` is thrown for all unknown or malformed arguments, including an option of the tool given in place
  of a required value (`InvalidArgs-OptionAsValue`), and its message has no parameter-name suffix
  (`InvalidArgs-PlainMessage`); a value that starts with `-` or is a verb name is accepted (`InvalidArgs-DashValue`).
- The folder of the log file is created when it does not exist (`LogOutput-MissingFolder`), and a folder that cannot
  be created is reported with an `InvalidOperationException` (`LogFailure-Folder`).
- `ExitCode` is 1 after `WriteError` is called and 0 otherwise.
- Silent mode suppresses console output but does not affect the log file.
- `Serve` is true only when the `serve` verb is present, and `Urls` defaults to the default
  listen address or holds the validated `--urls` value.
- `--urls` without `serve`, without a value, or with a value that is not an absolute http or
  https URL is rejected with an `ArgumentException`.
- `UserAdd` is true only for the `user add` verb, which records `--username`, `--display-name`, and the switch
  `--system-admin` (an ordinary user when omitted).
- `user add` without both names, the user verb without the add action, the options without the verb, and the removed
  `--role` option are rejected with an `ArgumentException`; there is no password option.
- The `audit verify` and `keys reprotect` verbs are recorded, and the verbs without their action or with another
  action are rejected with an `ArgumentException` that names the missing action.

#### Test Scenarios

**Context_Create_NoArguments_ReturnsDefaultContext**: `Context.Create` is called with an empty
argument array; all boolean flags are false, `ResultsFile` is null, `HeadingDepth` is 1, and
exit code is 0. This scenario is tested by `Context_Create_NoArguments_ReturnsDefaultContext`.

**Context_Create_VersionFlag_SetsVersionTrue**: `Context.Create` is called with `["--version"]`;
the `Version` property is true. This scenario is tested by
`Context_Create_VersionFlag_SetsVersionTrue`.

**Context_Create_ShortVersionFlag_SetsVersionTrue**: `Context.Create` is called with `["-v"]`;
the `Version` property is true. This scenario is tested by
`Context_Create_ShortVersionFlag_SetsVersionTrue`.

**Context_Create_HelpFlag_SetsHelpTrue**: `Context.Create` is called with `["--help"]`; the
`Help` property is true. This scenario is tested by `Context_Create_HelpFlag_SetsHelpTrue`.

**Context_Create_ShortHelpFlag_H_SetsHelpTrue**: `Context.Create` is called with `["-h"]`; the
`Help` property is true. This scenario is tested by
`Context_Create_ShortHelpFlag_H_SetsHelpTrue`.

**Context_Create_ShortHelpFlag_Question_SetsHelpTrue**: `Context.Create` is called with `["-?"]`;
the `Help` property is true. This scenario is tested by
`Context_Create_ShortHelpFlag_Question_SetsHelpTrue`.

**Context_Create_SilentFlag_SetsSilentTrue**: `Context.Create` is called with `["--silent"]`;
the `Silent` property is true. This scenario is tested by
`Context_Create_SilentFlag_SetsSilentTrue`.

**Context_Create_ValidateFlag_SetsValidateTrue**: `Context.Create` is called with
`["--validate"]`; the `Validate` property is true. This scenario is tested by
`Context_Create_ValidateFlag_SetsValidateTrue`.

**Context_Create_ResultsFlag_SetsResultsFile**: `Context.Create` is called with
`["--results", "output.trx"]`; `ResultsFile` equals `"output.trx"`. This scenario is tested by
`Context_Create_ResultsFlag_SetsResultsFile`.

**Context_Create_LogFlag_OpensLogFile**: `Context.Create` is called with
`["--log", "<tmp>.log"]` and then `WriteLine` is called with a test message; the log file is
created and contains the test message. This scenario is tested by
`Context_Create_LogFlag_OpensLogFile`.

**Context_Create_UnknownArgument_ThrowsArgumentException**: `Context.Create` is called with
`["--unknown"]`; an `ArgumentException` containing "Unsupported argument" is thrown. This
scenario is tested by `Context_Create_UnknownArgument_ThrowsArgumentException`.

**Context_Create_LogFlag_WithoutValue_ThrowsArgumentException**: `Context.Create` is called
with `["--log"]` (value missing); an `ArgumentException` is thrown. This scenario is tested by
`Context_Create_LogFlag_WithoutValue_ThrowsArgumentException`.

**Context_Create_ResultsFlag_WithoutValue_ThrowsArgumentException**: `Context.Create` is called
with `["--results"]` (value missing); an `ArgumentException` is thrown. This scenario is tested
by `Context_Create_ResultsFlag_WithoutValue_ThrowsArgumentException`.

**Context_Create_ResultAliasFlag_SetsResultsFile**: `Context.Create` is called with
`["--result", "output.trx"]` (legacy alias); `ResultsFile` equals `"output.trx"`, identical to
the `--results` flag behavior. This scenario is tested by
`Context_Create_ResultAliasFlag_SetsResultsFile`.

**Context_Create_ResultAliasFlag_WithoutValue_ThrowsArgumentException**: `Context.Create` is
called with `["--result"]` (value missing); an `ArgumentException` is thrown. This scenario is
tested by `Context_Create_ResultAliasFlag_WithoutValue_ThrowsArgumentException`.

**Context_Create_DepthFlag_SetsHeadingDepth**: `Context.Create` is called with
`["--depth", "3"]`; `HeadingDepth` equals 3. This scenario is tested by
`Context_Create_DepthFlag_SetsHeadingDepth`.

**Context_Create_NoDepthFlag_ReturnsDefaultHeadingDepth**: `Context.Create` is called with an
empty argument array; `HeadingDepth` equals 1 (the default; valid range is 1–6). This scenario
is tested by `Context_Create_NoDepthFlag_ReturnsDefaultHeadingDepth`.

**Context_Create_DepthFlag_WithoutValue_ThrowsArgumentException**: `Context.Create` is called
with `["--depth"]` (value missing); an `ArgumentException` is thrown. This scenario is tested
by `Context_Create_DepthFlag_WithoutValue_ThrowsArgumentException`.

**Context_Create_DepthFlag_NonIntegerValue_ThrowsArgumentException**: `Context.Create` is
called with `["--depth", "abc"]`; an `ArgumentException` is thrown. This scenario is tested by
`Context_Create_DepthFlag_NonIntegerValue_ThrowsArgumentException`.

**Context_Create_DepthFlag_ZeroValue_ThrowsArgumentException**: `Context.Create` is called with
`["--depth", "0"]` (below the minimum of 1); an `ArgumentException` is thrown. This scenario
is tested by `Context_Create_DepthFlag_ZeroValue_ThrowsArgumentException`.

**Context_Create_DepthFlag_ExceedsMaxValue_ThrowsArgumentException**: `Context.Create` is
called with `["--depth", "7"]` (above the maximum of 6); an `ArgumentException` is thrown.
This scenario is tested by `Context_Create_DepthFlag_ExceedsMaxValue_ThrowsArgumentException`.

**Context_WriteLine_NotSilent_WritesToConsole**: A non-silent `Context` calls `WriteLine` with
a test message; the message appears on standard output. This scenario is tested by
`Context_WriteLine_NotSilent_WritesToConsole`.

**Context_WriteLine_Silent_DoesNotWriteToConsole**: A silent `Context` (created with
`["--silent"]`) calls `WriteLine`; standard output receives nothing, confirming `--silent`
suppresses normal output. This scenario is tested by
`Context_WriteLine_Silent_DoesNotWriteToConsole`.

**Context_WriteError_Silent_DoesNotWriteToConsole**: A silent `Context` calls `WriteError`;
standard error receives nothing, confirming `--silent` also suppresses error output. This
scenario is tested by `Context_WriteError_Silent_DoesNotWriteToConsole`.

**Context_WriteError_SetsErrorExitCode**: A `Context` calls `WriteError`; `ExitCode` is 1
after the call. This scenario is tested by `Context_WriteError_SetsErrorExitCode`.

**Context_WriteError_NotSilent_WritesToConsole**: A non-silent `Context` calls `WriteError`
with a test message; the message appears on standard error. This scenario is tested by
`Context_WriteError_NotSilent_WritesToConsole`.

**Context_WriteError_WritesToLogFile**: A `Context` created with
`["--silent", "--log", "<tmp>.log"]` calls `WriteError` with a test message; the message appears
in the log file, confirming errors are always written to the log regardless of `--silent`. This
scenario is tested by `Context_WriteError_WritesToLogFile`.

**Context_Create_LogFlag_InvalidPath_ThrowsInvalidOperationException**:
`Context.Create` is called with `["--log", "/invalid/\x00path.log"]`; an
`InvalidOperationException` is thrown because the log file cannot be opened. This
scenario is tested by `Context_Create_LogFlag_InvalidPath_ThrowsInvalidOperationException`.

**Context_Create_ServeVerb_SetsServe**: `Context.Create` is called with `["serve"]`; the `Serve`
property is true and `Urls` equals the default listen address `http://localhost:5000`. This scenario is tested by
`Context_Create_ServeVerb_SetsServe`.

**Context_Create_NoServeVerb_SetsServeFalse**: `Context.Create` is called with an empty argument
array; the `Serve` property is false. This scenario is tested by
`Context_Create_NoServeVerb_SetsServeFalse`.

**Context_Create_UrlsFlag_SetsUrls**: `Context.Create` is called with
`["serve", "--urls", "http://127.0.0.1:6001"]`; `Urls` equals the supplied value. This scenario
is tested by `Context_Create_UrlsFlag_SetsUrls`.

**Context_Create_UrlsWithoutServe_ThrowsArgumentException**: `Context.Create` is called with
`["--urls", "http://127.0.0.1:6001"]`; an `ArgumentException` whose message mentions `serve` is
thrown. This scenario is tested by `Context_Create_UrlsWithoutServe_ThrowsArgumentException`.

**Context_Create_UrlsFlag_WithoutValue_ThrowsArgumentException**: `Context.Create` is called
with `["serve", "--urls"]` (value missing); an `ArgumentException` mentioning `--urls` is thrown.
This scenario is tested by `Context_Create_UrlsFlag_WithoutValue_ThrowsArgumentException`.

**Context_Create_InvalidUrls_ThrowsArgumentException**: `Context.Create` is called with
`["serve", "--urls", value]` for values that are not absolute http or https URLs (`not-a-url`
and `ftp://localhost:21`); an `ArgumentException` mentioning `--urls` is thrown for each. This
scenario is tested by `Context_Create_InvalidUrls_ThrowsArgumentException`.

**Context_Create_UserAddVerb_SetsUserAddAndOptions**: `Context.Create` is called with `["user", "add",
"--username", "ann", "--display-name", "Ann Example", "--system-admin"]`; `UserAdd` is true, the user name and display
name are recorded, and `SystemAdmin` is true. This scenario is tested by
`Context_Create_UserAddVerb_SetsUserAddAndOptions`.

**Context_Create_UserAddWithoutSystemAdmin_DefaultsToOrdinaryUser**: `Context.Create` is called with `user add` and both
names but without the switch; `SystemAdmin` is false, so the user is an ordinary user. A context created without
arguments has `UserAdd` false. This scenario is tested by
`Context_Create_UserAddWithoutSystemAdmin_DefaultsToOrdinaryUser`.

**Context_Create_UserAddMisuse_ThrowsArgumentException**: A theory over `user add` with only the display name and
with only the user name; an `ArgumentException` whose message says that `--username` and `--display-name` are
required is thrown for each. This scenario is tested by `Context_Create_UserAddMisuse_ThrowsArgumentException`.

**Context_Create_UserAddWrongAction_ThrowsArgumentException**: A theory over `user` alone and `user remove`; an
`ArgumentException` whose message names the add action is thrown for each. This scenario is tested by
`Context_Create_UserAddWrongAction_ThrowsArgumentException`.

**Context_Create_UserAddOptionsWithoutVerb_ThrowsArgumentException**: A theory over `--username ann`,
`--display-name Ann`, and `--system-admin` without the verb; an `ArgumentException` whose message says that the
options require the user add verb is thrown for each. This scenario is tested by
`Context_Create_UserAddOptionsWithoutVerb_ThrowsArgumentException`.

**Context_Create_UserAddRoleOption_ThrowsArgumentException**: `Context.Create` is called with `user add`, both names,
and the removed `--role Admin` option; an `ArgumentException` whose message says that `--role` is an unsupported
argument is thrown. This scenario is tested by `Context_Create_UserAddRoleOption_ThrowsArgumentException`.

**Context_Create_PasswordOption_IsNotSupported**: `Context.Create` is called with `user add` and a `--password`
option; an `ArgumentException` containing "Unsupported argument" is thrown, so a password cannot be given on the
command line. This scenario is tested by `Context_Create_PasswordOption_IsNotSupported`.

**Context_Create_AuditVerifyVerb_SetsAuditVerify**: `Context.Create` with `audit verify` sets `AuditVerify` and no
other verb, and a context created without arguments has `AuditVerify` false. This scenario is tested by
`Context_Create_AuditVerifyVerb_SetsAuditVerify`.

**Context_Create_AuditMisuse_ThrowsArgumentException**: A theory over `audit` alone and `audit export`; an
`ArgumentException` whose message names the `verify` action is thrown for each. This scenario is tested by
`Context_Create_AuditMisuse_ThrowsArgumentException`.

**Context_Create_KeysReprotectVerb_SetsKeysReprotect**: `Context.Create` with `keys reprotect` sets `KeysReprotect`,
no other verb, and exit code 0, and a context created without arguments has `KeysReprotect` false. This scenario is
tested by `Context_Create_KeysReprotectVerb_SetsKeysReprotect`.

**Context_Create_KeysMisuse_ThrowsArgumentException**: A theory over `keys` alone and `keys rotate`; an
`ArgumentException` whose message names the `reprotect` action is thrown for each. This scenario is tested by
`Context_Create_KeysMisuse_ThrowsArgumentException`.

**Context_Create_UnknownArgument_MessageHasNoParameterName**: `Context.Create` is called with `["--unknown"]`; the
`ArgumentException` message is exactly `Unsupported argument '--unknown'`, with no `(Parameter 'args')` suffix. This
scenario is tested by `Context_Create_UnknownArgument_MessageHasNoParameterName`.

**Context_Create_ArgumentError_MessageHasNoParameterName**: `Context.Create` is called with arguments that break
each rule of the parser that is specific to this tool (`--urls` without `serve`, an `ftp` URL, `--depth 7`,
`--check-config` without `--validate`, `--system-admin` without `user add`, `user add` without a display name,
`user` with another action, `audit` without its action, and `keys` with another action); each
`ArgumentException` message equals the intended text exactly, with no parameter-name suffix. This scenario is tested
by `Context_Create_ArgumentError_MessageHasNoParameterName`.

**Context_Create_OptionAsValue_ThrowsMissingValueError**: `Context.Create` is called with an option that needs a value
(`--log`, `--results`, `--result`, `--depth`, `--urls`, `--username`, `--display-name`) followed by another
option of the tool, for example `["--log", "--silent"]`; the option is not taken as the value, and an
`ArgumentException` with the usual missing-value message, such as `--log requires a filename argument`, is thrown.
This scenario is tested by `Context_Create_OptionAsValue_ThrowsMissingValueError`.

**Context_Create_ResultsFlag_DashPrefixedValue_SetsResultsFile**: `Context.Create` is called with
`["--results", "-results.trx"]`; a value that starts with `-` but is not an option of the tool is accepted, and
`ResultsFile` equals `"-results.trx"`. This scenario is tested by
`Context_Create_ResultsFlag_DashPrefixedValue_SetsResultsFile`.

**Context_Create_ResultsFlag_VerbNameValue_SetsResultsFile**: `Context.Create` is called with
`["--results", "serve"]`; the verb name is taken as the file name, `ResultsFile` equals `"serve"`, and `Serve` is
false. This scenario is tested by `Context_Create_ResultsFlag_VerbNameValue_SetsResultsFile`.

**Context_Create_LogFlag_MissingFolder_CreatesLogFile**: `Context.Create` is called with a `--log` path below two
folders that do not exist, and `WriteLine` is called; the folders are created and the log file contains the
message. This scenario is tested by `Context_Create_LogFlag_MissingFolder_CreatesLogFile`.

**Context_Create_LogFlag_FolderIsFile_ThrowsInvalidOperationException**: `Context.Create` is called with a `--log`
path whose folder name is taken by an existing file; an `InvalidOperationException` whose message starts with
`Failed to open log file` is thrown. This scenario is tested by
`Context_Create_LogFlag_FolderIsFile_ThrowsInvalidOperationException`.
