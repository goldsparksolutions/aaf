using System;
using System.IO;
using AAF.Core;

namespace AAF.Examples
{
    /// <summary>
    /// Example demonstrating basic AAF file operations in C#
    /// Equivalent to ComModAAF.cpp from the original C++ examples
    /// </summary>
    class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("AAF SDK C# Examples");
            Console.WriteLine("===================");
            Console.WriteLine();

            try
            {
                // Example 1: Create a new AAF file
                CreateAAFFileExample();
                
                // Example 2: Read an AAF file
                ReadAAFFileExample();
                
                // Example 3: SDK Version information
                ShowSDKVersion();

                Console.WriteLine();
                Console.WriteLine("All examples completed successfully!");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error: {ex.Message}");
                Environment.Exit(1);
            }

            Console.WriteLine("Press any key to exit...");
            Console.ReadKey();
        }

        static void CreateAAFFileExample()
        {
            Console.WriteLine("Example 1: Creating a new AAF file");
            Console.WriteLine("-----------------------------------");

            string fileName = Path.Combine(Path.GetTempPath(), "example.aaf");
            
            try
            {
                // Create a new AAF file
                var result = AAFFactory.OpenNewModify(fileName, AAFFileKind.Aaf4KBinary, out var file);
                if (result != AAFResult.Success)
                {
                    throw new AAFException(result, "Failed to create AAF file");
                }

                using (file)
                {
                    Console.WriteLine($"Created AAF file: {fileName}");
                    Console.WriteLine($"File is readable: {file.IsReadable}");
                    Console.WriteLine($"File is writable: {file.IsWritable}");

                    // Get the header
                    result = file.GetHeader(out var header);
                    if (result == AAFResult.Success)
                    {
                        Console.WriteLine("Got file header successfully");

                        // Create a new mob
                        result = AAFFactory.CreateMob(out var mob);
                        if (result == AAFResult.Success)
                        {
                            // Set mob properties
                            mob.SetName("Example Mob C#");
                            mob.SetCreationTime(DateTime.UtcNow);

                            // Add mob to header
                            result = header.AddMob(mob);
                            if (result == AAFResult.Success)
                            {
                                Console.WriteLine("Added mob to header");
                                
                                // Get mob count
                                result = header.CountMobs(out var count);
                                if (result == AAFResult.Success)
                                {
                                    Console.WriteLine($"Total mobs in file: {count}");
                                }
                            }
                        }

                        // Get identification info
                        result = header.GetLastIdentification(out var identification);
                        if (result == AAFResult.Success)
                        {
                            identification.GetCompanyName(out var company);
                            identification.GetProductName(out var product);
                            identification.GetProductVersionString(out var version);
                            
                            Console.WriteLine($"Company: {company}");
                            Console.WriteLine($"Product: {product}");
                            Console.WriteLine($"Version: {version}");
                        }
                    }

                    // Save the file
                    result = file.Save();
                    if (result == AAFResult.Success)
                    {
                        Console.WriteLine("File saved successfully");
                    }
                    else
                    {
                        Console.WriteLine($"Failed to save file: {result}");
                    }
                }

                Console.WriteLine();
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error in CreateAAFFileExample: {ex.Message}");
                throw;
            }
        }

        static void ReadAAFFileExample()
        {
            Console.WriteLine("Example 2: Reading an AAF file");
            Console.WriteLine("------------------------------");

            string fileName = Path.Combine(Path.GetTempPath(), "example.aaf");

            try
            {
                if (!File.Exists(fileName))
                {
                    Console.WriteLine($"File does not exist: {fileName}");
                    return;
                }

                // Open existing file for reading
                var result = AAFFactory.OpenExistingRead(fileName, out var file);
                if (result != AAFResult.Success)
                {
                    throw new AAFException(result, "Failed to open AAF file for reading");
                }

                using (file)
                {
                    Console.WriteLine($"Opened AAF file: {fileName}");
                    Console.WriteLine($"File name: {file.FileName}");

                    // Get file revision info
                    result = file.GetRevision(out var fileKind, out var lastModified);
                    if (result == AAFResult.Success)
                    {
                        Console.WriteLine($"File kind: {fileKind}");
                        Console.WriteLine($"Last modified: {lastModified}");
                    }

                    // Get header and enumerate mobs
                    result = file.GetHeader(out var header);
                    if (result == AAFResult.Success)
                    {
                        result = header.CountMobs(out var mobCount);
                        if (result == AAFResult.Success)
                        {
                            Console.WriteLine($"Number of mobs: {mobCount}");
                        }

                        if (mobCount > 0)
                        {
                            result = header.GetMobs(out var mobEnum);
                            if (result == AAFResult.Success)
                            {
                                Console.WriteLine("Mobs in file:");
                                while (mobEnum.NextOne(out var mob) == AAFResult.Success)
                                {
                                    if (mob.GetName(out var name) == AAFResult.Success)
                                    {
                                        Console.WriteLine($"  - {name}");
                                    }
                                    
                                    if (mob.GetMobID(out var mobID) == AAFResult.Success)
                                    {
                                        Console.WriteLine($"    ID: {mobID.Material}");
                                    }
                                    
                                    if (mob.GetCreationTime(out var creationTime) == AAFResult.Success)
                                    {
                                        Console.WriteLine($"    Created: {creationTime}");
                                    }
                                }
                            }
                        }
                    }
                }

                Console.WriteLine();
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error in ReadAAFFileExample: {ex.Message}");
                throw;
            }
        }

        static void ShowSDKVersion()
        {
            Console.WriteLine("Example 3: SDK Version Information");
            Console.WriteLine("----------------------------------");

            var result = AAFFactory.GetSDKVersionString(out var versionString);
            if (result == AAFResult.Success)
            {
                Console.WriteLine($"SDK Version: {versionString}");
            }

            result = AAFFactory.GetSDKVersion(out var version);
            if (result == AAFResult.Success)
            {
                Console.WriteLine($"Version details: {version}");
            }

            Console.WriteLine($"Runtime: {Environment.Version}");
            Console.WriteLine($"Platform: {Environment.OSVersion}");
            Console.WriteLine();
        }
    }
}