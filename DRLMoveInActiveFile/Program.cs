using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data.SqlClient;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.IO.Compression;

/// <summary>
/// Main program class that handles file backup and archiving operations.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the application. Coordinates the process of reading file paths from database,
    /// moving files to SRCZip locations, and creating a zip archive.
    /// </summary>
    /// <param name="args">Command line arguments (not used)</param>
    static async Task Main(string[] args)
    {
        var logBuilder = new StringBuilder();

        if (ValidateConfiguration(out string basePath, out string connStr, ref logBuilder))
        {
            try
            {
                Console.WriteLine("Start reading file names from DB.");
                Loader.Start();

                var fileMap = await GetFilePathsFromDatabaseAsync(connStr, logBuilder);
                Loader.Stop();
                Console.WriteLine("Completed process of reading file names from DB.");

                if (!fileMap.Any())
                {
                    Console.WriteLine("No files to copy.");
                    return;
                }

                Console.WriteLine("Start creating SRCZip folder.");
                Loader.Start();
                await CopyAndLogFilesAsync(fileMap, basePath, logBuilder);
                Loader.Stop();
                Console.WriteLine("SRCZip folder created successfully.");

                Console.WriteLine("Start creating SRCZip.zip file.");
                Loader.Start();
                await ZipFoldersAsync(basePath, logBuilder);
                Loader.Stop();
                Console.WriteLine("SRCZip.zip created successfully.");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Critical error: {ex.Message}");
                logBuilder.AppendLine($"Critical error: {ex.StackTrace}");
            }
        }
        Console.WriteLine("Start creating log file.");
        // Write log to file in basePath
        string logFilePath = Path.Combine(basePath ?? AppDomain.CurrentDomain.BaseDirectory, $"FileCopy_Log_{DateTime.Now:yyyyMMdd_HHmmss}.txt");
        File.WriteAllText(logFilePath, logBuilder.ToString());
    }

    /// <summary>
    /// Validates the application configuration settings for database connection and service path.
    /// </summary>
    /// <param name="basePath">Output parameter for the base service path</param>
    /// <param name="connStr">Output parameter for the database connection string</param>
    /// <param name="logBuilder">StringBuilder for logging validation messages</param>
    /// <returns>True if configuration is valid, false otherwise</returns>
    private static bool ValidateConfiguration(out string basePath, out string connStr, ref StringBuilder logBuilder)
    {
        basePath = null;
        connStr = null;

        var connStrSetting = ConfigurationManager.ConnectionStrings["DefaultConnection"];
        if (connStrSetting == null || string.IsNullOrWhiteSpace(connStrSetting.ConnectionString))
        {
            logBuilder.AppendLine("Error: 'DefaultConnection' is missing or empty in app.config.");
            return false;
        }

        basePath = ConfigurationManager.AppSettings["ServicePath"];
        if (string.IsNullOrWhiteSpace(basePath))
        {
            logBuilder.AppendLine("Error: 'ServicePath' key is missing or empty in app.config.");
            return false;
        }

        if (!Directory.Exists(basePath))
        {
            logBuilder.AppendLine($"Error: ServicePath directory does not exist: {basePath}");
            return false;
        }

        connStr = connStrSetting.ConnectionString;
        return true;
    }

    /// <summary>
    /// Retrieves file paths from the database for different content types (Product, SalesDocument, BrandStyle, Category).
    /// </summary>
    /// <param name="connStr">Database connection string</param>
    /// <param name="logBuilder">StringBuilder for logging database operation messages</param>
    /// <returns>Dictionary mapping content types to their associated file paths</returns>
    private static async Task<Dictionary<string, List<string>>> GetFilePathsFromDatabaseAsync(string connStr, StringBuilder logBuilder)
    {
        var fileMap = new Dictionary<string, List<string>>();
        var queries = new Dictionary<string, string>
        {
            ["Product"] = @"SELECT PD.DOCUMENTFILEPATH FROM DBO.PRODUCTMASTER PM
                        INNER JOIN DBO.PRODUCTADDITIONALDOCUMENT PD ON PD.PRODUCTID=PM.PRODUCTID
                        WHERE PM.UOM !='HID' AND PM.ISDELETED = 0 AND LEN(ISNULL(PD.DOCUMENTFILEPATH,''))>0 AND PM.CATID !=-99",
            ["SalesDocument"] = @"SELECT PD.DOCUMENTFILEPATH FROM DBO.PRODUCTMASTER PM
                        INNER JOIN DBO.PRODUCTADDITIONALDOCUMENT PD ON PD.PRODUCTID=PM.PRODUCTID
                        WHERE PM.UOM !='HID' AND PM.ISDELETED = 0 AND LEN(ISNULL(PD.DOCUMENTFILEPATH,''))>0 AND PM.CATID =-99",
            ["BrandStyle"] = "SELECT IMAGEFILEPATH FROM BRANDSTYLEMASTER WHERE [ISDELETED]=0 AND LEN(ISNULL(IMAGEFILEPATH,''))>0",
            ["Category"] = "SELECT IMAGEFILEPATH FROM DBO.CATEGORYMASTER WHERE LEN(ISNULL(IMAGEFILEPATH,''))>0 AND CATEGORYSTATUS=1"
        };

        string fileName;
        using (var conn = new SqlConnection(connStr))
        {
            await conn.OpenAsync();
            foreach (var query in queries)
            {
                using (var cmd = new SqlCommand(query.Value, conn))
                using (var reader = await cmd.ExecuteReaderAsync())
                {
                    while (await reader.ReadAsync())
                    {
                        string url = reader.GetString(0);
                        if (!string.IsNullOrWhiteSpace(url))
                        {
                            try
                            {
                                fileName = Path.GetFileName(url);
                                if (!string.IsNullOrWhiteSpace(fileName))
                                {
                                    if (!fileMap.ContainsKey(query.Key))
                                        fileMap[query.Key] = new List<string>();

                                    if (!fileMap[query.Key].Contains(fileName))
                                        fileMap[query.Key].Add(fileName);
                                }
                                else
                                {
                                    lock (logBuilder)
                                    {
                                        logBuilder.AppendLine($"Invalid URL format: {url}");
                                    }
                                }
                            }
                            catch (Exception ex)
                            {
                                lock (logBuilder)
                                {
                                    logBuilder.AppendLine($"Invalid URL format: {url}");
                                    logBuilder.AppendLine($"Unexpected error during file copy operations: {ex.Message}");
                                }
                                continue;
                            }
                        }
                    }
                }
            }
        }
        return fileMap;
    }

    /// <summary>
    /// Copies files to the SRCZip folder structure based on their content type.
    /// </summary>
    /// <param name="fileMap">Dictionary containing content types and their associated files</param>
    /// <param name="basePath">Base path for file operations</param>
    /// <param name="logBuilder">StringBuilder for logging file copy operations</param>
    private static async Task CopyAndLogFilesAsync(Dictionary<string, List<string>> fileMap, string basePath, StringBuilder logBuilder)
    {
        var fileCopyTasks = new List<Task>();

        var groupedFiles = fileMap
            .SelectMany(entry => entry.Value.Select(file => new
            {
                Path = entry.Key,
                File = file,
            }))
            .GroupBy(x => x.Path)
            .ToList();

        string contentPath = Path.Combine(basePath, "Content");
        string srcZipFolder = Path.Combine(contentPath, "SRCZip");

        if (!Directory.Exists(srcZipFolder))
            Directory.CreateDirectory(srcZipFolder);

        foreach (var group in groupedFiles)
        {
            string activeFolder = Path.Combine(srcZipFolder, group.Key);
            if (Directory.Exists(activeFolder)) Directory.Delete(activeFolder, true);

            Directory.CreateDirectory(activeFolder);

            foreach (var entry in group)
            {
                string file = entry.File;
                string sourceFile = Path.Combine(contentPath, entry.Path, file);
                string destFile = Path.Combine(activeFolder, file);
                if (File.Exists(sourceFile))
                {
                    fileCopyTasks.Add(CopyFileAsync(sourceFile, destFile, file, activeFolder, logBuilder));
                }
                else
                {
                    lock (logBuilder)
                    {
                        logBuilder.AppendLine($"File not found: {sourceFile}");
                    }
                }
            }
        }
        try
        {
            await Task.WhenAll(fileCopyTasks);
            lock (logBuilder)
            {
                logBuilder.AppendLine("Folder SRCZip created successfully.");
            }
        }
        catch (AggregateException aex)
        {
            lock (logBuilder)
            {
                logBuilder.AppendLine("Multiple errors occurred during file copy operations:");
                foreach (var innerException in aex.InnerExceptions)
                {
                    logBuilder.AppendLine($"- {innerException.GetType().Name}: {innerException.Message}");
                }
            }
        }
        catch (Exception ex)
        {
            lock (logBuilder)
            {
                logBuilder.AppendLine($"Unexpected error during file copy operations: {ex.Message}");
            }
        }
    }

    /// <summary>
    /// Asynchronously moves a single file to its destination.
    /// </summary>
    /// <param name="sourceFile">Source file path</param>
    /// <param name="destFile">Destination file path</param>
    /// <param name="fileName">Name of the file being moved</param>
    /// <param name="activeFolder">Destination folder path</param>
    /// <param name="logBuilder">StringBuilder for logging file movement operations</param>
    private static async Task CopyFileAsync(string sourceFile, string destFile, string fileName,
        string activeFolder, StringBuilder logBuilder)
    {
        try
        {
            await Task.Run(() => File.Copy(sourceFile, destFile, true));
            lock (logBuilder)
            {
                logBuilder.AppendLine($"Copied: {fileName} To {activeFolder}");
            }
        }
        catch (AggregateException aex)
        {
            lock (logBuilder)
            {
                logBuilder.AppendLine("Multiple errors occurred during file copy operations:");
                foreach (var innerException in aex.InnerExceptions)
                {
                    logBuilder.AppendLine($"- {innerException.GetType().Name}: {innerException.Message}");
                }
            }
        }
        catch (IOException ioEx)
        {
            lock (logBuilder)
            {
                logBuilder.AppendLine($"IO error moving {fileName}: {ioEx.Message}");
            }
        }
        catch (UnauthorizedAccessException uaEx)
        {
            lock (logBuilder)
            {
                logBuilder.AppendLine($"Access error moving {fileName}: {uaEx.Message}");
            }
        }
        catch (Exception ex)
        {
            lock (logBuilder)
            {
                logBuilder.AppendLine($"Error moving {fileName}: {ex.Message}");
            }
        }
    }

    /// <summary>
    /// Creates a zip archive of the SRCZip folder.
    /// </summary>
    /// <param name="basePath">Base path containing the Content folder</param>
    /// <param name="logBuilder">StringBuilder for logging zip operations</param>
    private static async Task ZipFoldersAsync(string basePath, StringBuilder logBuilder)
    {
        string contentPath = Path.Combine(basePath, "Content");
        string srcZipFolder = Path.Combine(contentPath, "SRCZip");

        // Create SRCZip.zip
        string zipPath = Path.Combine(contentPath, "SRCZip2.zip");
        try
        {
            if (File.Exists(zipPath))
                File.Delete(zipPath);
            ZipFile.CreateFromDirectory(srcZipFolder, zipPath, CompressionLevel.Optimal, false);
            lock (logBuilder)
            {
                logBuilder.AppendLine("SRCZip.zip created successfully.");
            }
        }
        catch (Exception ex)
        {
            lock (logBuilder)
            {
                logBuilder.AppendLine($"Error creating zip: {ex.Message}");
            }
        }
        await Task.FromResult(0);
    }

    /// <summary>
    /// Recursively copies a directory and its contents.
    /// </summary>
    /// <param name="sourceDir">Source directory path</param>
    /// <param name="destDir">Destination directory path</param>
    private static void CopyDirectory(string sourceDir, string destDir)
    {
        Directory.CreateDirectory(destDir);
        foreach (string file in Directory.GetFiles(sourceDir))
        {
            string destFile = Path.Combine(destDir, Path.GetFileName(file));
            File.Copy(file, destFile, true);
        }
        foreach (string dir in Directory.GetDirectories(sourceDir))
        {
            string destSubDir = Path.Combine(destDir, Path.GetFileName(dir));
            CopyDirectory(dir, destSubDir);
        }
    }
}

/// <summary>
/// Utility class for displaying a console-based loading animation.
/// </summary>
public static class Loader
{
    /// <summary>
    /// Starts the loading animation in the console.
    /// Displays a rotating spinner animation to indicate ongoing processing.
    /// </summary>
    public static void Start()
    {
        _cts = new System.Threading.CancellationTokenSource();
        _loaderTask = Task.Run(() =>
        {
            var spinner = new[] { '|', '/', '-', '\\' };
            int idx = 0;
            while (!_cts.Token.IsCancellationRequested)
            {
                Console.Write($"\rProcessing... {spinner[idx++ % spinner.Length]}");
                System.Threading.Thread.Sleep(100);
            }
            Console.Write("\r                     \r"); // Clear the line
        });
    }

    /// <summary>
    /// Stops the loading animation and cleans up resources.
    /// Should be called after the processing is complete.
    /// </summary>
    public static void Stop()
    {
        if (_cts != null)
        {
            _cts.Cancel();
            _loaderTask.Wait();
            _cts.Dispose();
            _cts = null;
        }
    }

    private static System.Threading.CancellationTokenSource _cts;
    private static Task _loaderTask;
}