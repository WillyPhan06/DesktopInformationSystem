using System;
using System.Collections.Generic;
using System.Linq;
using EducationCentreSystem.Models;
using EducationCentreSystem.Business;
using EducationCentreSystem.UserInterface;

namespace EducationCentreSystem.UserInterface
{
    /// <summary>
    /// MenuSystem - Main menu orchestrator for the entire console application.
    /// Handles all menu navigation and delegates to business logic.
    /// Single Responsibility: Menu logic and user navigation only.
    /// </summary>
    public class MenuSystem
    {
        // =====================================================================
        // Dependencies - Business Logic Managers
        // =====================================================================

        private readonly PersonManager _personManager;
        private readonly SubjectManager _subjectManager;
        private readonly UserSubjectManager _userSubjectManager;

        /// <summary>
        /// Constructor - Injects business logic dependencies.
        /// </summary>
        public MenuSystem()
        {
            _personManager = new PersonManager();
            _subjectManager = new SubjectManager();
            _userSubjectManager = new UserSubjectManager();
        }

        // =====================================================================
        // Main Entry Point - Run Application
        // =====================================================================

        /// <summary>
        /// Main application loop - displays menu and handles user choices.
        /// </summary>
        public void Run()
        {
            bool running = true;

            while (running)
            {
                try
                {
                    UIDisplay.DisplayBanner();
                    UIDisplay.DisplayMainMenu();

                    string choice = InputHelper.GetMenuChoice(0, 14);

                    switch (choice)
                    {
                        // People Management
                        case "1": MenuAddTeacher(); break;
                        case "2": MenuAddAdmin(); break;
                        case "3": MenuAddStudent(); break;
                        case "4": MenuViewAllPeople(); break;
                        case "5": MenuViewPeopleByRole(); break;
                        case "6": MenuEditPerson(); break;
                        case "7": MenuDeletePerson(); break;

                        // Subject Management
                        case "8": MenuViewAllSubjects(); break;
                        case "9": MenuAddSubject(); break;
                        case "10": MenuAssignSubjectToUser(); break;
                        case "11": MenuRemoveSubjectFromUser(); break;
                        case "12": MenuViewUsersForSubject(); break;
                        case "13": MenuUpdateSubject(); break;
                        case "14": MenuDeleteSubject(); break;

                        // Exit
                        case "0":
                            UIDisplay.DisplayInfo("Exiting application. Goodbye!");
                            running = false;
                            break;
                    }



                    if (running && choice != "0")
                        InputHelper.Pause();
                }
                catch (Exception ex)
                {
                    UIDisplay.DisplayError($"An unexpected error occurred: {ex.Message}");
                    InputHelper.Pause();
                }
            }
        }



        // =====================================================================
        // PEOPLE MANAGEMENT MENUS
        // =====================================================================

        /// <summary>
        /// Menu: Add Teacher
        /// </summary>
        private void MenuAddTeacher()
        {
            try
            {
                UIDisplay.DisplaySectionHeader("ADD TEACHER");

                // Collect input with IMMEDIATE validation (fail-fast)
                string name = InputHelper.GetPersonName();
                string telephone = InputHelper.GetTelephone();
                // Pass PersonManager for immediate email uniqueness check (fail-fast)
                string email = InputHelper.GetEmail(_personManager);
                decimal salary = InputHelper.GetSalary();
                
                // Select subjects (Teachers: max 2 subjects)
                List<string> subjectNames = InputHelper.SelectSubjectsInteractive(minimumRequired: 1, maxSubjects: 2);

                // Display summary and confirm
                Console.WriteLine();
                Console.WriteLine("  Summary:");
                Console.WriteLine($"    Name: {name}");
                Console.WriteLine($"    Email: {email}");
                Console.WriteLine($"    Telephone: {telephone}");
                Console.WriteLine($"    Salary: ${salary:F2}");
                Console.WriteLine($"    Subjects: {string.Join(", ", subjectNames)}");




                if (!InputHelper.GetConfirmation("Add this teacher?"))
                {
                    UIDisplay.DisplayInfo("Cancelled.");
                    return;
                }

                // Add to database
                Teacher teacher = _personManager.AddTeacher(name, telephone, email, salary, subjectNames);
                UIDisplay.DisplaySuccess($"Teacher added successfully! (ID: {teacher.PersonID})");
            }
            catch (Exception ex)
            {
                UIDisplay.DisplayError(ex.Message);
            }


        }

        /// <summary>
        /// Menu: Add Administrator
        /// </summary>
        private void MenuAddAdmin()
        {
            try
            {
                UIDisplay.DisplaySectionHeader("ADD ADMINISTRATOR");

                // Collect input with IMMEDIATE validation (fail-fast)
                string name = InputHelper.GetPersonName();
                string telephone = InputHelper.GetTelephone();
                // Pass PersonManager for immediate email uniqueness check (fail-fast)
                string email = InputHelper.GetEmail(_personManager);
                decimal salary = InputHelper.GetSalary();
                string employmentType = InputHelper.GetEmploymentType();
                decimal workingHours = InputHelper.GetWorkingHours();

                // Display summary and confirm
                Console.WriteLine();
                Console.WriteLine("  Summary:");
                Console.WriteLine($"    Name: {name}");
                Console.WriteLine($"    Email: {email}");
                Console.WriteLine($"    Telephone: {telephone}");
                Console.WriteLine($"    Salary: ${salary:F2}");
                Console.WriteLine($"    Employment Type: {employmentType}");
                Console.WriteLine($"    Working Hours: {workingHours}");

                if (!InputHelper.GetConfirmation("Add this administrator?"))
                {
                    UIDisplay.DisplayInfo("Cancelled.");
                    return;
                }

                // Add to database
                Admin admin = _personManager.AddAdmin(name, telephone, email, salary, employmentType, workingHours);
                UIDisplay.DisplaySuccess($"Administrator added successfully! (ID: {admin.PersonID})");
            }
            catch (Exception ex)
            {
                UIDisplay.DisplayError(ex.Message);


            }
        }

        /// <summary>
        /// Menu: Add Student
        /// </summary>
        private void MenuAddStudent()
        {
            try
            {
                UIDisplay.DisplaySectionHeader("ADD STUDENT");

                // Collect input
                string name = InputHelper.GetPersonName();
                string telephone = InputHelper.GetTelephone();
                // Pass PersonManager for immediate email uniqueness check (fail-fast)
                string email = InputHelper.GetEmail(_personManager);

                // Select subjects (Students: max 3 subjects)
                List<string> subjectNames = InputHelper.SelectSubjectsInteractive(minimumRequired: 1, maxSubjects: 3);




                // Display summary and confirm
                Console.WriteLine();
                Console.WriteLine("  Summary:");
                Console.WriteLine($"    Name: {name}");
                Console.WriteLine($"    Email: {email}");
                Console.WriteLine($"    Telephone: {telephone}");
                Console.WriteLine($"    Subjects: {string.Join(", ", subjectNames)}");

                if (!InputHelper.GetConfirmation("Add this student?"))
                {
                    UIDisplay.DisplayInfo("Cancelled.");
                    return;
                }

                // Add to database
                Student student = _personManager.AddStudent(name, telephone, email, subjectNames);
                UIDisplay.DisplaySuccess($"Student added successfully! (ID: {student.PersonID})");
            }
            catch (Exception ex)
            {
                UIDisplay.DisplayError(ex.Message);
            }
        }

        /// <summary>
        /// Menu: View All People
        /// </summary>
        private void MenuViewAllPeople()
        {
            try
            {
                UIDisplay.DisplaySectionHeader("VIEW ALL PEOPLE");

                List<Person> allUsers = _personManager.GetAllUsers();
                UIDisplay.DisplayPeopleTable(allUsers);
            }
            catch (Exception ex)
            {
                UIDisplay.DisplayError(ex.Message);
            }
        }

        /// <summary>
        /// Menu: View People by Role
        /// </summary>
        private void MenuViewPeopleByRole()
        {
            try
            {
                UIDisplay.DisplaySectionHeader("VIEW PEOPLE BY ROLE");

                Console.WriteLine("\n  Select role:");
                Console.WriteLine("    1. Teachers");
                Console.WriteLine("    2. Administrators");
                Console.WriteLine("    3. Students");

                string choice = InputHelper.GetMenuChoice(1, 3);
                string role = choice switch
                {
                    "1" => "Teacher",
                    "2" => "Admin",
                    "3" => "Student",
                    _ => ""
                };

                List<Person> users = _personManager.GetUsersByRole(role);
                
                // Display using role-specific display methods
                if (role == "Teacher")
                {
                    UIDisplay.DisplayTeachersTable(users);
                }
                else if (role == "Admin")
                {
                    UIDisplay.DisplayAdminsTable(users);
                }
                else if (role == "Student")
                {
                    UIDisplay.DisplayStudentsTable(users);
                }
            }
            catch (Exception ex)
            {
                UIDisplay.DisplayError(ex.Message);
            }
        }

        /// <summary>
        /// Menu: Edit Person
        /// </summary>
        private void MenuEditPerson()
        {
            try
            {
                UIDisplay.DisplaySectionHeader("EDIT PERSON");

                List<Person> allUsers = _personManager.GetAllUsers();
                int personId = InputHelper.SelectPersonById(allUsers);
                if (personId <= 0) return;

                Person person = _personManager.GetUserById(personId);
                if (person == null)
                {
                    UIDisplay.DisplayError("Person not found.");
                    return;
                }

                UIDisplay.DisplayPersonDetails(person);

                Console.WriteLine("\n  What would you like to edit?");
                Console.WriteLine("    1. Name");
                Console.WriteLine("    2. Telephone");
                Console.WriteLine("    3. Email");
                if (person.Role == "Teacher")
                    Console.WriteLine("    4. Salary");
                if (person.Role == "Admin")
                {
                    Console.WriteLine("    4. Salary");
                    Console.WriteLine("    5. Employment Type");
                    Console.WriteLine("    6. Working Hours");
                }

                string choice = InputHelper.GetMenuChoice(1, person.Role == "Admin" ? 6 : (person.Role == "Teacher" ? 4 : 3));

                if (choice == "1")
                {
                    string newName = InputHelper.GetPersonName();
                    _personManager.UpdatePersonBasicInfo(personId, newName, person.Telephone, person.Email);
                    UIDisplay.DisplaySuccess("Name updated.");
                }
                else if (choice == "2")
                {
                    string newTel = InputHelper.GetTelephone();
                    _personManager.UpdatePersonBasicInfo(personId, person.Name, newTel, person.Email);
                    UIDisplay.DisplaySuccess("Telephone updated.");
                }
                else if (choice == "3")
                {
                    // Pass PersonManager for immediate email uniqueness check (fail-fast), excluding current person
                    string newEmail = InputHelper.GetEmail(_personManager, personId);
                    _personManager.UpdatePersonBasicInfo(personId, person.Name, person.Telephone, newEmail);
                    UIDisplay.DisplaySuccess("Email updated.");
                }
                else if (person.Role == "Teacher" && choice == "4")
                {
                    decimal newSalary = InputHelper.GetSalary();
                    _personManager.UpdateTeacherSalary(personId, newSalary);
                    UIDisplay.DisplaySuccess("Salary updated.");
                }


                else if (person.Role == "Admin")
                {
                    // Get the full Admin object with all properties loaded
                    Admin admin = _personManager.GetUsersByRole("Admin")
                        .FirstOrDefault(p => p.PersonID == personId) as Admin;

                    if (admin == null)
                    {
                        UIDisplay.DisplayError("Failed to retrieve admin details.");
                        return;
                    }

                    if (choice == "4")
                    {
                        decimal newSalary = InputHelper.GetSalary();
                        _personManager.UpdateAdminInfo(personId, newSalary, admin.EmploymentType, admin.WorkingHours);
                        UIDisplay.DisplaySuccess("Salary updated.");
                    }
                    else if (choice == "5")
                    {
                        string empType = InputHelper.GetEmploymentType();
                        _personManager.UpdateAdminInfo(personId, admin.Salary, empType, admin.WorkingHours);
                        UIDisplay.DisplaySuccess("Employment type updated.");
                    }
                    else if (choice == "6")
                    {
                        decimal hours = InputHelper.GetWorkingHours();
                        _personManager.UpdateAdminInfo(personId, admin.Salary, admin.EmploymentType, hours);
                        UIDisplay.DisplaySuccess("Working hours updated.");
                    }
                }
            }
            catch (Exception ex)
            {
                UIDisplay.DisplayError(ex.Message);
            }
        }

        /// <summary>
        /// Menu: Delete Person
        /// </summary>
        private void MenuDeletePerson()
        {
            try
            {
                UIDisplay.DisplaySectionHeader("DELETE PERSON");

                List<Person> allUsers = _personManager.GetAllUsers();
                int personId = InputHelper.SelectPersonById(allUsers);
                if (personId <= 0) return;

                Person person = _personManager.GetUserById(personId);
                if (person == null)
                {
                    UIDisplay.DisplayError("Person not found.");
                    return;
                }

                UIDisplay.DisplayPersonDetails(person);
                UIDisplay.DisplayWarning("This will delete the person and all related data (subjects, assignments, etc.)");

                if (!InputHelper.GetConfirmation("Are you sure you want to delete this person?"))
                {
                    UIDisplay.DisplayInfo("Cancelled.");
                    return;
                }

                _personManager.DeleteUser(personId);
                UIDisplay.DisplaySuccess("Person deleted successfully.");
            }
            catch (Exception ex)
            {
                UIDisplay.DisplayError(ex.Message);
            }
        }

        // =====================================================================
        // SUBJECT MANAGEMENT MENUS
        // =====================================================================

        /// <summary>
        /// Menu: View All Subjects
        /// </summary>
        private void MenuViewAllSubjects()
        {
            try
            {
                UIDisplay.DisplaySectionHeader("VIEW ALL SUBJECTS");

                List<Subject> subjects = _subjectManager.GetAllSubjects();
                UIDisplay.DisplaySubjectsTable(subjects);
            }
            catch (Exception ex)
            {
                UIDisplay.DisplayError(ex.Message);
            }
        }

        /// <summary>
        /// Menu: Add Subject
        /// </summary>
        private void MenuAddSubject()
        {
            try
            {
                UIDisplay.DisplaySectionHeader("ADD SUBJECT");

                Console.Write("  Enter subject name: ");
                string subjectName = Console.ReadLine()?.Trim() ?? "";

                var validation = ValidationHelper.ValidateSubjectName(subjectName);
                if (!validation.IsValid)
                {
                    UIDisplay.DisplayError(validation.ErrorMessage);
                    return;
                }

                // Check if subject already exists (case-insensitive)
                Subject existing = _subjectManager.GetSubjectByName(subjectName);
                if (existing != null)
                {
                    UIDisplay.DisplayWarning($"Subject '{existing.SubjectName}' already exists (case-insensitive check).");
                    return;
                }

                // Confirm before adding
                if (!InputHelper.GetConfirmation($"Add subject '{subjectName}'?"))
                {
                    UIDisplay.DisplayInfo("Cancelled.");
                    return;
                }

                // Add subject
                Subject subject = _subjectManager.AddSubject(subjectName);
                UIDisplay.DisplaySuccess($"Subject '{subject.SubjectName}' added successfully! (ID: {subject.SubjectID})");
            }
            catch (Exception ex)
            {
                UIDisplay.DisplayError(ex.Message);
            }
        }

        /// <summary>
        /// Menu: Assign Subject to User
        /// </summary>
        private void MenuAssignSubjectToUser()
        {
            try
            {
                UIDisplay.DisplaySectionHeader("ASSIGN SUBJECT TO USER");

                List<Person> allUsers = _personManager.GetAllUsers();
                int personId = InputHelper.SelectPersonById(allUsers);
                if (personId <= 0) return;

                Person person = _personManager.GetUserById(personId);
                if (person == null)
                {
                    UIDisplay.DisplayError("Person not found.");
                    return;
                }

                if (person.Role == "Admin")
                {
                    UIDisplay.DisplayError("Administrators cannot have subjects assigned.");
                    return;
                }

                // Show current subjects
                List<Subject> currentSubjects = _userSubjectManager.GetUserSubjects(personId);
                if (currentSubjects.Count > 0)
                {
                    Console.WriteLine($"\n  Current subjects for {person.Name}:");
                    foreach (var currentSubject in currentSubjects)
                    {
                        Console.WriteLine($"    • {currentSubject.SubjectName}");
                    }
                }

                // Select subject to assign
                List<Subject> allSubjects = _subjectManager.GetAllSubjects();
                int subjectId = InputHelper.SelectSubjectById(allSubjects);
                if (subjectId <= 0) return;

                Subject subject = _subjectManager.GetSubjectById(subjectId);
                if (subject == null)
                {
                    UIDisplay.DisplayError("Subject not found.");
                    return;
                }

                // Try to assign
                bool assigned = _userSubjectManager.AssignSubjectToUser(personId, subjectId);
                if (!assigned)
                {
                    UIDisplay.DisplayWarning($"{person.Name} already has {subject.SubjectName} assigned.");
                }
                else
                {
                    UIDisplay.DisplaySuccess($"Subject '{subject.SubjectName}' assigned to {person.Name}.");
                }
            }
            catch (Exception ex)
            {
                UIDisplay.DisplayError(ex.Message);
            }
        }

        /// <summary>
        /// Menu: Remove Subject from User
        /// </summary>
        private void MenuRemoveSubjectFromUser()
        {
            try
            {
                UIDisplay.DisplaySectionHeader("REMOVE SUBJECT FROM USER");

                List<Person> allUsers = _personManager.GetAllUsers();
                int personId = InputHelper.SelectPersonById(allUsers);
                if (personId <= 0) return;

                Person person = _personManager.GetUserById(personId);
                if (person == null)
                {
                    UIDisplay.DisplayError("Person not found.");
                    return;
                }

                // Get user's subjects
                List<Subject> userSubjects = _userSubjectManager.GetUserSubjects(personId);
                if (userSubjects.Count == 0)
                {
                    UIDisplay.DisplayInfo($"{person.Name} has no subjects assigned.");
                    return;
                }

                // Display and select subject to remove
                Console.WriteLine($"\n  Subjects for {person.Name}:");
                var formatted = _subjectManager.FormatSubjectListWithIds(userSubjects);
                foreach (var subject in formatted)
                {
                    Console.WriteLine($"    {subject}");
                }

                while (true)
                {
                    Console.Write("\n  Enter subject number to remove (or 0 to cancel): ");
                    string input = Console.ReadLine()?.Trim() ?? "";

                    if (input == "0")
                    {
                        UIDisplay.DisplayInfo("Cancelled.");
                        return;
                    }

                    if (int.TryParse(input, out int choice) && choice >= 1 && choice <= userSubjects.Count)
                    {
                        Subject subject = userSubjects[choice - 1];

                        if (!InputHelper.GetConfirmation($"Remove '{subject.SubjectName}'?"))
                        {
                            UIDisplay.DisplayInfo("Cancelled.");
                            return;
                        }

                        _userSubjectManager.RemoveSubjectFromUser(personId, subject.SubjectID);
                        UIDisplay.DisplaySuccess($"Subject '{subject.SubjectName}' removed from {person.Name}.");
                        return;
                    }

                    UIDisplay.DisplayError("Invalid selection.");
                }
            }
            catch (Exception ex)
            {
                UIDisplay.DisplayError(ex.Message);
            }
        }

        /// <summary>
        /// Menu: View Users for Subject
        /// </summary>
        private void MenuViewUsersForSubject()
        {
            try
            {
                UIDisplay.DisplaySectionHeader("VIEW USERS FOR SUBJECT");

                List<Subject> subjects = _subjectManager.GetAllSubjects();
                int subjectId = InputHelper.SelectSubjectById(subjects);
                if (subjectId <= 0) return;

                Subject subject = _subjectManager.GetSubjectById(subjectId);
                if (subject == null)
                {
                    UIDisplay.DisplayError("Subject not found.");
                    return;
                }

                List<Person> users = _userSubjectManager.GetUsersForSubject(subjectId);
                UIDisplay.DisplayUsersForSubjectTable(users, subject.SubjectName);
            }
            catch (Exception ex)
            {
                UIDisplay.DisplayError(ex.Message);
            }
        }

        /// <summary>
        /// Menu: Update Subject
        /// Allows renaming subjects (e.g., "Muth" ? "Math") even when assigned to multiple people.
        /// </summary>
        private void MenuUpdateSubject()
        {
            try
            {
                UIDisplay.DisplaySectionHeader("UPDATE SUBJECT");

                List<Subject> subjects = _subjectManager.GetAllSubjects();
                int subjectId = InputHelper.SelectSubjectById(subjects);
                if (subjectId <= 0) return;

                Subject subject = _subjectManager.GetSubjectById(subjectId);
                if (subject == null)
                {
                    UIDisplay.DisplayError("Subject not found.");
                    return;
                }

                int userCount = _userSubjectManager.GetSubjectUserCount(subjectId);
                
                Console.WriteLine();
                Console.WriteLine($"  Current Subject: {subject.SubjectName}");
                Console.WriteLine($"  Users assigned: {userCount}");

                Console.Write("\n  Enter new subject name: ");
                string newSubjectName = Console.ReadLine()?.Trim() ?? "";

                var validation = ValidationHelper.ValidateSubjectName(newSubjectName);
                if (!validation.IsValid)
                {
                    UIDisplay.DisplayError(validation.ErrorMessage);
                    return;
                }

                // Display summary and confirm
                Console.WriteLine();
                Console.WriteLine("  Summary:");
                Console.WriteLine($"    Old name: {subject.SubjectName}");
                Console.WriteLine($"    New name: {newSubjectName}");
                Console.WriteLine($"    Users affected: {userCount}");

                if (!InputHelper.GetConfirmation("Update this subject?"))
                {
                    UIDisplay.DisplayInfo("Cancelled.");
                    return;
                }

                bool success = _subjectManager.UpdateSubject(subjectId, newSubjectName);
                if (success)
                {
                    UIDisplay.DisplaySuccess($"Subject updated successfully! '{subject.SubjectName}' ? '{newSubjectName}'");
                }
                else
                {
                    UIDisplay.DisplayError("Failed to update subject.");
                }
            }
            catch (Exception ex)
            {
                UIDisplay.DisplayError(ex.Message);
            }
        }

        /// <summary>
        /// Menu: Delete Subject
        /// </summary>
        private void MenuDeleteSubject()
        {
            try
            {
                UIDisplay.DisplaySectionHeader("DELETE SUBJECT");

                List<Subject> subjects = _subjectManager.GetAllSubjects();
                int subjectId = InputHelper.SelectSubjectById(subjects);
                if (subjectId <= 0) return;

                Subject subject = _subjectManager.GetSubjectById(subjectId);
                if (subject == null)
                {
                    UIDisplay.DisplayError("Subject not found.");
                    return;
                }

                int userCount = _userSubjectManager.GetSubjectUserCount(subjectId);
                
                Console.WriteLine($"\n  Subject: {subject.SubjectName}");
                Console.WriteLine($"  Users assigned: {userCount}");
                UIDisplay.DisplayWarning("Deleting this subject will remove all assignments to this subject.");

                if (!InputHelper.GetConfirmation("Are you sure you want to delete this subject?"))
                {
                    UIDisplay.DisplayInfo("Cancelled.");
                    return;
                }



                _subjectManager.DeleteSubject(subjectId);
                UIDisplay.DisplaySuccess("Subject deleted successfully.");
            }
            catch (Exception ex)
            {
                UIDisplay.DisplayError(ex.Message);
            }
        }
    }
}
