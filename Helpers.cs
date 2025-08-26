using System;
using System.IO;
using System.Collections.Generic;

// Helpers.cs
//
// Provides static utility methods for File Organizer.
// Responsibilities:
// - Get validated folder paths from the user
// - Move files, handle duplicates, and log operations
// - Preview how files will be organized

static class Helpers
{
    // Nullable return type
    public static string? GetFolder(string prompt)
    {
        while (true)
        {
            Console.Write(prompt + " (or type 'exit' to cancel): ");
            string? input = Console.ReadLine()?.Trim();

            if (string.Equals(input, "exit", StringComparison.OrdinalIgnoreCase))
                return null;

            if (!string.IsNullOrWhiteSpace(input) && Directory.Exists(input))
            {
                Console.WriteLine($"You selected: {input}");
                Console.Write("Is this correct? (y/n): ");
                string? confirm = Console.ReadLine()?.Trim().ToLower();
                if (confirm == "y") return input;
                Console.WriteLine("Let's try again.\n");
            }
            else
            {
                Console.WriteLine("Invalid folder path. Please try again.\n");
            }
        }
    }

    public static void MoveFiles(string inputDir, string outputDir, Dictionary<string, string> extensionMap)
    {

        //Validate the folder input makes sure source and destination exists
        if (!Directory.Exists(inputDir))
        {
            Console.WriteLine("Input folder does not exist.");
            return;
        }

        if (!Directory.Exists(outputDir))
            Directory.CreateDirectory(outputDir);

        try
        {
            string[] files = Directory.GetFiles(inputDir);
            var folderCounts = new Dictionary<string, int>(StringComparer.OrdinalIgnoreCase);
            var skippedFiles = new List<string>();
            var duplicateFiles = new List<(string source, string target)>();

            string timestamp = DateTime.Now.ToString("dd-MM-yyyy_HH-mm-ss");
            string logFile = Path.Combine(outputDir, $"file_organizer_log_{timestamp}.txt");
            string errorLogFile = Path.Combine(outputDir, $"file_organizer_errors_{timestamp}.txt");

            File.AppendAllText(logFile, $"--- Operation started at {timestamp} ---\n");

            // First pass
            foreach (string file in files)
            {
                string ext = Path.GetExtension(file).ToLower();
                string folderName = extensionMap.ContainsKey(ext) ? extensionMap[ext] : "Other";
                string targetFolder = Path.Combine(outputDir, folderName);
                Directory.CreateDirectory(targetFolder);
                string targetPath = Path.Combine(targetFolder, Path.GetFileName(file));

                if (File.Exists(targetPath))
                {
                    duplicateFiles.Add((file, targetPath));
                    continue;
                }

                try
                {
                    MoveAndCount(file, targetPath, folderName, false, folderCounts, logFile);
                }
                catch (IOException ex)
                {
                    Console.WriteLine($"Skipped: {Path.GetFileName(file)} (error: {ex.Message})");
                    File.AppendAllText(logFile, $"Skipped: {Path.GetFileName(file)} (error: {ex.Message})\n");
                    File.AppendAllText(errorLogFile, $"{DateTime.Now:HH:mm:ss} - Error moving {file}: {ex.Message}\n");
                    skippedFiles.Add(file);
                }
            }

            // Duplicate handling
            bool skipAll = false, overwriteAll = false;

            for (int i = 0; i < duplicateFiles.Count; i++)
            {
                var (source, target) = duplicateFiles[i];
                string folderName = Path.GetFileName(Path.GetDirectoryName(target)) ?? "Other"; // null-safe
                string fileName = Path.GetFileName(source);
                bool resolved = false;

                while (!resolved)
                {
                    Console.WriteLine($"\nDuplicate {i + 1} of {duplicateFiles.Count}: {fileName} in folder {folderName}");
                    if (skipAll)
                    {
                        skippedFiles.Add(source);
                        File.AppendAllText(logFile, $"Skipped: {fileName} (duplicate)\n");
                        resolved = true;
                        continue;
                    }
                    if (overwriteAll)
                    {
                        try { MoveAndCount(source, target, folderName, true, folderCounts, logFile); }
                        catch { skippedFiles.Add(source); }
                        resolved = true;
                        continue;
                    }

                    Console.WriteLine("Options: [O]Overwrite, [S]Skip, [OA]Overwrite All, [SA]Skip All");
                    string choice = Console.ReadLine()?.Trim().ToUpper() ?? "";

                    switch (choice)
                    {
                        case "O":
                            try { MoveAndCount(source, target, folderName, true, folderCounts, logFile); } catch { skippedFiles.Add(source); }
                            resolved = true; break;
                        case "S":
                            skippedFiles.Add(source);
                            File.AppendAllText(logFile, $"Skipped: {fileName} (duplicate)\n");
                            resolved = true; break;
                        case "OA":
                            overwriteAll = true;
                            try { MoveAndCount(source, target, folderName, true, folderCounts, logFile); } catch { skippedFiles.Add(source); }
                            resolved = true; break;
                        case "SA":
                            skipAll = true;
                            skippedFiles.Add(source);
                            File.AppendAllText(logFile, $"Skipped: {fileName} (duplicate)\n");
                            resolved = true; break;
                        default:
                            Console.WriteLine("Invalid input. Please enter O, S, OA, or SA."); break;
                    }
                }
            }

            // Summary
            Console.WriteLine("\nSummary:");
            foreach (var kvp in folderCounts)
                Console.WriteLine($"{kvp.Key}: {kvp.Value} files moved");

            if (skippedFiles.Count > 0)
            {
                Console.WriteLine("\nSkipped/Duplicate files:");
                foreach (var file in skippedFiles)
                    Console.WriteLine("   " + Path.GetFileName(file));
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error accessing files: {ex.Message}");
        }
    }

    public static void MoveAndCount(string source, string target, string folderName, bool overwrite, Dictionary<string, int> folderCounts, string logFile)
    {
        string fileName = Path.GetFileName(source);
        File.Move(source, target, overwrite);
        Console.WriteLine($"{(overwrite ? "Overwritten" : "Moved")}: {fileName} → {folderName}");
        File.AppendAllText(logFile, $"{(overwrite ? "Overwritten" : "Moved")}: {fileName} → {folderName}\n");

        if (!folderCounts.ContainsKey(folderName))
            folderCounts[folderName] = 0;
        folderCounts[folderName]++;
    }
    // Test preview
    public static void PrintOrganizationPreview(string inputDir, string outputDir, Dictionary<string, string> extensionMap)
    {
        if (!Directory.Exists(inputDir))
        {
            Console.WriteLine("Input folder does not exist.");
            return;
        }

        if (!Directory.Exists(outputDir))
            Directory.CreateDirectory(outputDir);

        try
        {
            string[] files = Directory.GetFiles(inputDir);
            var folderGroups = new Dictionary<string, List<string>>(StringComparer.OrdinalIgnoreCase);

            foreach (string file in files)
            {
                string ext = Path.GetExtension(file).ToLower();
                string folderName = extensionMap.ContainsKey(ext) ? extensionMap[ext] : "Other";

                if (!folderGroups.ContainsKey(folderName))
                    folderGroups[folderName] = new List<string>();

                folderGroups[folderName].Add(Path.GetFileName(file));
            }

            Console.WriteLine("Preview of folder structure:\n");
            foreach (var kvp in folderGroups)
            {
                Console.WriteLine(kvp.Key);
                foreach (var filename in kvp.Value)
                    Console.WriteLine("   " + filename);
                Console.WriteLine();
            }

            Console.WriteLine("Summary:");
            foreach (var kvp in folderGroups)
                Console.WriteLine($"{kvp.Key}: {kvp.Value.Count} files");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error accessing files: {ex.Message}");
        }
    }
}
