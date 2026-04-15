// ============================================================================
// Project: Education Centre Management System
// Purpose: Manages users (Teachers, Administrators, Students) with 
//          normalized subject assignment using object-oriented principles
// Date Created: 2025
// ============================================================================
// Entry point for the Education Centre Management System console application
// Layers: Models, DataAccess, Business (Managers), UserInterface
// Database: SQL Server 2022 - EducationCentreDB
// Entry Point: This file (Program.cs)
// ============================================================================

using System;
using EducationCentreSystem.DataAccess;
using EducationCentreSystem.UserInterface;

namespace EducationCentreSystem
{
    // =========================================================================
    // Main Program Entry Point
    // Initializes the system and starts the menu loop with database integration
    // =========================================================================
    internal class Program
    {
        /// <summary>
        /// Main entry point for the application.
        /// Verifies database connection and starts the menu system.
        /// </summary>
        static void Main(string[] args)
        {
            try
            {
                // Verify database connection before starting application
                Console.WriteLine("Connecting to EducationCentreDB...");
                
                if (!DatabaseHelper.TestConnection())
                {
                    Console.ForegroundColor = ConsoleColor.Red;
                    Console.WriteLine("\n? ERROR: Could not connect to the database.");
                    Console.WriteLine("Please ensure SQL Server is running and the connection string is correct.");
                    Console.ResetColor();
                    Console.WriteLine("\nPress any key to exit...");
                    Console.ReadKey();
                    return;
                }

                Console.WriteLine("? Database connection successful!\n");

                // Create and run the menu system
                // MenuSystem handles all user interaction and business logic coordination
                MenuSystem menu = new MenuSystem();
                menu.Run();
            }
            catch (Exception ex)
            {
                // Display critical errors to user
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine($"\n? Critical Error: {ex.Message}");
                Console.WriteLine($"\nDetails: {ex}");
                Console.ResetColor();
                
                Console.WriteLine("\nPress any key to exit...");
                Console.ReadKey();
            }
        }
    }
}
