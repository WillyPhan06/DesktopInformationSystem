using System;
using System.Collections.Generic;
using System.Linq;
using EducationCentreSystem.Models;
using EducationCentreSystem.Business;

namespace EducationCentreSystem.UserInterface
{
    /// <summary>
    /// UIDisplay - Console output formatting and display methods.
    /// Handles all formatted console output: tables, headers, separators.
    /// Single Responsibility: Display formatting only.
    /// </summary>
    public static class UIDisplay
    {
        // =====================================================================
        // Constants - Formatting
        // =====================================================================

        private const int CONSOLE_WIDTH = 120;
        private const char SEPARATOR_CHAR = '=';
        private const char DASH_CHAR = '-';

        // =====================================================================
        // Main Display Methods
        // =====================================================================

        /// <summary>
        /// Displays the main banner at application startup.
        /// </summary>
        public static void DisplayBanner()
        {
            Console.Clear();
            Console.WriteLine();
            DisplaySeparator(SEPARATOR_CHAR);
            Console.WriteLine(CenterText("EDUCATION CENTRE MANAGEMENT SYSTEM"));
            Console.WriteLine(CenterText("Database Integration - Console Application"));
            DisplaySeparator(SEPARATOR_CHAR);
            Console.WriteLine();
        }

        /// <summary>
        /// Displays main menu options.
        /// </summary>
        public static void DisplayMainMenu()
        {
            Console.WriteLine();
            Console.WriteLine(CenterText("MAIN MENU"));
            DisplaySeparator(DASH_CHAR);
            Console.WriteLine();
            Console.WriteLine("  PEOPLE MANAGEMENT:");
            Console.WriteLine("    1. Add Teacher");
            Console.WriteLine("    2. Add Administrator");
            Console.WriteLine("    3. Add Student");
            Console.WriteLine("    4. View All People");
            Console.WriteLine("    5. View People by Role");
            Console.WriteLine("    6. Edit Person");
            Console.WriteLine("    7. Delete Person");
            Console.WriteLine();
            Console.WriteLine("  SUBJECT MANAGEMENT:");
            Console.WriteLine("    8. View All Subjects");
            Console.WriteLine("    9. Add Subject");
            Console.WriteLine("    10. Assign Subject to User");
            Console.WriteLine("    11. Remove Subject from User");
            Console.WriteLine("    12. View Users for Subject");
            Console.WriteLine("    13. Update Subject");
            Console.WriteLine("    14. Delete Subject");
            Console.WriteLine();
            Console.WriteLine("  SYSTEM:");
            Console.WriteLine("    0. Exit");
            Console.WriteLine();


        }

        /// <summary>
        /// Displays all people in a formatted table.
        /// Shows only common fields (Telephone) that apply to all roles.
        /// </summary>
        public static void DisplayPeopleTable(List<Person> people)
        {
            if (people == null || people.Count == 0)
            {
                Console.WriteLine("  No people found in the system.");
                return;
            }

            Console.WriteLine();
            DisplaySeparator(DASH_CHAR);
            
            // Header - Show common fields only (Telephone instead of role-specific Subjects)
            string header = String.Format("  {0,-4} | {1,-18} | {2,-15} | {3,-25} | {4}",
                "ID", "Name", "Telephone", "Email", "Role");
            Console.WriteLine(header);
            
            DisplaySeparator(DASH_CHAR);

            // Data rows (already sorted by business layer)
            foreach (var person in people)
            {
                string row = String.Format("  {0,-4} | {1,-18} | {2,-15} | {3,-25} | {4}",
                    person.PersonID,
                    person.Name.Length > 18 ? person.Name.Substring(0, 15) + "..." : person.Name,
                    person.Telephone.Length > 15 ? person.Telephone.Substring(0, 12) + "..." : person.Telephone,
                    person.Email.Length > 25 ? person.Email.Substring(0, 22) + "..." : person.Email,
                    person.Role);
                
                Console.WriteLine(row);
            }
            
            DisplaySeparator(DASH_CHAR);
            Console.WriteLine($"  Total: {people.Count} people");
        }

        /// <summary>
        /// Displays subjects in a formatted table with user counts.
        /// </summary>
        public static void DisplaySubjectsTable(List<Subject> subjects)
        {
            if (subjects == null || subjects.Count == 0)
            {
                Console.WriteLine("  No subjects found in the system.");
                return;
            }

            Console.WriteLine();
            DisplaySeparator(DASH_CHAR);

            // Header
            string header = String.Format("  {0,-4} | {1,-40} | {2}",
                "ID", "Subject Name", "User Count");
            Console.WriteLine(header);

            DisplaySeparator(DASH_CHAR);

            // Data rows (already sorted by business layer)
            UserSubjectManager userSubjectMgr = new UserSubjectManager();
            
            foreach (var subject in subjects)
            {
                int userCount = 0;
                try
                {
                    userCount = userSubjectMgr.GetSubjectUserCount(subject.SubjectID);
                }
                catch { }

                string row = String.Format("  {0,-4} | {1,-40} | {2}",
                    subject.SubjectID,
                    subject.SubjectName.Length > 40 ? subject.SubjectName.Substring(0, 37) + "..." : subject.SubjectName,
                    userCount);
                
                Console.WriteLine(row);
            }


            DisplaySeparator(DASH_CHAR);
            Console.WriteLine($"  Total: {subjects.Count} subjects");
        }

        /// <summary>
        /// Displays teachers in a formatted table with salary and subjects.
        /// </summary>
        public static void DisplayTeachersTable(List<Person> teachers)
        {
            if (teachers == null || teachers.Count == 0)
            {
                Console.WriteLine("  No teachers found in the system.");
                return;
            }

            Console.WriteLine();
            DisplaySeparator(DASH_CHAR);
            
            // Header
            string header = String.Format("  {0,-4} | {1,-15} | {2,-15} | {3,-25} | {4,-12} | {5}",
                "ID", "Name", "Telephone", "Email", "Salary", "Subjects");
            Console.WriteLine(header);
            
            DisplaySeparator(DASH_CHAR);

            // Data rows (already sorted by business layer)
            UserSubjectManager userSubjectMgr = new UserSubjectManager();
            
            foreach (var person in teachers)
            {
                if (person is Teacher teacher)
                {
                    string subjects = teacher.Subjects != null && teacher.Subjects.Count > 0
                        ? string.Join(", ", teacher.Subjects.Select(s => s.SubjectName))
                        : "None";

                    string row = String.Format("  {0,-4} | {1,-15} | {2,-15} | {3,-25} | ${4,-11:F2} | {5}",
                        teacher.PersonID,
                        teacher.Name.Length > 15 ? teacher.Name.Substring(0, 12) + "..." : teacher.Name,
                        teacher.Telephone.Length > 15 ? teacher.Telephone.Substring(0, 12) + "..." : teacher.Telephone,
                        teacher.Email.Length > 25 ? teacher.Email.Substring(0, 22) + "..." : teacher.Email,
                        teacher.Salary,
                        subjects.Length > 30 ? subjects.Substring(0, 27) + "..." : subjects);
                    
                    Console.WriteLine(row);
                }
            }
            
            DisplaySeparator(DASH_CHAR);
            Console.WriteLine($"  Total: {teachers.Count} teachers");
        }

        /// <summary>
        /// Displays admins in a formatted table with employment details.
        /// </summary>
        public static void DisplayAdminsTable(List<Person> admins)
        {
            if (admins == null || admins.Count == 0)
            {
                Console.WriteLine("  No administrators found in the system.");
                return;
            }

            Console.WriteLine();
            DisplaySeparator(DASH_CHAR);
            
            // Header
            string header = String.Format("  {0,-4} | {1,-15} | {2,-15} | {3,-25} | {4,-12} | {5,-10} | {6}",
                "ID", "Name", "Telephone", "Email", "Salary", "Type", "Hours");
            Console.WriteLine(header);
            
            DisplaySeparator(DASH_CHAR);

            // Data rows (already sorted by business layer)
            foreach (var person in admins)
            {
                if (person is Admin admin)
                {
                    string row = String.Format("  {0,-4} | {1,-15} | {2,-15} | {3,-25} | ${4,-11:F2} | {5,-10} | {6}",
                        admin.PersonID,
                        admin.Name.Length > 15 ? admin.Name.Substring(0, 12) + "..." : admin.Name,
                        admin.Telephone.Length > 15 ? admin.Telephone.Substring(0, 12) + "..." : admin.Telephone,
                        admin.Email.Length > 25 ? admin.Email.Substring(0, 22) + "..." : admin.Email,
                        admin.Salary,
                        admin.EmploymentType,
                        admin.WorkingHours);
                    
                    Console.WriteLine(row);
                }
            }
            
            DisplaySeparator(DASH_CHAR);
            Console.WriteLine($"  Total: {admins.Count} administrators");
        }

        /// <summary>
        /// Displays students in a formatted table with subjects.
        /// </summary>
        public static void DisplayStudentsTable(List<Person> students)
        {
            if (students == null || students.Count == 0)
            {
                Console.WriteLine("  No students found in the system.");
                return;
            }

            Console.WriteLine();
            DisplaySeparator(DASH_CHAR);
            
            // Header
            string header = String.Format("  {0,-4} | {1,-15} | {2,-15} | {3,-25} | {4}",
                "ID", "Name", "Telephone", "Email", "Subjects");
            Console.WriteLine(header);
            
            DisplaySeparator(DASH_CHAR);

            // Data rows (already sorted by business layer)
            foreach (var person in students)
            {
                if (person is Student student)
                {
                    string subjects = student.Subjects != null && student.Subjects.Count > 0
                        ? string.Join(", ", student.Subjects.Select(s => s.SubjectName))
                        : "None";

                    string row = String.Format("  {0,-4} | {1,-15} | {2,-15} | {3,-25} | {4}",
                        student.PersonID,
                        student.Name.Length > 15 ? student.Name.Substring(0, 12) + "..." : student.Name,
                        student.Telephone.Length > 15 ? student.Telephone.Substring(0, 12) + "..." : student.Telephone,
                        student.Email.Length > 25 ? student.Email.Substring(0, 22) + "..." : student.Email,
                        subjects.Length > 30 ? subjects.Substring(0, 27) + "..." : subjects);
                    
                    Console.WriteLine(row);
                }
            }
            
            DisplaySeparator(DASH_CHAR);
            Console.WriteLine($"  Total: {students.Count} students");
        }

        /// <summary>
        /// Displays a single person's complete information.
        /// </summary>
        public static void DisplayPersonDetails(Person person)
        {
            if (person == null)
            {
                Console.WriteLine("  Person not found.");
                return;
            }

            Console.WriteLine();
            DisplaySeparator(DASH_CHAR);
            Console.WriteLine($"  ID: {person.PersonID}");


            Console.WriteLine($"  Name: {person.Name}");
            Console.WriteLine($"  Email: {person.Email}");
            Console.WriteLine($"  Telephone: {person.Telephone}");
            Console.WriteLine($"  Role: {person.Role}");

            // Role-specific information
            if (person is Teacher teacher)
            {
                Console.WriteLine($"  Salary: ${teacher.Salary:F2}");
                if (teacher.Subjects != null && teacher.Subjects.Count > 0)
                {
                    string subjects = string.Join(", ", teacher.Subjects.Select(s => s.SubjectName));
                    Console.WriteLine($"  Subjects: {subjects}");
                }
            }
            else if (person is Admin admin)
            {
                Console.WriteLine($"  Salary: ${admin.Salary:F2}");
                Console.WriteLine($"  Employment Type: {admin.EmploymentType}");
                Console.WriteLine($"  Working Hours: {admin.WorkingHours}");
            }
            else if (person is Student student)
            {
                if (student.Subjects != null && student.Subjects.Count > 0)
                {
                    string subjects = string.Join(", ", student.Subjects.Select(s => s.SubjectName));
                    Console.WriteLine($"  Subjects: {subjects}");
                }
            }

            Console.WriteLine($"  Created: {person.CreatedDate:yyyy-MM-dd HH:mm}");
            Console.WriteLine($"  Modified: {person.ModifiedDate:yyyy-MM-dd HH:mm}");
            DisplaySeparator(DASH_CHAR);
        }

        /// <summary>
        /// Displays users for a specific subject.
        /// </summary>
        public static void DisplayUsersForSubjectTable(List<Person> users, string subjectName)
        {
            if (users == null || users.Count == 0)
            {
                Console.WriteLine($"  No users found for subject '{subjectName}'.");
                return;
            }

            Console.WriteLine();
            Console.WriteLine($"  Subject: {subjectName}");
            DisplaySeparator(DASH_CHAR);

            // Header
            string header = String.Format("  {0,-4} | {1,-25} | {2,-10}",
                "ID", "Name", "Role");
            Console.WriteLine(header);

            DisplaySeparator(DASH_CHAR);

            // Data rows (already sorted by business layer)
            foreach (var user in users)
            {
                string row = String.Format("  {0,-4} | {1,-25} | {2,-10}",
                    user.PersonID,
                    user.Name.Length > 25 ? user.Name.Substring(0, 22) + "..." : user.Name,
                    user.Role);
                
                Console.WriteLine(row);
            }

            DisplaySeparator(DASH_CHAR);
            Console.WriteLine($"  Total: {users.Count} users");
        }

        // =====================================================================
        // Section Headers and Separators
        // =====================================================================

        /// <summary>
        /// Displays a section header.
        /// </summary>
        public static void DisplaySectionHeader(string title)
        {
            Console.WriteLine();
            DisplaySeparator(DASH_CHAR);
            Console.WriteLine(CenterText(title));
            DisplaySeparator(DASH_CHAR);
        }

        /// <summary>
        /// Displays a horizontal separator line.
        /// </summary>
        public static void DisplaySeparator(char character = SEPARATOR_CHAR)
        {
            Console.WriteLine(new string(character, CONSOLE_WIDTH));
        }

        // =====================================================================
        // Messages and Prompts
        // =====================================================================

        /// <summary>
        /// Displays a success message.
        /// </summary>
        public static void DisplaySuccess(string message)
        {
            Console.ForegroundColor = ConsoleColor.Green;
            Console.WriteLine($"\n  ? {message}");
            Console.ResetColor();
        }

        /// <summary>
        /// Displays an error message.
        /// </summary>
        public static void DisplayError(string message)
        {
            Console.ForegroundColor = ConsoleColor.Red;
            Console.WriteLine($"\n  ? Error: {message}");
            Console.ResetColor();
        }

        /// <summary>
        /// Displays a warning message.
        /// </summary>
        public static void DisplayWarning(string message)
        {
            Console.ForegroundColor = ConsoleColor.Yellow;
            Console.WriteLine($"\n  ? Warning: {message}");
            Console.ResetColor();
        }

        /// <summary>
        /// Displays an informational message.
        /// </summary>
        public static void DisplayInfo(string message)
        {
            Console.ForegroundColor = ConsoleColor.Cyan;
            Console.WriteLine($"\n  ? {message}");
            Console.ResetColor();
        }

        /// <summary>
        /// Displays a blank line.
        /// </summary>
        public static void DisplayBlank()
        {
            Console.WriteLine();
        }

        /// <summary>
        /// Pauses and waits for user to press Enter.
        /// </summary>
        public static void Pause()
        {
            Console.WriteLine("\n  Press ENTER to continue...");
            Console.ReadLine();
        }

        // =====================================================================
        // Helper Methods - Text Formatting
        // =====================================================================

        /// <summary>
        /// Centers text within the console width.
        /// </summary>
        private static string CenterText(string text)
        {
            int spaces = (CONSOLE_WIDTH - text.Length) / 2;
            return new string(' ', Math.Max(0, spaces)) + text;
        }
    }
}
