// Copyright (c) DEMA Consulting
// 
// Permission is hereby granted, free of charge, to any person obtaining a copy
// of this software and associated documentation files (the "Software"), to deal
// in the Software without restriction, including without limitation the rights
// to use, copy, modify, merge, publish, distribute, sublicense, and/or sell
// copies of the Software, and to permit persons to whom the Software is
// furnished to do so, subject to the following conditions:
// 
// The above copyright notice and this permission notice shall be included in all
// copies or substantial portions of the Software.
// 
// THE SOFTWARE IS PROVIDED "AS IS", WITHOUT WARRANTY OF ANY KIND, EXPRESS OR
// IMPLIED, INCLUDING BUT NOT LIMITED TO THE WARRANTIES OF MERCHANTABILITY,
// FITNESS FOR A PARTICULAR PURPOSE AND NONINFRINGEMENT. IN NO EVENT SHALL THE
// AUTHORS OR COPYRIGHT HOLDERS BE LIABLE FOR ANY CLAIM, DAMAGES OR OTHER
// LIABILITY, WHETHER IN AN ACTION OF CONTRACT, TORT OR OTHERWISE, ARISING FROM,
// OUT OF OR IN CONNECTION WITH THE SOFTWARE OR THE USE OR OTHER DEALINGS IN THE
// SOFTWARE.

using DemaConsulting.ReviewCenter.Cli;
using DemaConsulting.ReviewCenter.Core;
using DemaConsulting.ReviewCenter.Utilities;

namespace DemaConsulting.ReviewCenter.Tests;

/// <summary>
///     Unit tests for the Context class.
/// </summary>
[Collection("Sequential")]
public class ContextTests
{
    /// <summary>
    ///     Test creating a context with no arguments.
    /// </summary>
    [Fact]
    public void Context_Create_NoArguments_ReturnsDefaultContext()
    {
        // Act: execute the operation being tested
        using var context = Context.Create([]);

        // Assert: verify expected behavior
        Assert.False(context.Version);
        Assert.False(context.Help);
        Assert.False(context.Silent);
        Assert.False(context.Validate);
        Assert.False(context.CheckConfig);
        Assert.False(context.Serve);
        Assert.False(context.UserAdd);
        Assert.False(context.AuditVerify);
        Assert.False(context.KeysReprotect);
        Assert.False(context.SystemAdmin);
        Assert.Null(context.ResultsFile);
        Assert.Equal(1, context.HeadingDepth);
        Assert.Equal(0, context.ExitCode);
    }

    /// <summary>
    ///     Test creating a context with the version flag.
    /// </summary>
    [Fact]
    public void Context_Create_VersionFlag_SetsVersionTrue()
    {
        // Act: execute the operation being tested
        using var context = Context.Create(["--version"]);

        // Assert: verify expected behavior
        Assert.True(context.Version);
        Assert.False(context.Help);
        Assert.Equal(0, context.ExitCode);
    }

    /// <summary>
    ///     Test creating a context with the short version flag.
    /// </summary>
    [Fact]
    public void Context_Create_ShortVersionFlag_SetsVersionTrue()
    {
        // Act: execute the operation being tested
        using var context = Context.Create(["-v"]);

        // Assert: verify expected behavior
        Assert.True(context.Version);
        Assert.False(context.Help);
        Assert.Equal(0, context.ExitCode);
    }

    /// <summary>
    ///     Test creating a context with the help flag.
    /// </summary>
    [Fact]
    public void Context_Create_HelpFlag_SetsHelpTrue()
    {
        // Act: execute the operation being tested
        using var context = Context.Create(["--help"]);

        // Assert: verify expected behavior
        Assert.False(context.Version);
        Assert.True(context.Help);
        Assert.Equal(0, context.ExitCode);
    }

    /// <summary>
    ///     Test creating a context with the short help flag -h.
    /// </summary>
    [Fact]
    public void Context_Create_ShortHelpFlag_H_SetsHelpTrue()
    {
        // Act: execute the operation being tested
        using var context = Context.Create(["-h"]);

        // Assert: verify expected behavior
        Assert.False(context.Version);
        Assert.True(context.Help);
        Assert.Equal(0, context.ExitCode);
    }

    /// <summary>
    ///     Test creating a context with the short help flag -?.
    /// </summary>
    [Fact]
    public void Context_Create_ShortHelpFlag_Question_SetsHelpTrue()
    {
        // Act: execute the operation being tested
        using var context = Context.Create(["-?"]);

        // Assert: verify expected behavior
        Assert.False(context.Version);
        Assert.True(context.Help);
        Assert.Equal(0, context.ExitCode);
    }

    /// <summary>
    ///     Test creating a context with the silent flag.
    /// </summary>
    [Fact]
    public void Context_Create_SilentFlag_SetsSilentTrue()
    {
        // Act: execute the operation being tested
        using var context = Context.Create(["--silent"]);

        // Assert: verify expected behavior
        Assert.True(context.Silent);
        Assert.Equal(0, context.ExitCode);
    }

    /// <summary>
    ///     Test creating a context with the validate flag.
    /// </summary>
    [Fact]
    public void Context_Create_ValidateFlag_SetsValidateTrue()
    {
        // Act: execute the operation being tested
        using var context = Context.Create(["--validate"]);

        // Assert: verify expected behavior
        Assert.True(context.Validate);
        Assert.Equal(0, context.ExitCode);
    }

    /// <summary>
    ///     Test creating a context with the check-config flag together with validate.
    /// </summary>
    [Fact]
    public void Context_Create_CheckConfigWithValidate_SetsCheckConfigTrue()
    {
        // Act: create the context from the opt-in validation command line
        using var context = Context.Create(["--validate", "--check-config"]);

        // Assert: both flags are set
        Assert.True(context.Validate);
        Assert.True(context.CheckConfig);
    }

    /// <summary>
    ///     Test that the check-config flag defaults to false.
    /// </summary>
    [Fact]
    public void Context_Create_ValidateWithoutCheckConfig_LeavesCheckConfigFalse()
    {
        // Act: create the context from the default validation command line
        using var context = Context.Create(["--validate"]);

        // Assert: the opt-in check stays off
        Assert.False(context.CheckConfig);
    }

    /// <summary>
    ///     Test that the check-config flag without validate is rejected.
    /// </summary>
    [Fact]
    public void Context_Create_CheckConfigWithoutValidate_ThrowsArgumentException()
    {
        // Act and Assert: the flag only modifies a validation run
        var exception = Assert.Throws<ArgumentException>(() => Context.Create(["--check-config"]));
        Assert.Contains("--validate", exception.Message);
    }

    /// <summary>
    ///     Test creating a context with the results flag.
    /// </summary>
    [Fact]
    public void Context_Create_ResultsFlag_SetsResultsFile()
    {
        // Act: execute the operation being tested
        using var context = Context.Create(["--results", "test.trx"]);

        // Assert: verify expected behavior
        Assert.Equal("test.trx", context.ResultsFile);
        Assert.Equal(0, context.ExitCode);
    }

    /// <summary>
    ///     Test creating a context with the log flag.
    /// </summary>
    [Fact]
    public void Context_Create_LogFlag_OpensLogFile()
    {
        // Arrange: setup test conditions
        var logFile = Path.GetTempFileName();
        try
        {
            // Act: execute the operation being tested
            using (var context = Context.Create(["--log", logFile]))
            {
                context.WriteLine("Test message");
                Assert.Equal(0, context.ExitCode);
            }

            // Assert: verify expected behavior
            // Verify log file was written
            Assert.True(File.Exists(logFile));
            var logContent = File.ReadAllText(logFile);
            Assert.Contains("Test message", logContent);
        }
        finally
        {
            if (File.Exists(logFile))
            {
                File.Delete(logFile);
            }
        }
    }

    /// <summary>
    ///     Test creating a context with the serve verb enables the serve action.
    /// </summary>
    [Fact]
    public void Context_Create_ServeVerb_SetsServe()
    {
        // Act: parse the serve verb
        using var context = Context.Create(["serve"]);

        // Assert: serve is requested and the default URL applies
        Assert.True(context.Serve);
        Assert.Equal("http://localhost:5000", context.Urls);
        Assert.Equal(Context.DefaultUrls, context.Urls);
    }

    /// <summary>
    ///     Test that without the serve verb the serve action is off.
    /// </summary>
    [Fact]
    public void Context_Create_NoServeVerb_SetsServeFalse()
    {
        // Act: parse a context with no verb
        using var context = Context.Create([]);

        // Assert: serve is not requested
        Assert.False(context.Serve);
    }

    /// <summary>
    ///     Test creating a context with --urls records the requested URL.
    /// </summary>
    [Fact]
    public void Context_Create_UrlsFlag_SetsUrls()
    {
        // Act: parse serve with an explicit URL
        using var context = Context.Create(["serve", "--urls", "http://127.0.0.1:6001"]);

        // Assert: the URL is recorded
        Assert.Equal("http://127.0.0.1:6001", context.Urls);
    }

    /// <summary>
    ///     Test that the user add verb records the user name, display name and the system administrator switch.
    /// </summary>
    [Fact]
    public void Context_Create_UserAddVerb_SetsUserAddAndOptions()
    {
        // Act: parse the verb with every option
        using var context = Context.Create(["user", "add", "--username", "ann", "--display-name", "Ann Example", "--system-admin"]);

        // Assert: the verb and the options are recorded
        Assert.True(context.UserAdd);
        Assert.Equal("ann", context.Username);
        Assert.Equal("Ann Example", context.DisplayName);
        Assert.True(context.SystemAdmin);
    }

    /// <summary>
    ///     Test that the user add verb does not make a system administrator unless asked, and that without the verb
    ///     it is off.
    /// </summary>
    [Fact]
    public void Context_Create_UserAddWithoutSystemAdmin_DefaultsToOrdinaryUser()
    {
        // Act: parse the verb without the switch, and a context with no verb
        using var context = Context.Create(["user", "add", "--username", "ann", "--display-name", "Ann"]);
        using var other = Context.Create([]);

        // Assert: the default applies and the verb is off when not given
        Assert.False(context.SystemAdmin);
        Assert.False(other.UserAdd);
    }

    /// <summary>
    ///     Test that a user add verb with only one of the two names is rejected with a message.
    /// </summary>
    /// <param name="arguments">The arguments, joined by a space.</param>
    /// <param name="expected">The text the message must contain.</param>
    [Theory]
    [InlineData("user add --display-name Ann", "requires --username and --display-name")]
    [InlineData("user add --username ann", "requires --username and --display-name")]
    public void Context_Create_UserAddMisuse_ThrowsArgumentException(string arguments, string expected)
    {
        // Act: parse the arguments
        var exception = Record.Exception(() => Context.Create(arguments.Split(' ')));

        // Assert: refused with a message that says what is wrong
        var argumentException = Assert.IsType<ArgumentException>(exception);
        Assert.Contains(expected, argumentException.Message, StringComparison.Ordinal);
    }

    /// <summary>
    ///     Test that the user verb without the add action is rejected with a message.
    /// </summary>
    /// <param name="arguments">The arguments, joined by a space.</param>
    [Theory]
    [InlineData("user")]
    [InlineData("user remove")]
    public void Context_Create_UserAddWrongAction_ThrowsArgumentException(string arguments)
    {
        // Act: parse the arguments
        var exception = Record.Exception(() => Context.Create(arguments.Split(' ')));

        // Assert: refused with a message that names the add action
        var argumentException = Assert.IsType<ArgumentException>(exception);
        Assert.Contains("add action", argumentException.Message, StringComparison.Ordinal);
    }

    /// <summary>
    ///     Test that each user add option without the user add verb is rejected with a message.
    /// </summary>
    /// <param name="arguments">The arguments, joined by a space.</param>
    [Theory]
    [InlineData("--username ann")]
    [InlineData("--display-name Ann")]
    [InlineData("--system-admin")]
    public void Context_Create_UserAddOptionsWithoutVerb_ThrowsArgumentException(string arguments)
    {
        // Act: parse the arguments
        var exception = Record.Exception(() => Context.Create(arguments.Split(' ')));

        // Assert: refused with a message that names the missing verb
        var argumentException = Assert.IsType<ArgumentException>(exception);
        Assert.Contains("require the user add verb", argumentException.Message, StringComparison.Ordinal);
    }

    /// <summary>
    ///     Test that the removed --role option of the user add verb is rejected as an unsupported argument.
    /// </summary>
    [Fact]
    public void Context_Create_UserAddRoleOption_ThrowsArgumentException()
    {
        // Act: parse a user add with the removed role option
        var exception = Record.Exception(() =>
            Context.Create(["user", "add", "--username", "ann", "--display-name", "Ann", "--role", "Admin"]));

        // Assert: the option is unknown
        var argumentException = Assert.IsType<ArgumentException>(exception);
        Assert.Contains("Unsupported argument '--role'", argumentException.Message, StringComparison.Ordinal);
    }

    /// <summary>
    ///     Test that the audit verify verb is parsed and is off when not given.
    /// </summary>
    [Fact]
    public void Context_Create_AuditVerifyVerb_SetsAuditVerify()
    {
        // Act: parse the verb and a context without it
        using var context = Context.Create(["audit", "verify"]);
        using var other = Context.Create([]);

        // Assert: the verb is recorded only when given, and no other verb is set
        Assert.True(context.AuditVerify);
        Assert.False(other.AuditVerify);
        Assert.False(context.UserAdd);
    }

    /// <summary>
    ///     Test that incorrect use of the audit verb is rejected with a message.
    /// </summary>
    /// <param name="arguments">The arguments, joined by a space.</param>
    [Theory]
    [InlineData("audit")]
    [InlineData("audit export")]
    public void Context_Create_AuditMisuse_ThrowsArgumentException(string arguments)
    {
        // Act: parse the arguments
        var exception = Record.Exception(() => Context.Create(arguments.Split(' ')));

        // Assert: refused with a message that names the missing action
        var argumentException = Assert.IsType<ArgumentException>(exception);
        Assert.Contains("verify", argumentException.Message, StringComparison.Ordinal);
    }

    /// <summary>
    ///     Test that the keys reprotect verb is parsed and is off when not given.
    /// </summary>
    [Fact]
    public void Context_Create_KeysReprotectVerb_SetsKeysReprotect()
    {
        // Act: parse the verb and a context without it
        using var context = Context.Create(["keys", "reprotect"]);
        using var other = Context.Create([]);

        // Assert: the verb is recorded only when given, and no other verb is set
        Assert.True(context.KeysReprotect);
        Assert.False(other.KeysReprotect);
        Assert.False(context.AuditVerify);
        Assert.Equal(0, context.ExitCode);
    }

    /// <summary>
    ///     Test that incorrect use of the keys verb is rejected with a message.
    /// </summary>
    /// <param name="arguments">The arguments, joined by a space.</param>
    [Theory]
    [InlineData("keys")]
    [InlineData("keys rotate")]
    public void Context_Create_KeysMisuse_ThrowsArgumentException(string arguments)
    {
        // Act: parse the arguments
        var exception = Record.Exception(() => Context.Create(arguments.Split(' ')));

        // Assert: refused with a message that names the missing action
        var argumentException = Assert.IsType<ArgumentException>(exception);
        Assert.Contains("reprotect", argumentException.Message, StringComparison.Ordinal);
    }

    /// <summary>
    ///     Test that a password cannot be given on the command line.
    /// </summary>
    [Fact]
    public void Context_Create_PasswordOption_IsNotSupported()
    {
        // Act: parse a user add with a password option
        var exception = Record.Exception(() =>
            Context.Create(["user", "add", "--username", "ann", "--display-name", "Ann", "--password", "secret"]));

        // Assert: the option is unknown
        var argumentException = Assert.IsType<ArgumentException>(exception);
        Assert.Contains("Unsupported argument", argumentException.Message, StringComparison.Ordinal);
    }

    /// <summary>
    ///     Test that --urls without the serve verb is rejected.
    /// </summary>
    [Fact]
    public void Context_Create_UrlsWithoutServe_ThrowsArgumentException()
    {
        // Arrange: no setup required; the argument combination is the input under test

        // Act: parse --urls without serve
        var exception = Record.Exception(() => Context.Create(["--urls", "http://127.0.0.1:6001"]));

        // Assert: --urls only makes sense with serve
        var argumentException = Assert.IsType<ArgumentException>(exception);
        Assert.Contains("serve", argumentException.Message);
    }

    /// <summary>
    ///     Test that --urls without a value is rejected.
    /// </summary>
    [Fact]
    public void Context_Create_UrlsFlag_WithoutValue_ThrowsArgumentException()
    {
        // Arrange: no setup required; the arguments are the input under test

        // Act: parse --urls without a value
        var exception = Record.Exception(() => Context.Create(["serve", "--urls"]));

        // Assert: an ArgumentException naming the flag is thrown
        var argumentException = Assert.IsType<ArgumentException>(exception);
        Assert.Contains("--urls", argumentException.Message);
    }

    /// <summary>
    ///     Test that --urls with a value that is not an absolute http or https URL is rejected.
    /// </summary>
    [Theory]
    [InlineData("not-a-url")]
    [InlineData("ftp://localhost:21")]
    public void Context_Create_InvalidUrls_ThrowsArgumentException(string value)
    {
        // Arrange: no setup required; the invalid URL value is the input under test

        // Act: parse --urls with an invalid value
        var exception = Record.Exception(() => Context.Create(["serve", "--urls", value]));

        // Assert: an ArgumentException naming the flag is thrown
        var argumentException = Assert.IsType<ArgumentException>(exception);
        Assert.Contains("--urls", argumentException.Message);
    }

    /// <summary>
    ///     Test creating a context with an unknown argument throws exception.
    /// </summary>
    [Fact]
    public void Context_Create_UnknownArgument_ThrowsArgumentException()
    {
        // Arrange: no setup required; the unknown argument is the input under test

        // Act: parse an unknown argument
        var exception = Record.Exception(() => Context.Create(["--unknown"]));

        // Assert: an ArgumentException reporting the unsupported argument is thrown
        var argumentException = Assert.IsType<ArgumentException>(exception);
        Assert.Contains("Unsupported argument", argumentException.Message);
    }

    /// <summary>
    ///     Test that an argument error message is exactly the intended text, with no parameter-name suffix.
    /// </summary>
    [Fact]
    public void Context_Create_UnknownArgument_MessageHasNoParameterName()
    {
        // Arrange: no setup required; the unknown argument is the input under test

        // Act: parse an unknown argument
        var exception = Record.Exception(() => Context.Create(["--unknown"]));

        // Assert: the message is the intended text only, as Program prints it to the user
        var argumentException = Assert.IsType<ArgumentException>(exception);
        Assert.Equal("Unsupported argument '--unknown'", argumentException.Message);
    }

    /// <summary>
    ///     Test that the argument checks of the verbs and options of the tool report their message without a
    ///     parameter-name suffix.
    /// </summary>
    /// <param name="arguments">The arguments, joined by a space.</param>
    /// <param name="expected">The exact message of the error.</param>
    [Theory]
    [InlineData("--urls http://localhost:5001", "--urls requires the serve verb")]
    [InlineData("serve --urls ftp://localhost:21", "--urls requires an absolute http or https URL but was 'ftp://localhost:21'")]
    [InlineData("--depth 7", "--depth requires an integer between 1 and 6 for a heading depth argument")]
    [InlineData("--check-config", "--check-config requires --validate")]
    [InlineData("--system-admin", "--username, --display-name and --system-admin require the user add verb")]
    [InlineData("user add --username alice", "user add requires --username and --display-name")]
    [InlineData("user remove", "user requires the add action")]
    [InlineData("audit", "audit requires the verify action")]
    [InlineData("keys rotate", "keys requires the reprotect action")]
    public void Context_Create_ArgumentError_MessageHasNoParameterName(string arguments, string expected)
    {
        // Arrange: the arguments that break one rule of the parser
        var args = arguments.Split(' ');

        // Act: parse the arguments
        var exception = Record.Exception(() => Context.Create(args));

        // Assert: the message is exactly the intended text
        var argumentException = Assert.IsType<ArgumentException>(exception);
        Assert.Equal(expected, argumentException.Message);
    }

    /// <summary>
    ///     Test that an option of the tool given in place of the value of another option is reported as a missing
    ///     value instead of being taken as the value.
    /// </summary>
    /// <param name="arguments">The arguments, joined by a space.</param>
    /// <param name="option">The option whose value is missing.</param>
    /// <param name="description">The description of the missing value in the message.</param>
    [Theory]
    [InlineData("--log --silent", "--log", "a filename argument")]
    [InlineData("--validate --results --validate", "--results", "a results filename argument")]
    [InlineData("--validate --result --help", "--result", "a results filename argument")]
    [InlineData("--depth -v", "--depth", "a heading depth argument")]
    [InlineData("serve --urls --check-config", "--urls", "a URL argument")]
    [InlineData("user add --username --display-name Alice", "--username", "a user name argument")]
    [InlineData("user add --username alice --display-name --system-admin", "--display-name", "a display name argument")]
    public void Context_Create_OptionAsValue_ThrowsMissingValueError(string arguments, string option, string description)
    {
        // Arrange: an option that needs a value, followed by another option of the tool
        var args = arguments.Split(' ');

        // Act: parse the arguments
        var exception = Record.Exception(() => Context.Create(args));

        // Assert: the usual missing-value error for that option is reported
        var argumentException = Assert.IsType<ArgumentException>(exception);
        Assert.Equal($"{option} requires {description}", argumentException.Message);
    }

    /// <summary>
    ///     Test that a value starting with '-' that is not an option of the tool is still accepted.
    /// </summary>
    [Fact]
    public void Context_Create_ResultsFlag_DashPrefixedValue_SetsResultsFile()
    {
        // Arrange: no setup required; the arguments are the input under test

        // Act: give a file name that starts with '-' but is not an option name
        using var context = Context.Create(["--results", "-results.trx"]);

        // Assert: the value is taken as the file name
        Assert.Equal("-results.trx", context.ResultsFile);
        Assert.Equal(0, context.ExitCode);
    }

    /// <summary>
    ///     Test that a value that is the name of a verb is taken as the value, not as the verb.
    /// </summary>
    [Fact]
    public void Context_Create_ResultsFlag_VerbNameValue_SetsResultsFile()
    {
        // Arrange: no setup required; the arguments are the input under test

        // Act: give a file name that is the name of the serve verb
        using var context = Context.Create(["--results", "serve"]);

        // Assert: the value is the file name and the verb was not requested
        Assert.Equal("serve", context.ResultsFile);
        Assert.False(context.Serve);
    }

    /// <summary>
    ///     Test creating a context with --log flag but no value throws exception.
    /// </summary>
    [Fact]
    public void Context_Create_LogFlag_WithoutValue_ThrowsArgumentException()
    {
        // Arrange: no setup required; the arguments are the input under test

        // Act: parse --log without a value
        var exception = Record.Exception(() => Context.Create(["--log"]));

        // Assert: an ArgumentException naming the flag is thrown
        var argumentException = Assert.IsType<ArgumentException>(exception);
        Assert.Contains("--log", argumentException.Message);
    }

    /// <summary>
    ///     Test creating a context with --results flag but no value throws exception.
    /// </summary>
    [Fact]
    public void Context_Create_ResultsFlag_WithoutValue_ThrowsArgumentException()
    {
        // Arrange: no setup required; the arguments are the input under test

        // Act: parse --results without a value
        var exception = Record.Exception(() => Context.Create(["--results"]));

        // Assert: an ArgumentException naming the flag is thrown
        var argumentException = Assert.IsType<ArgumentException>(exception);
        Assert.Contains("--results", argumentException.Message);
    }

    /// <summary>
    ///     Test creating a context with the --result alias flag (legacy alias for --results).
    /// </summary>
    [Fact]
    public void Context_Create_ResultAliasFlag_SetsResultsFile()
    {
        // Act: execute the operation using the legacy --result alias
        using var context = Context.Create(["--result", "test.trx"]);

        // Assert: verify --result sets ResultsFile identically to --results
        Assert.Equal("test.trx", context.ResultsFile);
        Assert.Equal(0, context.ExitCode);
    }

    /// <summary>
    ///     Test creating a context with --result flag but no value throws exception.
    /// </summary>
    [Fact]
    public void Context_Create_ResultAliasFlag_WithoutValue_ThrowsArgumentException()
    {
        // Arrange: no setup required; the arguments are the input under test

        // Act: parse --result without a value
        var exception = Record.Exception(() => Context.Create(["--result"]));

        // Assert: an ArgumentException naming the flag is thrown
        var argumentException = Assert.IsType<ArgumentException>(exception);
        Assert.Contains("--result", argumentException.Message);
    }

    /// <summary>
    ///     Test creating a context with the depth flag.
    /// </summary>
    [Fact]
    public void Context_Create_DepthFlag_SetsHeadingDepth()
    {
        // Act: execute the operation being tested
        using var context = Context.Create(["--depth", "3"]);

        // Assert: verify expected behavior
        Assert.Equal(3, context.HeadingDepth);
        Assert.Equal(0, context.ExitCode);
    }

    /// <summary>
    ///     Test creating a context with no depth flag returns default heading depth of 1.
    /// </summary>
    [Fact]
    public void Context_Create_NoDepthFlag_ReturnsDefaultHeadingDepth()
    {
        // Act: execute the operation being tested
        using var context = Context.Create([]);

        // Assert: verify default depth is 1
        Assert.Equal(1, context.HeadingDepth);
        Assert.Equal(0, context.ExitCode);
    }

    /// <summary>
    ///     Test creating a context with --depth flag but no value throws exception.
    /// </summary>
    [Fact]
    public void Context_Create_DepthFlag_WithoutValue_ThrowsArgumentException()
    {
        // Arrange: no setup required; the arguments are the input under test

        // Act: parse --depth without a value
        var exception = Record.Exception(() => Context.Create(["--depth"]));

        // Assert: an ArgumentException naming the flag is thrown
        var argumentException = Assert.IsType<ArgumentException>(exception);
        Assert.Contains("--depth", argumentException.Message);
    }

    /// <summary>
    ///     Test creating a context with --depth flag and non-integer value throws exception.
    /// </summary>
    [Fact]
    public void Context_Create_DepthFlag_NonIntegerValue_ThrowsArgumentException()
    {
        // Arrange: no setup required; the non-integer value is the input under test

        // Act: parse --depth with a non-integer value
        var exception = Record.Exception(() => Context.Create(["--depth", "abc"]));

        // Assert: an ArgumentException naming the flag is thrown
        var argumentException = Assert.IsType<ArgumentException>(exception);
        Assert.Contains("--depth", argumentException.Message);
    }

    /// <summary>
    ///     Test creating a context with --depth flag and zero value throws exception.
    /// </summary>
    [Fact]
    public void Context_Create_DepthFlag_ZeroValue_ThrowsArgumentException()
    {
        // Arrange: no setup required; the zero value is the input under test

        // Act: parse --depth with a zero value
        var exception = Record.Exception(() => Context.Create(["--depth", "0"]));

        // Assert: an ArgumentException naming the flag is thrown
        var argumentException = Assert.IsType<ArgumentException>(exception);
        Assert.Contains("--depth", argumentException.Message);
    }

    /// <summary>
    ///     Test creating a context with --depth flag and value exceeding maximum throws exception.
    /// </summary>
    [Fact]
    public void Context_Create_DepthFlag_ExceedsMaxValue_ThrowsArgumentException()
    {
        // Arrange: no setup required; the out-of-range value is the input under test

        // Act: parse --depth with a value above the maximum
        var exception = Record.Exception(() => Context.Create(["--depth", "7"]));

        // Assert: an ArgumentException naming the flag is thrown
        var argumentException = Assert.IsType<ArgumentException>(exception);
        Assert.Contains("--depth", argumentException.Message);
    }

    /// <summary>
    ///     Test WriteLine writes to console output when not silent.
    /// </summary>
    [Fact]
    public void Context_WriteLine_NotSilent_WritesToConsole()
    {
        // Arrange: setup test conditions
        var originalOut = Console.Out;
        try
        {
            using var outWriter = new StringWriter();
            Console.SetOut(outWriter);
            using var context = Context.Create([]);

            // Act: execute the operation being tested
            context.WriteLine("Test message");

            // Assert: verify expected behavior
            var output = outWriter.ToString();
            Assert.Contains("Test message", output);
        }
        finally
        {
            Console.SetOut(originalOut);
        }
    }

    /// <summary>
    ///     Test WriteLine does not write to console when silent.
    /// </summary>
    [Fact]
    public void Context_WriteLine_Silent_DoesNotWriteToConsole()
    {
        // Arrange: setup test conditions
        var originalOut = Console.Out;
        try
        {
            using var outWriter = new StringWriter();
            Console.SetOut(outWriter);
            using var context = Context.Create(["--silent"]);

            // Act: execute the operation being tested
            context.WriteLine("Test message");

            // Assert: verify expected behavior
            var output = outWriter.ToString();
            Assert.DoesNotContain("Test message", output);
        }
        finally
        {
            Console.SetOut(originalOut);
        }
    }

    /// <summary>
    ///     Test WriteError does not write to console when silent.
    /// </summary>
    [Fact]
    public void Context_WriteError_Silent_DoesNotWriteToConsole()
    {
        // Arrange: setup test conditions
        var originalError = Console.Error;
        try
        {
            using var errWriter = new StringWriter();
            Console.SetError(errWriter);
            using var context = Context.Create(["--silent"]);

            // Act: execute the operation being tested
            context.WriteError("Test error message");

            // Assert - error output should be suppressed in silent mode
            var output = errWriter.ToString();
            Assert.DoesNotContain("Test error message", output);
        }
        finally
        {
            Console.SetError(originalError);
        }
    }

    /// <summary>
    ///     Test WriteError sets exit code to 1.
    /// </summary>
    [Fact]
    public void Context_WriteError_SetsErrorExitCode()
    {
        // Arrange: setup test conditions
        var originalError = Console.Error;
        try
        {
            using var errWriter = new StringWriter();
            Console.SetError(errWriter);
            using var context = Context.Create([]);

            // Act: execute the operation being tested
            context.WriteError("Test error message");

            // Assert: verify expected behavior
            Assert.Equal(1, context.ExitCode);
        }
        finally
        {
            Console.SetError(originalError);
        }
    }

    /// <summary>
    ///     Test WriteError writes message to console when not silent.
    /// </summary>
    [Fact]
    public void Context_WriteError_NotSilent_WritesToConsole()
    {
        // Arrange: setup test conditions
        var originalError = Console.Error;
        var originalOut = Console.Out;
        try
        {
            using var errWriter = new StringWriter();
            using var outWriter = new StringWriter();
            Console.SetError(errWriter);
            Console.SetOut(outWriter);
            using var context = Context.Create([]);

            // Act: execute the operation being tested
            context.WriteError("Test error message");

            // Assert: the message is on the error stream and not on standard output
            var output = errWriter.ToString();
            Assert.Contains("Test error message", output);
            Assert.DoesNotContain("Test error message", outWriter.ToString());
        }
        finally
        {
            Console.SetError(originalError);
            Console.SetOut(originalOut);
        }
    }

    /// <summary>
    ///     Test WriteError writes message to log file when logging is enabled.
    /// </summary>
    [Fact]
    public void Context_WriteError_WritesToLogFile()
    {
        // Arrange: setup test conditions
        var logFile = Path.GetTempFileName();
        try
        {
            // Act - use silent to avoid console output; verify the error still goes to the log
            using (var context = Context.Create(["--silent", "--log", logFile]))
            {
                context.WriteError("Test error in log");
                Assert.Equal(1, context.ExitCode);
            }

            // Assert - log file should contain the error message
            Assert.True(File.Exists(logFile));
            var logContent = File.ReadAllText(logFile);
            Assert.Contains("Test error in log", logContent);
        }
        finally
        {
            if (File.Exists(logFile))
            {
                File.Delete(logFile);
            }
        }
    }

    /// <summary>
    ///     Test creating a context with --log flag pointing to an invalid path throws InvalidOperationException.
    /// </summary>
    [Fact]
    public void Context_Create_LogFlag_InvalidPath_ThrowsInvalidOperationException()
    {
        // Arrange: a path that cannot be opened as a file (directory or invalid characters)
        // Use a directory path so it cannot be opened as a file
        var invalidLogPath = Path.GetTempPath(); // temp directory itself, not a file

        // Act: create a context whose log path cannot be opened
        var exception = Record.Exception(() => Context.Create(["--log", invalidLogPath]));

        // Assert: an InvalidOperationException is thrown
        Assert.IsType<InvalidOperationException>(exception);
    }

    /// <summary>
    ///     Test that --log creates the folder of the log file when it does not exist.
    /// </summary>
    [Fact]
    public void Context_Create_LogFlag_MissingFolder_CreatesLogFile()
    {
        // Arrange: a log file path below a folder that does not exist
        using var temp = new TemporaryDirectory();
        var logFile = Path.Combine(temp.DirectoryPath, "missing", "sub", "output.log");

        // Act: open the log and write to it
        using (var context = Context.Create(["--log", logFile]))
        {
            context.WriteLine("Test message");
        }

        // Assert: the folders and the log file were created
        Assert.Contains("Test message", File.ReadAllText(logFile));
    }

    /// <summary>
    ///     Test that --log reports an InvalidOperationException when the folder of the log file cannot be created.
    /// </summary>
    [Fact]
    public void Context_Create_LogFlag_FolderIsFile_ThrowsInvalidOperationException()
    {
        // Arrange: a file that stands where the folder of the log file must be
        using var temp = new TemporaryDirectory();
        var blockingFile = Path.Combine(temp.DirectoryPath, "blocking.txt");
        File.WriteAllText(blockingFile, "not a folder");

        // Act: create a context whose log folder cannot be created
        var exception = Record.Exception(() => Context.Create(["--log", Path.Combine(blockingFile, "output.log")]));

        // Assert: the usual log-open error is reported
        var operationException = Assert.IsType<InvalidOperationException>(exception);
        Assert.StartsWith("Failed to open log file", operationException.Message);
    }
}


