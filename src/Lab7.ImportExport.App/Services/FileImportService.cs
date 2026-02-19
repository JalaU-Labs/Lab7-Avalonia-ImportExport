using System.Collections.Generic;
using System.IO;
using System.Linq;
using Lab7.ImportExport.App.Logging;

namespace Lab7.ImportExport.App.Services;

public class FileImportService
{
    public List<string> ImportFromText(string path)
    {
        try
        {
            var result = new List<string>();
            // StreamReader is appropriate for forward-only reading of text characters
            using StreamReader reader = new(path);
            string? line;
            while ((line = reader.ReadLine()) != null)
            {
                result.Add(line);
            }

            // Using LINQ to clean and filter data
            // We trim spaces, convert to uppercase for consistency, and remove empty entries
            return result
                .Where(s => !string.IsNullOrWhiteSpace(s))
                .Select(s => s.Trim().ToUpper())
                .Distinct()
                .OrderBy(s => s)
                .ToList();
        }
        catch (System.Exception ex)
        {
            LoggingService.LogException(ex);
            throw;
        }
    }
}