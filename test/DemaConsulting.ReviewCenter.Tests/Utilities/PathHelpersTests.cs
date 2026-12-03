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

using DemaConsulting.ReviewCenter.Utilities;

namespace DemaConsulting.ReviewCenter.Tests;

/// <summary>
///     Tests for the PathHelpers class.
/// </summary>
[Collection("Sequential")]
public class PathHelpersTests
{
    /// <summary>
    ///     Test that SafePathCombine correctly combines valid paths.
    /// </summary>
    [Fact]
    public void PathHelpers_SafePathCombine_ValidPaths_CombinesCorrectly()
    {
        // Arrange: setup valid base path and relative path for combining
        var basePath = "/home/user/project";
        var relativePath = "subfolder/file.txt";

        // Act: execute the operation being tested
        var result = PathHelpers.SafePathCombine(basePath, relativePath);

        // Assert: verify expected behavior
        Assert.Equal(Path.Combine(basePath, relativePath), result);
    }

    /// <summary>
    ///     Test that SafePathCombine throws ArgumentException for path traversal with double dots.
    /// </summary>
    [Fact]
    public void PathHelpers_SafePathCombine_PathTraversalWithDoubleDots_ThrowsArgumentException()
    {
        // Arrange: setup base path and dangerous path traversal using double dots
        var basePath = "/home/user/project";
        var relativePath = "../etc/passwd";

        // Act: attempt path traversal
        var exception = Record.Exception(() =>
            PathHelpers.SafePathCombine(basePath, relativePath));

        // Assert: verify ArgumentException is thrown with expected message
        var argumentException = Assert.IsType<ArgumentException>(exception);
        Assert.Contains("Invalid path component", argumentException.Message);
    }

    /// <summary>
    ///     Test that SafePathCombine throws ArgumentException for path with double dots in middle.
    /// </summary>
    [Fact]
    public void PathHelpers_SafePathCombine_DoubleDotsInMiddle_ThrowsArgumentException()
    {
        // Arrange: setup base path and path with double dots in middle for traversal attempt
        var basePath = "/home/user/project";
        var relativePath = "subfolder/../../../etc/passwd";

        // Act: attempt path traversal in middle
        var exception = Record.Exception(() =>
            PathHelpers.SafePathCombine(basePath, relativePath));

        // Assert: verify ArgumentException is thrown
        var argumentException = Assert.IsType<ArgumentException>(exception);
        Assert.Contains("Invalid path component", argumentException.Message);
    }

    /// <summary>
    ///     Test that SafePathCombine throws ArgumentException for absolute paths.
    /// </summary>
    [Fact]
    public void PathHelpers_SafePathCombine_AbsolutePath_ThrowsArgumentException()
    {
        // Arrange: setup Unix and Windows absolute path rejection inputs
        var unixBasePath = "/home/user/project";
        var unixRelativePath = "/etc/passwd";
        var windowsBasePath = "C:\\Users\\project";
        var windowsRelativePath = "C:\\Windows\\System32\\file.txt";

        // Act: attempt Unix absolute path rejection, and Windows rejection only on Windows
        var unixException = Record.Exception(() =>
            PathHelpers.SafePathCombine(unixBasePath, unixRelativePath));
        Exception? windowsException = null;
        if (OperatingSystem.IsWindows())
        {
            windowsException = Record.Exception(() =>
                PathHelpers.SafePathCombine(windowsBasePath, windowsRelativePath));
        }

        // Assert: both absolute paths are rejected with ArgumentException
        var unixArgumentException = Assert.IsType<ArgumentException>(unixException);
        Assert.Contains("Invalid path component", unixArgumentException.Message);
        if (OperatingSystem.IsWindows())
        {
            var windowsArgumentException = Assert.IsType<ArgumentException>(windowsException);
            Assert.Contains("Invalid path component", windowsArgumentException.Message);
        }
    }

    /// <summary>
    ///     Test that SafePathCombine correctly handles current directory reference.
    /// </summary>
    [Fact]
    public void PathHelpers_SafePathCombine_CurrentDirectoryReference_CombinesCorrectly()
    {
        // Arrange: setup base path and current directory reference for testing
        var basePath = "/home/user/project";
        var relativePath = "./subfolder/file.txt";

        // Act: execute the operation being tested
        var result = PathHelpers.SafePathCombine(basePath, relativePath);

        // Assert: verify expected behavior
        Assert.Equal(Path.Combine(basePath, relativePath), result);
    }

    /// <summary>
    ///     Test that SafePathCombine correctly handles nested paths.
    /// </summary>
    [Fact]
    public void PathHelpers_SafePathCombine_NestedPaths_CombinesCorrectly()
    {
        // Arrange: setup base path and deeply nested relative path
        var basePath = "/home/user/project";
        var relativePath = "level1/level2/level3/file.txt";

        // Act: execute the operation being tested
        var result = PathHelpers.SafePathCombine(basePath, relativePath);

        // Assert: verify expected behavior
        Assert.Equal(Path.Combine(basePath, relativePath), result);
    }

    /// <summary>
    ///     Test that SafePathCombine correctly handles empty relative path.
    /// </summary>
    [Fact]
    public void PathHelpers_SafePathCombine_EmptyRelativePath_ReturnsBasePath()
    {
        // Arrange: setup base path and empty relative path for testing edge case
        var basePath = "/home/user/project";
        var relativePath = "";

        // Act: execute the operation being tested
        var result = PathHelpers.SafePathCombine(basePath, relativePath);

        // Assert: the base path itself is returned
        Assert.Equal(basePath, result);
    }

    /// <summary>
    ///     Test that SafePathCombine correctly handles paths with segments beginning with double dots (not traversal).
    /// </summary>
    [Fact]
    public void PathHelpers_SafePathCombine_DotDotPrefixedName_CombinesCorrectly()
    {
        // Arrange: setup base path and directory name starting with double dots (not traversal)
        var basePath = "/home/user/project";
        var relativePath = "..data/file.txt";

        // Act: execute the operation being tested
        var result = PathHelpers.SafePathCombine(basePath, relativePath);

        // Assert: verify expected behavior
        Assert.Equal(Path.Combine(basePath, relativePath), result);
    }

    /// <summary>
    ///     Test that SafePathCombine throws ArgumentNullException when basePath is null.
    /// </summary>
    [Fact]
    public void PathHelpers_SafePathCombine_NullBasePath_ThrowsArgumentNullException()
    {
        // Arrange: no setup required; the null basePath is the input under test

        // Act: combine with a null basePath
        var exception = Record.Exception(() =>
            PathHelpers.SafePathCombine(null!, "file.txt"));

        // Assert: ArgumentNullException is thrown
        Assert.IsType<ArgumentNullException>(exception);
    }

    /// <summary>
    ///     Test that SafePathCombine throws ArgumentNullException when relativePath is null.
    /// </summary>
    [Fact]
    public void PathHelpers_SafePathCombine_NullRelativePath_ThrowsArgumentNullException()
    {
        // Arrange: no setup required; the null relativePath is the input under test

        // Act: combine with a null relativePath
        var exception = Record.Exception(() =>
            PathHelpers.SafePathCombine("/home/user", null!));

        // Assert: ArgumentNullException is thrown
        Assert.IsType<ArgumentNullException>(exception);
    }

    /// <summary>
    ///     Test that CreateParentDirectory creates every missing folder of an output file path, but not the file.
    /// </summary>
    [Fact]
    public void PathHelpers_CreateParentDirectory_MissingFolder_CreatesFolder()
    {
        // Arrange: a file path two folder levels below a temporary folder
        using var temp = new TemporaryDirectory();
        var folder = Path.Combine(temp.DirectoryPath, "missing", "sub");
        var filePath = Path.Combine(folder, "output.log");

        // Act: create the folder of the file
        PathHelpers.CreateParentDirectory(filePath);

        // Assert: both folders exist and the file itself was not created
        Assert.True(Directory.Exists(folder));
        Assert.False(File.Exists(filePath));
    }

    /// <summary>
    ///     Test that CreateParentDirectory leaves an existing folder and its files as they are.
    /// </summary>
    [Fact]
    public void PathHelpers_CreateParentDirectory_ExistingFolder_KeepsContents()
    {
        // Arrange: an existing folder that already holds a file
        using var temp = new TemporaryDirectory();
        var existingFile = Path.Combine(temp.DirectoryPath, "existing.txt");
        File.WriteAllText(existingFile, "keep");

        // Act: ask for the folder of a new file in the same folder
        PathHelpers.CreateParentDirectory(Path.Combine(temp.DirectoryPath, "output.log"));

        // Assert: the existing file is unchanged
        Assert.Equal("keep", File.ReadAllText(existingFile));
    }

    /// <summary>
    ///     Test that CreateParentDirectory accepts a bare file name, whose folder is the current folder.
    /// </summary>
    [Fact]
    public void PathHelpers_CreateParentDirectory_BareFileName_CreatesNothing()
    {
        // Arrange: a file name without a folder, which refers to the current folder
        var fileName = $"path_helpers_test_{Guid.NewGuid():N}.log";

        // Act: ask for the folder of the file
        var exception = Record.Exception(() => PathHelpers.CreateParentDirectory(fileName));

        // Assert: no error, and the file was not created in the current folder
        Assert.Null(exception);
        Assert.False(File.Exists(fileName));
    }

    /// <summary>
    ///     Test that CreateParentDirectory throws IOException when a file has the name of the folder.
    /// </summary>
    [Fact]
    public void PathHelpers_CreateParentDirectory_FolderIsFile_ThrowsIOException()
    {
        // Arrange: a file that stands where the folder of the output file must be
        using var temp = new TemporaryDirectory();
        var blockingFile = Path.Combine(temp.DirectoryPath, "blocking.txt");
        File.WriteAllText(blockingFile, "not a folder");

        // Act: ask for a folder below the file
        var exception = Record.Exception(() =>
            PathHelpers.CreateParentDirectory(Path.Combine(blockingFile, "output.log")));

        // Assert: the folder cannot be created, which is reported as an IOException
        Assert.IsAssignableFrom<IOException>(exception);
    }

    /// <summary>
    ///     Test that CreateParentDirectory throws ArgumentNullException when the file path is null.
    /// </summary>
    [Fact]
    public void PathHelpers_CreateParentDirectory_NullPath_ThrowsArgumentNullException()
    {
        // Arrange: no setup required; the null file path is the input under test

        // Act: ask for the folder of a null path
        var exception = Record.Exception(() => PathHelpers.CreateParentDirectory(null!));

        // Assert: ArgumentNullException is thrown
        Assert.IsType<ArgumentNullException>(exception);
    }

    /// <summary>
    ///     Test that CreateParentDirectory throws ArgumentException when the file path is empty or blank.
    /// </summary>
    /// <param name="filePath">The empty or blank path.</param>
    [Theory]
    [InlineData("")]
    [InlineData("   ")]
    public void PathHelpers_CreateParentDirectory_BlankPath_ThrowsArgumentException(string filePath)
    {
        // Arrange: no setup required; the blank path is the input under test

        // Act: ask for the folder of a path that names no file
        var exception = Record.Exception(() => PathHelpers.CreateParentDirectory(filePath));

        // Assert: ArgumentException is thrown
        Assert.IsType<ArgumentException>(exception);
    }
}


