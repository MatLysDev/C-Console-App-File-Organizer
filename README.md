## Simple Console File Organizer ##

A C# console application that organizes files in a folder based on their extensions. Users can customize file type mappings, preview folder structures before organizing, and handle duplicate files interactively.

## Features ##
- Organize files into folders based on extension for example (.jpg → Images).

- Preview the folder structure before moving any files.

- Customizable file extension-to-folder mappings via configuration.

- Handles duplicate files with options to skip, overwrite, skip all, or overwrite all.

- Automatically creates missing folders.

- Logs operations and errors with timestamps.

## Installation ##

1. Clone or download this repository.

2. Open the project in Visual Studio or your preferred C# IDE.

3. Build the project (requires .NET 8 sdk or later).

## Usage ##

The organizer sorts files directly inside the selected folder. Files in subfolders stay where they are (for now).

1. Run the application:

dotnet run


2. You will see the main menu:

 1. Organize a folder
 2. Preview folder structure
 3. Edit config
 4. Exit


3. Choose an option:

 - Organize a folder: Moves files into folders based on their extension.

 - Preview folder structure: Shows how files will be organized without moving them.

 - Edit config: Modify, add, or remove file type mappings.

 - Exit: Quit the application.

4. Follow the prompts for input and confirm your folder selections.

## Example run

The organizer sorted 66 files into seven folders based on their extensions
and saved a timestamped log in the output folder.

<img width="445" height="292" alt="fileorg" src="https://github.com/user-attachments/assets/8be64aa9-5f2d-405f-8683-7a888e0250a5" />

<img width="740" height="484" alt="orgfold" src="https://github.com/user-attachments/assets/2fa05817-ca6c-400c-81b3-8d048467f0fd" />

## Configuration ##

The application uses a extensions.json file to map file extensions to folders. Example:

{
  ".jpg": "Images",
  ".png": "Images",
  ".mp3": "Music",
  ".mp4": "Videos",
  ".txt": "Documents"
}


- You can edit this file directly or use the Edit config option in the application.

## File Structure ##

- Program.cs – Entry point, displays menu, handles user input.

- FileOrganizer.cs – Handles folder organization and preview logic.

- ConfigManager.cs – Manages the JSON config file for extension mappings.

- Helpers.cs – Contains utility methods for file moving, logging, and previewing.

## Logging ##

-Logs are created in the output folder with timestamps:

 -file_organizer_log_YYYY-MM-DD_HH-MM-SS.txt – Tracks moved or overwritten files.

 -file_organizer_errors_YYYY-MM-DD_HH-MM-SS.txt – Records any errors during file operations.

## Future Improvements ##

- Add a GUI for easier interaction.

- Support undo function.

- Add filters for specific file types or size ranges.

## License ##

MIT License – free to use and modify.
