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
using DemaConsulting.ReviewCenter.Hosting;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace DemaConsulting.ReviewCenter.Tests.Hosting;

/// <summary>
///     Unit tests for the <see cref="UserCommand"/> (the <c>user add</c> verb).
/// </summary>
[Collection("Sequential")]
public class UserCommandTests
{
    /// <summary>
    ///     A password that satisfies the policy.
    /// </summary>
    private const string Password = "correct horse battery";

    /// <summary>
    ///     Test that the command creates the user in a new database with a hashed password, and reports it
    ///     without printing the password.
    /// </summary>
    [Fact]
    public async Task UserCommand_Run_ValidUser_CreatesUserAndReportsItWithoutPassword()
    {
        // Arrange: a new database and a password supplied by the source
        var connectionString = TestDatabase.NewConnectionString();

        // Act: add a system administrator
        var (exitCode, output) = Run(connectionString, () => Password, "--username", "root", "--display-name", "Root User", "--system-admin");

        // Assert: success, a report that names the user, no password in the output, and the user can sign in
        Assert.Equal(0, exitCode);
        Assert.Contains("Created user 'root' (system administrator).", output, StringComparison.Ordinal);
        Assert.DoesNotContain(Password, output, StringComparison.Ordinal);
        await using var app = await TestWebApp.StartAsync(new CapturingLoggerProvider(), connectionString, ["serve", "--silent"]);
        var user = await app.Services.GetRequiredService<UserService>()
            .AuthenticateAsync("root", Password, TestContext.Current.CancellationToken);
        Assert.Equal("Root User", user?.DisplayName);
        Assert.True(user?.IsSystemAdmin);
    }

    /// <summary>
    ///     Test that the user is an ordinary user unless the switch is given.
    /// </summary>
    [Fact]
    public async Task UserCommand_Run_NoSwitch_CreatesOrdinaryUser()
    {
        // Arrange: a new database
        var connectionString = TestDatabase.NewConnectionString();

        // Act: add a user without the switch
        var (exitCode, _) = Run(connectionString, () => Password, "--username", "ann", "--display-name", "Ann");

        // Assert: the user is not a system administrator
        Assert.Equal(0, exitCode);
        await using var app = await TestWebApp.StartAsync(new CapturingLoggerProvider(), connectionString, ["serve", "--silent"]);
        var user = await app.Services.GetRequiredService<UserService>().GetAsync("ann", TestContext.Current.CancellationToken);
        Assert.False(user?.IsSystemAdmin);
    }

    /// <summary>
    ///     Test that the report of a user that is not a system administrator names the user and carries no
    ///     administrator mark.
    /// </summary>
    [Fact]
    public void UserCommand_Run_NoSwitch_ReportsUserWithoutAdministratorMark()
    {
        // Arrange: a new database
        var connectionString = TestDatabase.NewConnectionString();

        // Act: add a user without the switch
        var (exitCode, output) = Run(connectionString, () => Password, "--username", "ann", "--display-name", "Ann");

        // Assert: success, the report names the user, and it does not say that the user is a system administrator
        Assert.Equal(0, exitCode);
        Assert.Contains("Created user 'ann'.", output, StringComparison.Ordinal);
        Assert.DoesNotContain("system administrator", output, StringComparison.Ordinal);
    }

    /// <summary>
    ///     Test that the password is taken from the environment variable when no password source is supplied.
    /// </summary>
    [Fact]
    public async Task UserCommand_Run_PasswordInEnvironment_CreatesUserWithThatPassword()
    {
        // Arrange: a new database and a password in the environment variable (a process-wide setting that is put
        // back afterwards; no other test of this class reads it, because they all supply a password source)
        const string environmentPassword = "staple environment battery";
        var connectionString = TestDatabase.NewConnectionString();
        var previous = Environment.GetEnvironmentVariable(UserCommand.PasswordVariable);
        int exitCode;
        try
        {
            Environment.SetEnvironmentVariable(UserCommand.PasswordVariable, environmentPassword);

            // Act: add a user without a password source, so that the command reads the real sources
            (exitCode, _) = Run(connectionString, (string?)null, (Func<string?>?)null, "--username", "ann", "--display-name", "Ann");
        }
        finally
        {
            Environment.SetEnvironmentVariable(UserCommand.PasswordVariable, previous);
        }

        // Assert: success, and the user signs in with the password of the environment variable
        Assert.Equal(0, exitCode);
        await using var app = await TestWebApp.StartAsync(new CapturingLoggerProvider(), connectionString, ["serve", "--silent"]);
        var user = await app.Services.GetRequiredService<UserService>()
            .AuthenticateAsync("ann", environmentPassword, TestContext.Current.CancellationToken);
        Assert.Equal("Ann", user?.DisplayName);
    }

    /// <summary>
    ///     Test that a user name that breaks the user name rules is reported as an error with exit code 1 and that no
    ///     user is created.
    /// </summary>
    [Fact]
    public async Task UserCommand_Run_InvalidUserName_ReportsErrorAndCreatesNothing()
    {
        // Arrange: a new database
        var connectionString = TestDatabase.NewConnectionString();

        // Act: add a user whose name has a space, which the user name rules do not allow
        var (exitCode, output) = Run(connectionString, () => Password, "--username", "a b", "--display-name", "Ann");

        // Assert: exit code 1, the rule is explained, and no user exists
        Assert.Equal(1, exitCode);
        Assert.Contains("The user name must be", output, StringComparison.Ordinal);
        await using var app = await TestWebApp.StartAsync(new CapturingLoggerProvider(), connectionString, ["serve", "--silent"]);
        Assert.Null(await app.Services.GetRequiredService<UserService>().GetAsync("a b", TestContext.Current.CancellationToken));
    }

    /// <summary>
    ///     Test that a user name that exists is reported as an error with exit code 1.
    /// </summary>
    [Fact]
    public void UserCommand_Run_UserNameTaken_ReportsErrorWithExitCodeOne()
    {
        // Arrange: a database that already has the user
        var connectionString = TestDatabase.NewConnectionString();
        Run(connectionString, () => Password, "--username", "ann", "--display-name", "Ann");

        // Act: add the same user again
        var (exitCode, output) = Run(connectionString, () => Password, "--username", "ANN", "--display-name", "Other");

        // Assert: exit code 1 and a message that says the name is taken
        Assert.Equal(1, exitCode);
        Assert.Contains("already", output, StringComparison.OrdinalIgnoreCase);
    }

    /// <summary>
    ///     Test that a password that breaks the policy is reported as an error with exit code 1, without
    ///     printing the password.
    /// </summary>
    [Fact]
    public async Task UserCommand_Run_PasswordTooShort_ReportsErrorAndCreatesNothing()
    {
        // Arrange: a new database
        var connectionString = TestDatabase.NewConnectionString();

        // Act: add a user with a short password
        var (exitCode, output) = Run(connectionString, () => "short", "--username", "ann", "--display-name", "Ann");

        // Assert: exit code 1, the rule is explained, the password is not echoed, and nothing was created
        Assert.Equal(1, exitCode);
        Assert.Contains("characters", output, StringComparison.Ordinal);
        Assert.DoesNotContain("short", output, StringComparison.Ordinal);
        await using var app = await TestWebApp.StartAsync(new CapturingLoggerProvider(), connectionString, ["serve", "--silent"]);
        Assert.Null(await app.Services.GetRequiredService<UserService>().GetAsync("ann", TestContext.Current.CancellationToken));
    }

    /// <summary>
    ///     Test that a missing password is reported as an error with exit code 1 before a database is created.
    /// </summary>
    [Fact]
    public void UserCommand_Run_NoPassword_ReportsErrorWithExitCodeOne()
    {
        // Arrange: a database location that does not exist yet
        var connectionString = TestDatabase.NewConnectionString();

        // Act: add a user whose password source has nothing
        var (exitCode, output) = Run(connectionString, () => null, "--username", "ann", "--display-name", "Ann");

        // Assert: exit code 1 and the message; no database file was created
        Assert.Equal(1, exitCode);
        Assert.Contains("No password was provided.", output, StringComparison.Ordinal);
        var file = connectionString.Split(';')[0].Replace("Data Source=", string.Empty, StringComparison.Ordinal);
        Assert.False(File.Exists(file));
    }

    /// <summary>
    ///     Test that adding a user neither creates a key nor scans the secrets: the key folder it is pointed at stays
    ///     absent, even though the database is new.
    /// </summary>
    [Fact]
    public void UserCommand_Run_ValidUser_CreatesNoKeyFile()
    {
        // Arrange: a new database and a key folder that does not exist
        var connectionString = TestDatabase.NewConnectionString();
        using var folder = new Utilities.TemporaryDirectory();
        var keys = Path.Combine(folder.DirectoryPath, "keys");

        // Act
        var (exitCode, _) = Run(connectionString, keys, () => Password, "--username", "ann", "--display-name", "Ann");

        // Assert: the user was created, and no key or folder
        Assert.Equal(0, exitCode);
        Assert.False(Directory.Exists(keys), "user add must not create the key ring");
    }

    /// <summary>
    ///     Test that a null context is refused.
    /// </summary>
    [Fact]
    public void UserCommand_Run_NullContext_ThrowsArgumentNullException()
    {
        // Arrange: (none)

        // Act and assert: refused
        Assert.Throws<ArgumentNullException>(() => UserCommand.Run(null!));
    }

    /// <summary>
    ///     Makes the key presses of a typed text, ended by the Enter key.
    /// </summary>
    /// <param name="text">The text; <c>\b</c> stands for the Backspace key.</param>
    /// <returns>A function that gives the next key press each time it is called.</returns>
    private static Func<ConsoleKeyInfo> TypedKeys(string text)
    {
        var keys = new Queue<ConsoleKeyInfo>(
            text.Select(c => c == '\b'
                ? new ConsoleKeyInfo('\b', ConsoleKey.Backspace, false, false, false)
                : new ConsoleKeyInfo(c, ConsoleKey.A, false, false, false))
                .Append(new ConsoleKeyInfo('\r', ConsoleKey.Enter, false, false, false)));
        return keys.Dequeue;
    }

    /// <summary>
    ///     Test that the prompt asks for the password and then for the repeated password, and returns the value when
    ///     both entries are the same.
    /// </summary>
    [Fact]
    public void UserCommand_Prompt_BothEntries_AreAskedAndTheSameValueIsReturned()
    {
        // Arrange: a keyboard that gives the same entry twice and a writer for the questions
        var entries = new Queue<string>(["correct horse", "correct horse"]);
        var prompts = new StringWriter();

        // Act: run the prompt
        var password = UserCommand.Prompt(entries.Dequeue, prompts);

        // Assert: the value is returned, both entries were read, and both questions were asked in order
        Assert.Equal("correct horse", password);
        Assert.Empty(entries);
        Assert.Equal("Password: Repeat password: ", prompts.ToString());
    }

    /// <summary>
    ///     Test that two different entries are refused with the error that the passwords do not match.
    /// </summary>
    [Fact]
    public void UserCommand_Prompt_DifferentEntries_ThrowsInvalidOperation()
    {
        // Arrange: a keyboard that gives two different entries
        var entries = new Queue<string>(["correct horse", "correct hose"]);

        // Act: run the prompt
        var exception = Assert.Throws<InvalidOperationException>(() => UserCommand.Prompt(entries.Dequeue, new StringWriter()));

        // Assert: the message says that the passwords do not match
        Assert.Equal("The passwords do not match.", exception.Message);
    }

    /// <summary>
    ///     Test that the Backspace key removes the last character that was typed.
    /// </summary>
    [Fact]
    public void UserCommand_ReadMasked_Backspace_RemovesLastCharacter()
    {
        // Arrange: the keys a, b, Backspace, c and Enter
        var echo = new StringWriter();

        // Act: read the line
        var text = UserCommand.ReadMasked(TypedKeys("ab\bc"), echo);

        // Assert: the b was removed, and the typed characters were not echoed
        Assert.Equal("ac", text);
        Assert.Equal(Environment.NewLine, echo.ToString());
    }

    /// <summary>
    ///     Runs the user command with the given arguments against a database.
    /// </summary>
    /// <param name="connectionString">The connection string of the database.</param>
    /// <param name="passwordSource">Supplies the password.</param>
    /// <param name="arguments">The arguments after <c>user add</c>.</param>
    /// <returns>The exit code and everything the command wrote.</returns>
    private static (int ExitCode, string Output) Run(string connectionString, Func<string?> passwordSource, params string[] arguments) =>
        Run(connectionString, null, passwordSource, arguments);

    /// <summary>
    ///     Runs the user command with the given arguments against a database and a key folder.
    /// </summary>
    /// <param name="connectionString">The connection string of the database.</param>
    /// <param name="keysPath">The key folder to configure, or <c>null</c> for the default.</param>
    /// <param name="passwordSource">Supplies the password; <c>null</c> selects the real password sources.</param>
    /// <param name="arguments">The arguments after <c>user add</c>.</param>
    /// <returns>The exit code and everything the command wrote.</returns>
    private static (int ExitCode, string Output) Run(
        string connectionString,
        string? keysPath,
        Func<string?>? passwordSource,
        params string[] arguments)
    {
        var log = Path.Combine(Path.GetTempPath(), "ReviewCenterTests-" + Guid.NewGuid().ToString("N") + ".log");
        try
        {
            int exitCode;
            using (var context = Context.Create(["user", "add", "--silent", "--log", log, .. arguments]))
            {
                UserCommand.Run(
                    context,
                    passwordSource,
                    configuration => configuration.AddInMemoryCollection(new Dictionary<string, string?>
                    {
                        ["Database:ConnectionString"] = connectionString,
                        ["DataProtection:KeysPath"] = keysPath
                    }));
                exitCode = context.ExitCode;
            }

            return (exitCode, File.ReadAllText(log));
        }
        finally
        {
            File.Delete(log);
        }
    }
}
