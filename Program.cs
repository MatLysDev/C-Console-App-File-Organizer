using System;

// Program.cs
//
// Main entry point of the File Organizer application.
// Responsibilities:
// - Display menu to the user
// - Call FileOrganizer methods to organize or preview folders
// - Allow editing the file extension configuration
// - Handle user input and exit logic

class Program
{
    static void Main(string[] args)
    {
        Console.WriteLine("____File Organizer____");

        // Load configuration and create the file organizer
        var configManager = new ConfigManager();
        var fileOrganizer = new FileOrganizer(configManager.ExtensionMap);

        while (true)
        {
            // Display menu options
            Console.WriteLine("\n--- File Organizer Menu ---");
            Console.WriteLine("1. Organize a folder");
            Console.WriteLine("2. Preview folder structure");
            Console.WriteLine("3. Edit config");
            Console.WriteLine("4. Exit");
            Console.Write("Choose an option: ");

            string? choice = Console.ReadLine()?.Trim();

            switch (choice)
            {
                case "1":
                    // Organize files in a folder
                    fileOrganizer.OrganizeFolder();
                    break;
                case "2":
                    // Preview what the folder structure would look like
                    fileOrganizer.PreviewFolder();
                    break;
                case "3":
                    // Edit or update file extension-to-folder mappings
                    configManager.EditConfig();
                    break;
                case "4":
                    // Exit the program
                    Console.WriteLine("Exiting program...");
                    return;
                default:
                    // Invalid input
                    Console.WriteLine("Invalid choice, try again.");
                    break;
            }
        }
    }
}
