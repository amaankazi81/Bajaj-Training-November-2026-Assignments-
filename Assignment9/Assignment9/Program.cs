namespace Assignment9;

using System;
using System.IO;

class Program
{
    // Recursive method to scan directories
    static void DisplayImages(string directoryPath)
    {
        try
        {
            Console.WriteLine("\nDirectory: " + directoryPath);

            // Get all files in the current directory
            string[] files = Directory.GetFiles(directoryPath);

            // Display only JPG, JPEG and PNG files
            foreach (string file in files)
            {
                string extension = Path.GetExtension(file);

                if (extension.Equals(".jpg", StringComparison.OrdinalIgnoreCase) ||
                    extension.Equals(".jpeg", StringComparison.OrdinalIgnoreCase) ||
                    extension.Equals(".png", StringComparison.OrdinalIgnoreCase))
                {
                    Console.WriteLine("Image Found: " + file);
                }
            }

            // Get all subdirectories
            string[] subDirectories = Directory.GetDirectories(directoryPath);

            // Recursively scan each subdirectory
            foreach (string subDirectory in subDirectories)
            {
                DisplayImages(subDirectory);
            }
        }
        catch (UnauthorizedAccessException)
        {
            Console.WriteLine("Access Denied: " + directoryPath);
        }
        catch (IOException ex)
        {
            Console.WriteLine("Unable to access directory: " + directoryPath);
            Console.WriteLine(ex.Message);
        }
    }

    static void Main(string[] args)
    {
        Console.WriteLine("==================================");
        Console.WriteLine("       DRIVE IMAGE SCANNER");
        Console.WriteLine("==================================");

        // Get all available drives
        DriveInfo[] drives = DriveInfo.GetDrives();

        // Iterate through each drive
        foreach (DriveInfo drive in drives)
        {
            Console.WriteLine("\nDrive: " + drive.Name);

            try
            {
                // Check if drive is ready
                if (drive.IsReady)
                {
                    // Start scanning from root directory
                    DisplayImages(drive.RootDirectory.FullName);
                }
                else
                {
                    Console.WriteLine("Drive is not ready.");
                }
            }
            catch (UnauthorizedAccessException)
            {
                Console.WriteLine("Access denied to drive: " + drive.Name);
            }
            catch (IOException ex)
            {
                Console.WriteLine("Drive Error: " + ex.Message);
            }
        }

        Console.WriteLine("\n==================================");
        Console.WriteLine("       SCANNING COMPLETED");
        Console.WriteLine("==================================");

        Console.WriteLine("\nPress any key to exit...");
        Console.ReadKey();
    }
}
