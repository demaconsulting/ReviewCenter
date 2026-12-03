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
using DemaConsulting.ReviewCenter.Hosting;
using DemaConsulting.ReviewCenter.Utilities;
using Microsoft.Data.Sqlite;

namespace DemaConsulting.ReviewCenter.Tests;

/// <summary>
///     Unit tests for the Program class.
/// </summary>
[Collection("Sequential")]
public class ProgramTests
{
    /// <summary>
    ///     Test that Run with version flag displays version only.
    /// </summary>
    [Fact]
    public void Program_Run_WithVersionFlag_DisplaysVersionOnly()
    {
        // Arrange: setup test conditions
        var originalOut = Console.Out;
        try
        {
            using var outWriter = new StringWriter();
            Console.SetOut(outWriter);
            using var context = Context.Create(["--version"]);

            // Act: execute the operation being tested
            Program.Run(context);

            // Assert: verify expected behavior
            var output = outWriter.ToString();
            Assert.Contains(Program.Version, output);
            Assert.DoesNotContain("Copyright", output);
            Assert.DoesNotContain("ReviewCenter version", output);
            Assert.Equal(0, context.ExitCode);
        }
        finally
        {
            Console.SetOut(originalOut);
        }
    }

    /// <summary>
    ///     Test that Run with help flag displays usage information.
    /// </summary>
    [Fact]
    public void Program_Run_WithHelpFlag_DisplaysUsageInformation()
    {
        // Arrange: setup test conditions
        var originalOut = Console.Out;
        try
        {
            using var outWriter = new StringWriter();
            Console.SetOut(outWriter);
            using var context = Context.Create(["--help"]);

            // Act: execute the operation being tested
            Program.Run(context);

            // Assert: verify expected behavior
            var output = outWriter.ToString();
            Assert.Contains("Usage:", output);
            Assert.Contains("Options:", output);
            Assert.Contains("--version", output);
            Assert.Contains("--help", output);
            Assert.Equal(0, context.ExitCode);
        }
        finally
        {
            Console.SetOut(originalOut);
        }
    }

    /// <summary>
    ///     Test that Run with validate flag runs validation.
    /// </summary>
    [Fact]
    public void Program_Run_WithValidateFlag_RunsValidation()
    {
        // Arrange: the shared real run, which went through Program.Run with --validate (see RealValidationRun)

        // Act: read the outcome of the real run
        var run = RealValidationRun.Result;

        // Assert: the validation ran its checks, printed the summary and succeeded
        Assert.Contains("Total Tests: 10", run.Log);
        Assert.Equal(0, run.ExitCode);
    }

    /// <summary>
    ///     Test that the help text documents the --check-config option next to --validate.
    /// </summary>
    [Fact]
    public void Program_Run_WithHelpFlag_ListsCheckConfigOption()
    {
        // Arrange: capture console output
        var originalOut = Console.Out;
        try
        {
            using var outWriter = new StringWriter();
            Console.SetOut(outWriter);
            using var context = Context.Create(["--help"]);

            // Act: print help
            Program.Run(context);

            // Assert: the option and its read-only purpose are documented
            var output = outWriter.ToString();
            Assert.Contains("--check-config", output);
            Assert.Contains("--validate", output);
        }
        finally
        {
            Console.SetOut(originalOut);
        }
    }

    /// <summary>
    ///     Test that Run with no arguments displays default behavior.
    /// </summary>
    [Fact]
    public void Program_Run_NoArguments_DisplaysDefaultBehavior()
    {
        // Arrange: setup test conditions
        var originalOut = Console.Out;
        try
        {
            using var outWriter = new StringWriter();
            Console.SetOut(outWriter);
            using var context = Context.Create([]);

            // Act: execute the operation being tested
            Program.Run(context);

            // Assert: verify expected behavior
            var output = outWriter.ToString();
            Assert.Contains($"ReviewCenter version {Program.Version}", output);
            Assert.Contains("Copyright (c) DEMA Consulting", output);
            Assert.Equal(0, context.ExitCode);
        }
        finally
        {
            Console.SetOut(originalOut);
        }
    }

    /// <summary>
    ///     Test that version property returns non-empty version string.
    /// </summary>
    [Fact]
    public void Program_Version_ReturnsNonEmptyString()
    {
        // Act: execute the operation being tested
        var version = Program.Version;

        // Assert: verify expected behavior
        Assert.False(string.IsNullOrWhiteSpace(version));
    }

    /// <summary>
    ///     Test that Main with invalid arguments returns non-zero exit code.
    /// </summary>
    [Fact]
    public void Program_Main_WithInvalidArgs_ReturnsNonZeroExitCode()
    {
        // Arrange: redirect stderr to suppress error output during test
        var originalError = Console.Error;
        try
        {
            using var errWriter = new StringWriter();
            Console.SetError(errWriter);

            // Act: invoke Main with an invalid argument
            var result = Program.Main(["--invalid-argument"]);

            // Assert: invalid arguments produce a non-zero exit code
            Assert.Equal(1, result);
        }
        finally
        {
            Console.SetError(originalError);
        }
    }

    /// <summary>
    ///     Test that Main prints an argument error as exactly 'Error: ' and the intended message.
    /// </summary>
    [Fact]
    public void Program_Main_WithInvalidArgs_ReportsErrorWithoutParameterName()
    {
        // Arrange: capture stderr
        var originalError = Console.Error;
        try
        {
            using var errWriter = new StringWriter();
            Console.SetError(errWriter);

            // Act: invoke Main with an invalid argument
            var result = Program.Main(["--invalid-argument"]);

            // Assert: exit code 1 and the message carries no "(Parameter 'args')" suffix
            Assert.Equal(1, result);
            Assert.Equal("Error: Unsupported argument '--invalid-argument'", errWriter.ToString().Trim());
        }
        finally
        {
            Console.SetError(originalError);
        }
    }

    /// <summary>
    ///     Test that Main reports an option given in place of the --log value as a missing value, and creates no file
    ///     named after that option.
    /// </summary>
    [Fact]
    public void Program_Main_WithLogFollowedByOption_ReportsMissingValueAndCreatesNoFile()
    {
        // Arrange: capture stderr; a file named like the option would be created in the current folder
        var strayFile = Path.GetFullPath("--silent");
        var originalError = Console.Error;
        try
        {
            using var errWriter = new StringWriter();
            Console.SetError(errWriter);

            // Act: invoke Main with another option where the log file name belongs
            var result = Program.Main(["--log", "--silent"]);

            // Assert: exit code 1, the plain missing-value message, and no file named '--silent'
            Assert.Equal(1, result);
            Assert.Equal("Error: --log requires a filename argument", errWriter.ToString().Trim());
            Assert.False(File.Exists(strayFile), "The option must not be taken as the log file name");
        }
        finally
        {
            Console.SetError(originalError);
        }
    }

    /// <summary>
    ///     Test that Main reports a file failure (a log file whose folder is an existing file) as one 'Error:' line with
    ///     exit code 1.
    /// </summary>
    [Fact]
    public void Program_Main_WithBlockedLogFolder_ReportsErrorAndReturnsOne()
    {
        // Arrange: a file that stands where the folder of the log file must be; capture stderr
        using var temp = new TemporaryDirectory();
        var blockingFile = Path.Combine(temp.DirectoryPath, "blocking.txt");
        File.WriteAllText(blockingFile, "not a folder");
        var originalError = Console.Error;
        try
        {
            using var errWriter = new StringWriter();
            Console.SetError(errWriter);

            // Act: invoke Main with a log file that cannot be created
            var result = Program.Main(["--version", "--log", Path.Combine(blockingFile, "reviewcenter.log")]);

            // Assert: Main's expected-error catch printed one 'Error:' line and returned 1
            var error = errWriter.ToString().Trim();
            Assert.Equal(1, result);
            Assert.StartsWith("Error: Failed to open log file", error);
            Assert.Single(error.Split('\n'));
        }
        finally
        {
            Console.SetError(originalError);
        }
    }

    /// <summary>
    ///     Test that the classification used by Main's expected-error catch includes every argument, file, data, and
    ///     network failure type that the tool expects.
    /// </summary>
    /// <remarks>
    ///     Only the classification is verified here. Main's catch, stderr format, and exit code are verified end to
    ///     end by the Program_Main_* tests, with argument failures and a file failure.
    /// </remarks>
    [Fact]
    public void Program_IsExpectedError_ExpectedFailure_ReturnsTrue()
    {
        // Arrange: one failure of every expected kind, including IOException subclasses
        Exception[] failures =
        [
            new ArgumentException("message"),
            new InvalidOperationException("message"),
            new IOException("message"),
            new FileNotFoundException("message"),
            new DirectoryNotFoundException("message"),
            new UnauthorizedAccessException("message"),
            new FormatException("message"),
            new InvalidDataException("message"),
            new System.Text.Json.JsonException("message"),
            new System.Net.Http.HttpRequestException("message")
        ];

        // Act & Assert: each is classed as an expected error
        Assert.All(failures, failure => Assert.True(Program.IsExpectedError(failure), failure.GetType().Name));
    }

    /// <summary>
    ///     Test that a programming fault is not classed as an expected error.
    /// </summary>
    [Fact]
    public void Program_IsExpectedError_UnexpectedFailure_ReturnsFalse()
    {
        // Arrange: a failure that indicates a defect, not bad input
        var exception = new NullReferenceException("message");

        // Act: classify the failure
        var expected = Program.IsExpectedError(exception);

        // Assert: it is not classed as expected, so it stays on the unexpected-error path
        Assert.False(expected);
    }

    /// <summary>
    ///     Test that Run with short version flag -v displays version.
    /// </summary>
    [Fact]
    public void Program_Run_WithShortVersionFlag_DisplaysVersion()
    {
        // Arrange: setup test conditions
        var originalOut = Console.Out;
        try
        {
            using var outWriter = new StringWriter();
            Console.SetOut(outWriter);
            using var context = Context.Create(["-v"]);

            // Act: execute the operation being tested
            Program.Run(context);

            // Assert: verify expected behavior
            var output = outWriter.ToString();
            Assert.Contains(Program.Version, output);
            Assert.Equal(0, context.ExitCode);
        }
        finally
        {
            Console.SetOut(originalOut);
        }
    }

    /// <summary>
    ///     Test that Run with short help flag -h displays usage.
    /// </summary>
    [Fact]
    public void Program_Run_WithShortHelpFlag_DisplaysUsage()
    {
        // Arrange: setup test conditions
        var originalOut = Console.Out;
        try
        {
            using var outWriter = new StringWriter();
            Console.SetOut(outWriter);
            using var context = Context.Create(["-h"]);

            // Act: execute the operation being tested
            Program.Run(context);

            // Assert: verify expected behavior
            var output = outWriter.ToString();
            Assert.Contains("Usage:", output);
            Assert.Contains("Options:", output);
            Assert.Equal(0, context.ExitCode);
        }
        finally
        {
            Console.SetOut(originalOut);
        }
    }

    /// <summary>
    ///     Test that Run with short help flag -? displays usage.
    /// </summary>
    [Fact]
    public void Program_Run_WithQuestionMarkFlag_DisplaysUsage()
    {
        // Arrange: setup test conditions
        var originalOut = Console.Out;
        try
        {
            using var outWriter = new StringWriter();
            Console.SetOut(outWriter);
            using var context = Context.Create(["-?"]);

            // Act: execute the operation being tested
            Program.Run(context);

            // Assert: verify expected behavior
            var output = outWriter.ToString();
            Assert.Contains("Usage:", output);
            Assert.Contains("Options:", output);
            Assert.Equal(0, context.ExitCode);
        }
        finally
        {
            Console.SetOut(originalOut);
        }
    }

    /// <summary>
    ///     Test that Run with the serve verb starts the web server and stops it when cancelled.
    /// </summary>
    [Fact]
    public async Task Program_Run_WithServeVerb_StartsServerAndStopsOnCancellation()
    {
        // Arrange: wait for the shared hermetic validation run first, because this server creates the database that
        // the test process configures and that run proves it does not create; serve on a free loopback port, silent
        _ = RealValidationRun.Result;
        var url = $"http://127.0.0.1:{ServerProcess.GetFreePort()}";
        using var context = Context.Create(["serve", "--urls", url, "--silent"]);
        using var cts = new CancellationTokenSource();
        var serverTask = Task.Run(() => Program.RunWithCancellation(context, cts.Token), TestContext.Current.CancellationToken);

        try
        {
            // Act: wait for the health endpoint to answer
            using var client = new HttpClient { Timeout = TimeSpan.FromSeconds(2) };
            string? body = null;
            var deadline = DateTime.UtcNow.AddSeconds(30);
            while (body is null && DateTime.UtcNow < deadline && !serverTask.IsCompleted)
            {
                try
                {
                    body = await client.GetStringAsync($"{url}/health", TestContext.Current.CancellationToken);
                }
                catch (HttpRequestException)
                {
                    await Task.Delay(100, TestContext.Current.CancellationToken);
                }
            }

            // Assert: the server answered while running
            Assert.Equal("Healthy", body);
        }
        finally
        {
            // Stop the server and wait for Run to return
            await cts.CancelAsync();
            await serverTask.WaitAsync(TimeSpan.FromSeconds(30), TestContext.Current.CancellationToken);
        }

        // Assert: a clean stop is not an error
        Assert.Equal(0, context.ExitCode);
    }

    /// <summary>
    ///     Test that Run with the serve verb reports an unusable address as an error instead of throwing.
    /// </summary>
    [Fact]
    public void Program_Run_WithServeVerb_PortInUse_ReportsError()
    {
        // Arrange: wait for the shared hermetic validation run first (see the test above); occupy a port so the server
        // cannot bind it
        _ = RealValidationRun.Result;
        using var listener = new System.Net.Sockets.TcpListener(System.Net.IPAddress.Loopback, 0);
        listener.Start();
        try
        {
            var port = ((System.Net.IPEndPoint)listener.LocalEndpoint).Port;
            using var context = Context.Create(["serve", "--urls", $"http://127.0.0.1:{port}", "--silent"]);

            // Act: try to start the server
            Program.Run(context);

            // Assert: failure is reported through the exit code, not an exception
            Assert.Equal(1, context.ExitCode);
        }
        finally
        {
            listener.Stop();
        }
    }

    /// <summary>
    ///     Test that the help text documents the serve verb and the --urls option.
    /// </summary>
    [Fact]
    public void Program_Run_WithHelpFlag_ListsServeVerbAndUrlsOption()
    {
        // Arrange: capture console output
        var originalOut = Console.Out;
        try
        {
            using var outWriter = new StringWriter();
            Console.SetOut(outWriter);
            using var context = Context.Create(["--help"]);

            // Act: print help
            Program.Run(context);

            // Assert: the serve verb and --urls option are documented
            var output = outWriter.ToString();
            Assert.Contains("serve", output);
            Assert.Contains("--urls", output);
            Assert.Contains("http://localhost:5000", output);
        }
        finally
        {
            Console.SetOut(originalOut);
        }
    }

    /// <summary>
    ///     Test that the help text documents the user add verb, its options, and where the password comes from.
    /// </summary>
    [Fact]
    public void Program_Run_WithHelpFlag_ListsUserAddVerbAndOptions()
    {
        // Arrange: capture console output
        var originalOut = Console.Out;
        try
        {
            using var outWriter = new StringWriter();
            Console.SetOut(outWriter);
            using var context = Context.Create(["--help"]);

            // Act: print help
            Program.Run(context);

            // Assert: the verb, the options and the password sources are documented
            var output = outWriter.ToString();
            Assert.Contains("user add", output);
            Assert.Contains("--username", output);
            Assert.Contains("--display-name", output);
            Assert.Contains("--system-admin", output);
        }
        finally
        {
            Console.SetOut(originalOut);
        }
    }

    /// <summary>
    ///     Test that the help text documents where the password of the user add verb is read from.
    /// </summary>
    [Fact]
    public void Program_Run_WithHelpFlag_ListsUserAddPasswordSources()
    {
        // Arrange: capture console output
        var originalOut = Console.Out;
        try
        {
            using var outWriter = new StringWriter();
            Console.SetOut(outWriter);
            using var context = Context.Create(["--help"]);

            // Act: print help
            Program.Run(context);

            // Assert: the environment variable, standard input and the prompt are documented
            var output = outWriter.ToString();
            Assert.Contains("the password is read from the REVIEWCENTER_PASSWORD", output);
            Assert.Contains("environment variable, else standard input, else a prompt", output);
        }
        finally
        {
            Console.SetOut(originalOut);
        }
    }

    /// <summary>
    ///     Test that the help text documents the audit verify verb.
    /// </summary>
    [Fact]
    public void Program_Run_Help_DocumentsAuditVerify()
    {
        // Arrange: capture console output
        var originalOut = Console.Out;
        try
        {
            using var outWriter = new StringWriter();
            Console.SetOut(outWriter);
            using var help = Context.Create(["--help"]);

            // Act: print help
            Program.Run(help);

            // Assert: the verb is documented
            Assert.Contains("audit verify", outWriter.ToString(), StringComparison.Ordinal);
        }
        finally
        {
            Console.SetOut(originalOut);
        }
    }

    /// <summary>
    ///     Test that the help text documents the keys reprotect verb.
    /// </summary>
    [Fact]
    public void Program_Run_Help_DocumentsKeysReprotect()
    {
        // Arrange: capture console output
        var originalOut = Console.Out;
        try
        {
            using var outWriter = new StringWriter();
            Console.SetOut(outWriter);
            using var help = Context.Create(["--help"]);

            // Act: print help
            Program.Run(help);

            // Assert: the verb is documented
            Assert.Contains("keys reprotect", outWriter.ToString(), StringComparison.Ordinal);
        }
        finally
        {
            Console.SetOut(originalOut);
        }
    }

    /// <summary>
    ///     Test that Run with the user add verb creates the user in the configured database, with the password from
    ///     the environment, and never prints the password.
    /// </summary>
    [Fact]
    public void Program_Run_WithUserAddVerb_PasswordFromEnvironment_CreatesUser()
    {
        // Arrange: a new database and the password in the environment, not on the command line
        const string password = "correct horse battery";
        var connectionString = TestDatabase.NewConnectionString();

        // Act: dispatch the user add verb
        var (exitCode, output, error) = RunWithDatabase(
            connectionString, password, "user", "add", "--username", "dispatch.user", "--display-name", "Dispatch User");

        // Assert: success, the user is in the configured database, and the password is never printed
        Assert.Equal(0, exitCode);
        Assert.Contains("Created user 'dispatch.user'.", output);
        Assert.DoesNotContain(password, output + error);
        Assert.Equal(1L, CountUsers(connectionString, "dispatch.user"));
    }

    /// <summary>
    ///     Test that Run with the user add verb reports a user name that already exists as an error with exit code 1.
    /// </summary>
    [Fact]
    public void Program_Run_WithUserAddVerb_DuplicateUser_ReportsErrorWithExitCodeOne()
    {
        // Arrange: a database that already holds the user
        const string password = "correct horse battery";
        var connectionString = TestDatabase.NewConnectionString();
        string[] arguments = ["user", "add", "--username", "dispatch.user", "--display-name", "Dispatch User"];
        var (firstExitCode, _, _) = RunWithDatabase(connectionString, password, arguments);
        Assert.Equal(0, firstExitCode);

        // Act: dispatch the same user add verb again
        var (exitCode, output, error) = RunWithDatabase(connectionString, password, arguments);

        // Assert: an error with exit code 1, no second user, and the password is never printed
        Assert.Equal(1, exitCode);
        Assert.Contains("already exists", error);
        Assert.DoesNotContain(password, output + error);
        Assert.Equal(1L, CountUsers(connectionString, "dispatch.user"));
    }

    /// <summary>
    ///     Test that Run with the audit verify verb runs the audit trail verification: a database file that does not
    ///     exist is reported as an error with exit code 1 and is not created.
    /// </summary>
    [Fact]
    public void Program_Run_WithAuditVerifyVerb_MissingDatabase_ReportsErrorWithExitCodeOne()
    {
        // Arrange: a database path in a folder that does not exist
        var folder = Path.Combine(TestDatabase.Root, "missing-" + Guid.NewGuid().ToString("N"));
        var path = Path.Combine(folder, "missing.db");

        // Act: dispatch the audit verify verb
        var (exitCode, _, error) = RunWithDatabase($"Data Source={path};Pooling=False", null, "audit", "verify");

        // Assert: the verification reports the missing file, and nothing was created
        Assert.Equal(1, exitCode);
        Assert.Contains("The database file does not exist", error);
        Assert.False(File.Exists(path), "The verification must never create the database");
        Assert.False(Directory.Exists(folder), "The verification must never create the folder of the database");
    }

    /// <summary>
    ///     Test that Run with the keys reprotect verb runs the key rotation: a database file that does not exist is
    ///     refused with exit code 1 and is not created.
    /// </summary>
    [Fact]
    public void Program_Run_WithKeysReprotectVerb_MissingDatabase_ReportsErrorWithExitCodeOne()
    {
        // Arrange: a database path in a folder that does not exist
        var folder = Path.Combine(TestDatabase.Root, "missing-" + Guid.NewGuid().ToString("N"));
        var path = Path.Combine(folder, "missing.db");

        // Act: dispatch the keys reprotect verb
        var (exitCode, _, error) = RunWithDatabase($"Data Source={path};Pooling=False", null, "keys", "reprotect");

        // Assert: the rotation refuses the missing file, and nothing was created
        Assert.Equal(1, exitCode);
        Assert.Contains("The database file does not exist", error);
        Assert.False(File.Exists(path), "The rotation must never create the database");
        Assert.False(Directory.Exists(folder), "The rotation must never create the folder of the database");
    }

    /// <summary>
    ///     Runs the program with the arguments against the given database, capturing the console output and error.
    /// </summary>
    /// <param name="connectionString">The connection string put into the configuration environment variable.</param>
    /// <param name="password">The password put into its environment variable, or <c>null</c> to leave it as it is.</param>
    /// <param name="arguments">The command-line arguments.</param>
    /// <returns>The exit code, the standard output and the standard error.</returns>
    /// <remarks>
    ///     The environment variables are process-wide, so the previous values are put back afterwards. The class is in
    ///     the sequential collection, which keeps the other tests that read them from running at the same time.
    /// </remarks>
    private static (int ExitCode, string Output, string Error) RunWithDatabase(
        string connectionString,
        string? password,
        params string[] arguments)
    {
        var originalOut = Console.Out;
        var originalError = Console.Error;
        var previousConnectionString = Environment.GetEnvironmentVariable(TestDatabase.ConnectionStringVariable);
        var previousPassword = Environment.GetEnvironmentVariable(UserCommand.PasswordVariable);
        try
        {
            using var outWriter = new StringWriter();
            using var errorWriter = new StringWriter();
            Console.SetOut(outWriter);
            Console.SetError(errorWriter);
            Environment.SetEnvironmentVariable(TestDatabase.ConnectionStringVariable, connectionString);
            if (password is not null)
            {
                Environment.SetEnvironmentVariable(UserCommand.PasswordVariable, password);
            }

            using var context = Context.Create(arguments);
            Program.Run(context);
            return (context.ExitCode, outWriter.ToString(), errorWriter.ToString());
        }
        finally
        {
            Environment.SetEnvironmentVariable(UserCommand.PasswordVariable, previousPassword);
            Environment.SetEnvironmentVariable(TestDatabase.ConnectionStringVariable, previousConnectionString);
            Console.SetError(originalError);
            Console.SetOut(originalOut);
        }
    }

    /// <summary>
    ///     Counts the users with a user name in a database.
    /// </summary>
    /// <param name="connectionString">The connection string of the database.</param>
    /// <param name="username">The user name.</param>
    /// <returns>The number of users with that name.</returns>
    private static long CountUsers(string connectionString, string username)
    {
        using var connection = new SqliteConnection(connectionString);
        connection.Open();
        using var command = connection.CreateCommand();
        command.CommandText = "SELECT COUNT(*) FROM Users WHERE Username = $name";
        command.Parameters.AddWithValue("$name", username);
        return (long)command.ExecuteScalar()!;
    }
}

