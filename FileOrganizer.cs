using System;
using System.Collections.Generic;

// FileOrganizer.cs
//
// Organizes files in a folder based on extension mappings.
// Responsibilities:
// - Prompt user for input and output folders
// - calls helper to move files
class FileOrganizer
{
    private readonly Dictionary<string, string> extensionMap;

    public FileOrganizer(Dictionary<string, string> extensionMap)
    {
        this.extensionMap = extensionMap;
    }

    // Organizes files by moving them into categorized folders.
    public void OrganizeFolder()
    {
        string? inputDir = Helpers.GetFolder("Enter the path of the folder you want to organize: ");
        if (inputDir == null) return;

        string? outputDir = Helpers.GetFolder("Enter the path of the folder you want to organize to: ");
        if (outputDir == null) return;

        Helpers.MoveFiles(inputDir, outputDir, extensionMap);
    }

    // Shows a preview of how files would be organized.
    public void PreviewFolder()
    {
        string? inputDir = Helpers.GetFolder("Enter the path of the folder you want to organize: ");
        if (inputDir == null) return;

        string? outputDir = Helpers.GetFolder("Enter the path of the folder you want to organize to: ");
        if (outputDir == null) return;

        Helpers.PrintOrganizationPreview(inputDir, outputDir, extensionMap);
    }
}
