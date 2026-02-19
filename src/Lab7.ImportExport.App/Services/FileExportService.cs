using System.Collections.Generic;
using System.IO;
using Lab7.ImportExport.App.Logging;

namespace Lab7.ImportExport.App.Services;

public class FileExportService
{
    public void ExportToText(string path, IEnumerable<string> items)
    {
        try
        {
            // StreamWriter is appropriate because it's optimized for writing strings to streams
            using StreamWriter writer = new(path);
            foreach (var item in items)
            {
                writer.WriteLine(item);
            }
        }
        catch (System.Exception ex)
        {
            LoggingService.LogException(ex);
            throw;
        }
    }
}