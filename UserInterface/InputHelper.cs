using System;
using System.Collections.Generic;
using System.Linq;
using EducationCentreSystem.Models;
using EducationCentreSystem.Business;

namespace EducationCentreSystem.UserInterface
{
    /// <summary>
    /// InputHelper - Handles all user input prompts and validation.
    /// Includes subject selection menu with case-insensitive handling.
    /// Single Responsibility: User input collection and prompting.
    /// </summary>
    public static class InputHelper
    {
        // =====================================================================
        // Main Input Methods - Get User Input with Validation
        // =====================================================================

        /// <summary>
        /// Prompts for and validates a menu choice.
        /// </summary>
        /// <param name="minOption">Minimum valid option</param>
        /// <param name="maxOption">Maximum valid option</param>
        /// <returns>Valid menu option</returns>
        public static string GetMenuChoice(int minOption, int maxOption)
        {
            while (true)
            {
                Console.Write("\n  Enter your choice: ");
                string input = Console.ReadLine()?.Trim() ?? "";

                if (int.TryParse(input, out int choice) && choice >= minOption && choice <= maxOption)
                    return input;

                UIDisplay.DisplayError($"Invalid choice. Please enter a number between {minOption} and {maxOption}.");
            }
        }

        /// <summary>
        /// Prompts for and validates a person name.
        /// </summary>
        public static string GetPersonName()
        {
            while (true)
            {
                Console.Write("  Enter name: ");
                string input = Console.ReadLine()?.Trim() ?? "";

                var result = ValidationHelper.ValidateName(input);
                if (result.IsValid)
                    return input;

                UIDisplay.DisplayError(result.ErrorMessage);
            }
        }

        /// <summary>
        /// Prompts for and validates an email address with optional uniqueness check.
        /// FAIL FAST: Checks both format AND uniqueness immediately before returning.
        /// </summary>
        /// <param name="personManager">Optional: PersonManager to check email uniqueness. If null, skips uniqueness check</param>
        /// <param name="excludePersonId">Optional: PersonID to exclude from uniqueness check (for edits)</param>
        public static string GetEmail(PersonManager personManager = null, int excludePersonId = -1)
        {
            while (true)
            {
                Console.Write("  Enter email: ");
                string input = Console.ReadLine()?.Trim() ?? "";

                // Format validation first
                var result = ValidationHelper.ValidateEmail(input);
                if (!result.IsValid)
                {
                    UIDisplay.DisplayError(result.ErrorMessage);
                    continue;
                }

                // Uniqueness validation (fail fast if duplicate)
                if (personManager != null)
                {
                    if (personManager.IsEmailInUse(input, excludePersonId))
                    {
                        UIDisplay.DisplayError("This email is already in use.");
                        continue; // Reprompt immediately
                    }
                }

                return input;
            }
        }

        /// <summary>
        /// Prompts for and validates a telephone number.
        /// </summary>
        public static string GetTelephone()
        {
            while (true)
            {
                Console.Write("  Enter telephone: ");
                string input = Console.ReadLine()?.Trim() ?? "";

                var result = ValidationHelper.ValidateTelephone(input);
                if (result.IsValid)
                    return input;

                UIDisplay.DisplayError(result.ErrorMessage);
            }
        }

        /// <summary>
        /// Prompts for and validates a salary amount.
        /// </summary>
        public static decimal GetSalary()
        {
            while (true)
            {
                Console.Write("  Enter salary: ");
                string input = Console.ReadLine()?.Trim() ?? "";

                if (decimal.TryParse(input, out decimal salary))
                {
                    var result = ValidationHelper.ValidateSalary(salary);
                    if (result.IsValid)
                        return salary;

                    UIDisplay.DisplayError(result.ErrorMessage);
                }
                else
                {
                    UIDisplay.DisplayError("Invalid number format.");
                }
            }
        }

        /// <summary>
        /// Prompts for and validates employment type (Full-time or Part-time).
        /// </summary>
        public static string GetEmploymentType()
        {
            while (true)
            {
                Console.WriteLine("  Employment Type:");
                Console.WriteLine("    1. Full-time");
                Console.WriteLine("    2. Part-time");
                Console.Write("  Select: ");

                string input = Console.ReadLine()?.Trim() ?? "";

                if (input == "1")
                    return "Full-time";
                if (input == "2")
                    return "Part-time";

                UIDisplay.DisplayError("Invalid choice. Please select 1 or 2.");
            }
        }

        /// <summary>
        /// Prompts for and validates working hours (0 < hours <= 40).
        /// </summary>
        public static decimal GetWorkingHours()
        {
            while (true)
            {
                Console.Write("  Enter working hours (0-40): ");
                string input = Console.ReadLine()?.Trim() ?? "";

                if (decimal.TryParse(input, out decimal hours))
                {
                    var result = ValidationHelper.ValidateWorkingHours(hours);
                    if (result.IsValid)
                        return hours;

                    UIDisplay.DisplayError(result.ErrorMessage);
                }
                else
                {
                    UIDisplay.DisplayError("Invalid number format.");
                }
            }
        }

        /// <summary>
        /// Prompts user to select a role (Teacher, Admin, or Student).
        /// </summary>
        public static string GetRoleSelection()
        {
            Console.WriteLine("\n  Select role:");
            Console.WriteLine("    1. Teacher");
            Console.WriteLine("    2. Administrator");
            Console.WriteLine("    3. Student");
            Console.Write("  Enter choice: ");

            string input = Console.ReadLine()?.Trim() ?? "";

            switch (input)
            {
                case "1": return "Teacher";
                case "2": return "Admin";
                case "3": return "Student";
                default:
                    UIDisplay.DisplayError("Invalid role selection.");
                    return GetRoleSelection();
            }
        }

        /// <summary>
        /// Prompts for yes/no confirmation.
        /// </summary>
        /// <param name="prompt">Confirmation message</param>
        /// <returns>True if user confirms (Y), false if user declines (N)</returns>
        public static bool GetConfirmation(string prompt)
        {
            while (true)
            {
                Console.Write($"\n  {prompt} (Y/N): ");
                string input = Console.ReadLine()?.Trim().ToUpper() ?? "";

                if (input == "Y")
                    return true;
                if (input == "N")
                    return false;

                UIDisplay.DisplayError("Please enter Y or N.");
            }
        }

        /// <summary>
        /// Prompts user to select a person by ID from a list.
        /// </summary>
        public static int SelectPersonById(List<Person> people)
        {
            if (people == null || people.Count == 0)
            {
                UIDisplay.DisplayError("No people available to select.");
                return -1;
            }

            UIDisplay.DisplayPeopleTable(people);

            while (true)
            {
                Console.Write("\n  Enter person ID: ");
                string input = Console.ReadLine()?.Trim() ?? "";

                if (int.TryParse(input, out int personId))
                {
                    if (people.Any(p => p.PersonID == personId))
                        return personId;

                    UIDisplay.DisplayError("Invalid person ID.");
                }
                else
                {
                    UIDisplay.DisplayError("Invalid number format.");
                }
            }
        }

        /// <summary>
        /// Prompts user to select a subject by ID from a list.
        /// </summary>
        public static int SelectSubjectById(List<Subject> subjects)
        {
            if (subjects == null || subjects.Count == 0)
            {
                UIDisplay.DisplayError("No subjects available to select.");
                return -1;
            }

            UIDisplay.DisplaySubjectsTable(subjects);

            while (true)
            {
                Console.Write("\n  Enter subject ID: ");
                string input = Console.ReadLine()?.Trim() ?? "";

                if (int.TryParse(input, out int subjectId))
                {
                    if (subjects.Any(s => s.SubjectID == subjectId))
                        return subjectId;

                    UIDisplay.DisplayError("Invalid subject ID.");
                }
                else
                {
                    UIDisplay.DisplayError("Invalid number format.");
                }
            }
        }

        // =====================================================================
        // Subject Selection Menu - Interactive Subject Chooser
        // =====================================================================

        /// <summary>
        /// Interactive menu for selecting multiple subjects.
        /// User can select existing subjects or add new ones.
        /// Handles case-insensitive subject matching.
        /// Used when adding Teachers/Students with subjects.
        /// Fails fast when subject limit is reached (before user enters all data).
        /// When limit is reached, ONLY allows 'D' (Done) option - hides 'N' and number options.
        /// </summary>
        /// <param name="minimumRequired">Minimum number of subjects required</param>
        /// <param name="maxSubjects">Maximum number of subjects allowed (Teachers: 2, Students: 3)</param>
        /// <returns>List of selected subject names</returns>
        public static List<string> SelectSubjectsInteractive(int minimumRequired = 1, int maxSubjects = int.MaxValue)
        {
            SubjectManager subjectMgr = new SubjectManager();
            List<string> selectedSubjects = new List<string>();

            Console.WriteLine("\n  === SUBJECT SELECTION ===");
            Console.WriteLine($"  (Select at least {minimumRequired} subject(s), maximum {maxSubjects} subject(s))");

            while (true)
            {
                Console.WriteLine();
                DisplaySeparator("=");

                // Display existing subjects from database
                List<Subject> allSubjects = subjectMgr.GetAllSubjects();
                if (allSubjects.Count > 0)
                {
                    Console.WriteLine("  Available Subjects:");
                    var formattedSubjects = subjectMgr.FormatSubjectListWithIds(allSubjects);
                    foreach (var subject in formattedSubjects)
                    {
                        // Mark selected subjects with checkmark
                        bool isSelected = selectedSubjects.Any(s => 
                            string.Equals(s, subject.Split('.')[1].Trim(), StringComparison.OrdinalIgnoreCase));
                        string marker = isSelected ? " ?" : "";
                        Console.WriteLine($"    {subject}{marker}");
                    }
                }
                else
                {
                    Console.WriteLine("  (No subjects available yet)");
                }

                // Display selected subjects so far
                Console.WriteLine();
                if (selectedSubjects.Count > 0)
                {
                    Console.WriteLine($"  Selected ({selectedSubjects.Count}/{maxSubjects}):");
                    foreach (var subject in selectedSubjects)
                    {
                        Console.WriteLine($"    • {subject}");
                    }
                }
                else
                {
                    Console.WriteLine($"  Selected (0/{maxSubjects})");
                }

                // Check if limit reached
                bool isAtLimit = selectedSubjects.Count >= maxSubjects;

                Console.WriteLine();
                Console.WriteLine("  Options:");
                
                // Only show number and 'N' options if not at limit
                if (!isAtLimit)
                {
                    Console.WriteLine("    [Number]  - Select subject by number");
                    Console.WriteLine("    N         - Add new subject");
                }
                else
                {
                    // At limit: show limited message instead
                    Console.WriteLine($"    (Subject limit reached: {selectedSubjects.Count}/{maxSubjects})");
                }
                
                Console.WriteLine("    D         - Done selecting");
                if (selectedSubjects.Count >= minimumRequired)
                    Console.WriteLine("    (You have selected enough subjects to continue)");

                Console.Write("\n  Enter option: ");
                string input = Console.ReadLine()?.Trim().ToUpper() ?? "";

                // Handle "Done" option - always available
                if (input == "D")
                {
                    if (selectedSubjects.Count < minimumRequired)
                    {
                        UIDisplay.DisplayError($"You must select at least {minimumRequired} subject(s).");
                        continue;
                    }
                    break;
                }

                // If at limit, reject any input other than 'D'
                if (isAtLimit)
                {
                    UIDisplay.DisplayError($"Subject limit reached ({maxSubjects} subjects). Press 'D' to continue.");
                    continue;
                }

                // Handle "New Subject" option - only if not at limit
                if (input == "N")
                {
                    Console.Write("  Enter new subject name: ");
                    string newSubjectName = Console.ReadLine()?.Trim() ?? "";

                    var validation = ValidationHelper.ValidateSubjectName(newSubjectName);
                    if (!validation.IsValid)
                    {
                        UIDisplay.DisplayError(validation.ErrorMessage);
                        continue;
                    }

                    // Check if subject already exists (case-insensitive)
                    if (selectedSubjects.Any(s => string.Equals(s, newSubjectName, StringComparison.OrdinalIgnoreCase)))
                    {
                        UIDisplay.DisplayWarning("This subject is already selected.");
                        continue;
                    }

                    selectedSubjects.Add(newSubjectName);
                    UIDisplay.DisplaySuccess($"Added '{newSubjectName}'");
                    continue;
                }

                // Handle numbered selection - only if not at limit
                if (int.TryParse(input, out int choice) && choice >= 1 && choice <= allSubjects.Count)
                {
                    Subject selectedSubject = allSubjects[choice - 1];

                    // Check if already selected (case-insensitive)
                    if (selectedSubjects.Any(s => 
                        string.Equals(s, selectedSubject.SubjectName, StringComparison.OrdinalIgnoreCase)))
                    {
                        UIDisplay.DisplayWarning($"'{selectedSubject.SubjectName}' is already selected.");
                    }
                    else
                    {
                        selectedSubjects.Add(selectedSubject.SubjectName);
                        UIDisplay.DisplaySuccess($"Added '{selectedSubject.SubjectName}'");
                    }
                    continue;
                }

                // Invalid input
                UIDisplay.DisplayError("Invalid option. Please try again.");
            }

            return selectedSubjects;
        }

        // =====================================================================
        // Helper Methods
        // =====================================================================

        /// <summary>
        /// Displays a formatted separator.
        /// </summary>
        private static void DisplaySeparator(string character = "-")
        {
            Console.WriteLine(new string(character[0], 60));
        }

        /// <summary>
        /// Pauses and waits for user to press Enter.
        /// </summary>
        public static void Pause()
        {
            Console.WriteLine("\n  Press ENTER to continue...");
            Console.ReadLine();
        }
    }
}
