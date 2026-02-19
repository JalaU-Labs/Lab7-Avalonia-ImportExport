using System;
using System.IO;

namespace Lab7.ImportExport.App.Logging;

public static class LoggingService
{
    private static readonly string LogPath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "logs", "app.log");

    public static void LogException(Exception ex)
    {
        try
        {
            string directory = Path.GetDirectoryName(LogPath)!;
            if (!Directory.Exists(directory)) Directory.CreateDirectory(directory);

            // Use StreamWriter with append: true
            using StreamWriter writer = new(LogPath, append: true);
            writer.WriteLine($"[{DateTime.Now:yyyy-MM-dd HH:mm:ss}] ERROR: {ex.GetType().Name}");
            writer.WriteLine($"Message: {ex.Message}");
            writer.WriteLine($"StackTrace: {ex.StackTrace}");
            writer.WriteLine(new string('-', 40));
        }
        catch
        {
            // If logging fails, we can't do much more than console
            Console.WriteLine("Critical failure in Logging Service.");
        }
    }
}