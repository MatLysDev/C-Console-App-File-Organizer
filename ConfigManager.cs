using System;
using System.IO;
using System.Collections.Generic;
using System.Text.Json;
// ConfigManager.cs

// Manages file extension to folder mappings for the File Organizer.
// Responsibilities:
// - Load existing config from extensions.json or create a default one
// - Save current mappings to JSON
// - Provide interactive editor to add, modify, or remove mappings
// - Expose the mapping dictionary for use by other classes (like FileOrganizer)


class ConfigManager
{
    // Stores extension folder name mappings
    public Dictionary<string, string> ExtensionMap { get; private set; }
        = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);

    // Path to config JSON file
    private string ConfigPath => Path.Combine(Directory.GetCurrentDirectory(), "extensions.json");

    // Constructor: load or create default config
    public ConfigManager()
    {
        LoadOrCreateConfig();
    }

    // Load existing config or create default one if missing
    private void LoadOrCreateConfig()
    {
        if (!File.Exists(ConfigPath))
        {
            // Default mappings
            ExtensionMap = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase)
            {
                { ".jpg", "Images" },
                { ".jpeg", "Images" },
                { ".png", "Images" },
                { ".gif", "GIFs" },
                { ".mp3", "Music" },
                { ".wav", "Music" },
                { ".mov", "Videos" },
                { ".mp4", "Videos" },
                { ".mkv", "Videos" },
                { ".txt", "Documents" },
                { ".pdf", "Documents" },
                { ".doc", "Documents" },
                { ".docx", "Documents" },
                { ".obj", "Models" },
                { ".fbx", "Models" }
            };
            SaveConfig(); // Save default config
        }
        else
        {
            try
            {
                // Load existing config from JSON
                ExtensionMap = JsonSerializer.Deserialize<Dictionary<string, string>>(File.ReadAllText(ConfigPath))
                               ?? new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error loading config: {ex.Message}");
                ExtensionMap = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);
            }
        }
    }

    // Save current mappings to JSON
    public void SaveConfig()
    {
        try
        {
            File.WriteAllText(ConfigPath, JsonSerializer.Serialize(ExtensionMap, new JsonSerializerOptions { WriteIndented = true }));
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error saving config: {ex.Message}");
        }
    }

    // Interactive editor for adding/modifying/removing mappings
    public void EditConfig()
    {
        Console.WriteLine("--- Edit Config ---");
        PrintMappings(); // Show current mappings

        Console.WriteLine("Commands:");
        Console.WriteLine("add .ext Category      - Add a new mapping");
        Console.WriteLine("modify .ext Category   - Modify existing mapping");
        Console.WriteLine("remove .ext            - Remove a mapping");
        Console.WriteLine("exit                   - Quit editor");

        while (true)
        {
            Console.Write("> ");
            string? input = Console.ReadLine()?.Trim();
            var parts = input != null ? input.Split(' ', 3) : Array.Empty<string>();

            if (parts.Length == 0) continue;

            string command = parts[0].ToLower();
            if (command == "exit") break;

            if (parts.Length < 2)
            {
                Console.WriteLine("Invalid input. Enter a command followed by extension and category.");
                continue;
            }

            string key = parts[1];

            // Validate extension
            if (!key.StartsWith("."))
            {
                Console.WriteLine("Extension must start with a dot, e.g. .mp3");
                continue;
            }

            // Handle add/modify commands
            if (command == "add" || command == "modify")
            {
                if (parts.Length < 3 || string.IsNullOrWhiteSpace(parts[2]))
                {
                    Console.WriteLine("Folder name cannot be empty. Use format 'add/modify .ext Category'");
                    continue;
                }

                string value = parts[2].Trim();

                // Validate folder name
                if (value.IndexOfAny(Path.GetInvalidFileNameChars()) >= 0)
                {
                    Console.WriteLine("Folder name contains invalid characters.");
                    continue;
                }

                if (command == "add")
                {
                    if (ExtensionMap.ContainsKey(key))
                    {
                        Console.WriteLine($"{key} already exists. Use modify to change it.");
                        continue;
                    }
                    ExtensionMap[key] = value;
                    Console.WriteLine($"Added {key} => {value}");
                }
                else // modify
                {
                    if (!ExtensionMap.ContainsKey(key))
                    {
                        Console.WriteLine($"{key} does not exist. Use 'add' to create it.");
                        continue;
                    }
                    ExtensionMap[key] = value;
                    Console.WriteLine($"Modified {key} => {value}");
                }

                SaveConfig();
            }
            else if (command == "remove")
            {
                if (ExtensionMap.Remove(key))
                {
                    Console.WriteLine($"Removed {key}");
                    SaveConfig();
                }
                else
                {
                    Console.WriteLine($"{key} not found.");
                }
            }
            else
            {
                Console.WriteLine("Unknown command. Use add, modify, remove, or exit.");
            }

            PrintMappings(); // Show updated mappings
        }
    }

    // Prints current extension folder mappings
    void PrintMappings()
    {
        Console.WriteLine("\nCurrent mappings:");
        foreach (var kvp in ExtensionMap)
            Console.WriteLine($"{kvp.Key} => {kvp.Value}");
        Console.WriteLine();
    }
}
