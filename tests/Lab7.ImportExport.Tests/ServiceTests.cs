using System.Collections.Generic;
using System.IO;
using Lab7.ImportExport.App.Services;
using Xunit;

namespace Lab7.ImportExport.Tests;

public class ServiceTests
{
    private readonly FileImportService _importService = new();
    private readonly FileExportService _exportService = new();

    [Fact]
    public void ImportFromText_ShouldCleanAndSortData()
    {
        // Arrange: Create a temporary file with messy data
        string tempFile = "test_import.txt";
        File.WriteAllLines(tempFile, new[] { " windows ", "", "linux", "WINDOWS", "macos " });

        // Act: Import using our service (which uses LINQ)
        var result = _importService.ImportFromText(tempFile);

        // Assert: Verify LINQ operations (Distinct, Trim, Upper, OrderBy)
        Assert.Equal(3, result.Count);
        Assert.Equal("LINUX", result[0]);
        Assert.Equal("MACOS", result[1]);
        Assert.Equal("WINDOWS", result[2]);

        // Cleanup
        File.Delete(tempFile);
    }

    [Fact]
    public void ExportToText_ShouldCreateValidFile()
    {
        // Arrange
        string tempFile = "test_export.txt";
        var items = new List<string> { "Item 1", "Item 2" };

        // Act
        _exportService.ExportToText(tempFile, items);

        // Assert
        Assert.True(File.Exists(tempFile));
        var content = File.ReadAllLines(tempFile);
        Assert.Equal(2, content.Length);
        Assert.Equal("Item 1", content[0]);

        // Cleanup
        File.Delete(tempFile);
    }
}