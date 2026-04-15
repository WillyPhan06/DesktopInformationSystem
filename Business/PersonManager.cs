using System;
using System.Collections.Generic;
using System.Linq;
using EducationCentreSystem.DataAccess;
using EducationCentreSystem.Models;

namespace EducationCentreSystem.Business
{
    /// <summary>
    /// PersonManager - Business logic for complete person management.
    /// Orchestrates PersonDataAccess, TeacherDataAccess, AdminDataAccess, StudentDataAccess, and UserSubjectManager.
    /// Handles adding, updating, deleting, and querying users across all roles.
    /// Provides polymorphic interface for all user types.
    /// Single Responsibility: Person management business orchestration.
    /// </summary>
    public class PersonManager
    {
        // =====================================================================
        // Dependencies - Data Access and Business Layer
        // =====================================================================

        private readonly PersonDataAccess _personDataAccess;
        private readonly TeacherDataAccess _teacherDataAccess;
        private readonly AdminDataAccess _adminDataAccess;
        private readonly StudentDataAccess _studentDataAccess;
        private readonly UserSubjectManager _userSubjectManager;

        /// <summary>
        /// Constructor - Injects all dependencies.
        /// </summary>
        public PersonManager()
        {
            _personDataAccess = new PersonDataAccess();
            _teacherDataAccess = new TeacherDataAccess();
            _adminDataAccess = new AdminDataAccess();
            _studentDataAccess = new StudentDataAccess();
            _userSubjectManager = new UserSubjectManager();
        }

        // =====================================================================
        // Public Methods - Add Users
        // =====================================================================

        /// <summary>
        /// Adds a new teacher to the system with subjects.
        /// Creates Person record and Teacher record atomically.
        /// Assigns subjects from UserSubjects table.
        /// </summary>
        /// <param name="name">Teacher's name</param>
        /// <param name="telephone">Teacher's phone number</param>
        /// <param name="email">Teacher's email (must be unique)</param>
        /// <param name="salary">Teacher's salary</param>
        /// <param name="subjectNames">List of subject names to teach</param>
        /// <returns>Newly created Teacher object with subjects loaded</returns>
        /// <exception cref="Exception">Throws if validation fails or database error occurs</exception>
        public Teacher AddTeacher(string name, string telephone, string email, decimal salary, List<string> subjectNames)
        {
            try
            {
                // Create Person object
                Person person = new Person
                {
                    Name = name,
                    Telephone = telephone,
                    Email = email,
                    Role = "Teacher"
                };

                // Validate person data
                var personValidation = ValidationHelper.ValidatePerson(person);
                if (!personValidation.IsValid)
                    throw new ArgumentException(personValidation.ErrorMessage);

                // Validate salary
                var salaryValidation = ValidationHelper.ValidateSalary(salary);
                if (!salaryValidation.IsValid)
                    throw new ArgumentException(salaryValidation.ErrorMessage);

                // Validate subjects
                if (subjectNames == null || subjectNames.Count == 0)
                    throw new ArgumentException("Teacher must have at least one subject");

                var subjectsValidation = new SubjectManager().ValidateSubjectList(subjectNames);
                if (!subjectsValidation.IsValid)
                    throw new ArgumentException(subjectsValidation.ErrorMessage);

                // Add person to database
                int personId = _personDataAccess.AddPerson(person);

                // Add teacher record
                _teacherDataAccess.AddTeacher(personId, salary);

                // Assign subjects to teacher
                List<Subject> subjects = _userSubjectManager.AssignSubjectsToUser(personId, subjectNames);

                // Create and return complete Teacher object
                Teacher teacher = new Teacher(personId, name, telephone, email, 1, salary);
                teacher.Subjects = subjects;
                return teacher;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error adding teacher '{name}': {ex.Message}");
                throw;
            }
        }

        /// <summary>
        /// Adds a new administrator to the system.
        /// Creates Person record and Admin record atomically.
        /// Admin users do not have subjects.
        /// </summary>
        /// <param name="name">Admin's name</param>
        /// <param name="telephone">Admin's phone number</param>
        /// <param name="email">Admin's email (must be unique)</param>
        /// <param name="salary">Admin's salary</param>
        /// <param name="employmentType">"Full-time" or "Part-time"</param>
        /// <param name="workingHours">Hours per week (0 < hours <= 40)</param>
        /// <returns>Newly created Admin object</returns>
        /// <exception cref="Exception">Throws if validation fails or database error occurs</exception>
        public Admin AddAdmin(string name, string telephone, string email, decimal salary, string employmentType, decimal workingHours)
        {
            try
            {
                // Create Person object
                Person person = new Person
                {
                    Name = name,
                    Telephone = telephone,
                    Email = email,
                    Role = "Admin"
                };

                // Validate person data
                var personValidation = ValidationHelper.ValidatePerson(person);
                if (!personValidation.IsValid)
                    throw new ArgumentException(personValidation.ErrorMessage);

                // Validate admin-specific data
                var admin = new Admin
                {
                    PersonID = 0, // Will be set by database
                    Name = name,
                    Telephone = telephone,
                    Email = email,
                    Role = "Admin",
                    Salary = salary,
                    EmploymentType = employmentType,
                    WorkingHours = workingHours
                };

                var adminValidation = ValidationHelper.ValidateAdmin(admin);
                if (!adminValidation.IsValid)
                    throw new ArgumentException(adminValidation.ErrorMessage);

                // Add person to database
                int personId = _personDataAccess.AddPerson(person);

                // Add admin record
                _adminDataAccess.AddAdmin(personId, salary, employmentType, workingHours);

                // Create and return complete Admin object
                return new Admin(personId, name, telephone, email, 1, salary, employmentType, workingHours);
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error adding admin '{name}': {ex.Message}");
                throw;
            }
        }

        /// <summary>
        /// Adds a new student to the system with subjects.
        /// Creates Person record and Student record atomically.
        /// Assigns subjects from UserSubjects table.
        /// </summary>
        /// <param name="name">Student's name</param>
        /// <param name="telephone">Student's phone number</param>
        /// <param name="email">Student's email (must be unique)</param>
        /// <param name="subjectNames">List of subject names to enroll in</param>
        /// <returns>Newly created Student object with subjects loaded</returns>
        /// <exception cref="Exception">Throws if validation fails or database error occurs</exception>
        public Student AddStudent(string name, string telephone, string email, List<string> subjectNames)
        {
            try
            {
                // Create Person object
                Person person = new Person
                {
                    Name = name,
                    Telephone = telephone,
                    Email = email,
                    Role = "Student"
                };

                // Validate person data
                var personValidation = ValidationHelper.ValidatePerson(person);
                if (!personValidation.IsValid)
                    throw new ArgumentException(personValidation.ErrorMessage);

                // Validate subjects
                if (subjectNames == null || subjectNames.Count == 0)
                    throw new ArgumentException("Student must have at least one subject");

                var subjectsValidation = new SubjectManager().ValidateSubjectList(subjectNames);
                if (!subjectsValidation.IsValid)
                    throw new ArgumentException(subjectsValidation.ErrorMessage);

                // Add person to database
                int personId = _personDataAccess.AddPerson(person);

                // Add student record
                _studentDataAccess.AddStudent(personId);

                // Assign subjects to student
                List<Subject> subjects = _userSubjectManager.AssignSubjectsToUser(personId, subjectNames);

                // Create and return complete Student object
                Student student = new Student(personId, name, telephone, email, 1);
                student.Subjects = subjects;
                return student;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error adding student '{name}': {ex.Message}");
                throw;
            }
        }

        // =====================================================================
        // Public Methods - Query Users
        // =====================================================================

        /// <summary>
        /// Gets all users from the database regardless of role.
        /// Returns polymorphic Person list (base class).
        /// For role-specific data, use GetUsersByRole() instead.
        /// </summary>
        /// <returns>List of all Person objects</returns>
        public List<Person> GetAllUsers()
        {
            try
            {
                List<Person> users = _personDataAccess.GetAllPeople();
                return users.OrderBy(p => p.Name).ToList();
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error retrieving all users: {ex.Message}");
                throw;
            }
        }

        /// <summary>
        /// Gets users filtered by role.
        /// Returns role-specific objects (Teacher, Admin, or Student) with all data loaded.
        /// Implements polymorphic behavior through virtual method override.
        /// </summary>
        /// <param name="role">Role to filter by: "Teacher", "Admin", or "Student"</param>
        /// <returns>List of role-specific person objects with complete data</returns>
        public List<Person> GetUsersByRole(string role)
        {
            try
            {
                // Validate role
                var validation = ValidationHelper.ValidateRole(role);
                if (!validation.IsValid)
                    throw new ArgumentException(validation.ErrorMessage);

                // Get people by role
                List<Person> people = _personDataAccess.GetPeopleByRole(role);

                // Load role-specific data and subjects for each person
                if (role == "Teacher")
                {
                    List<Person> teachers = new List<Person>();
                    foreach (var person in people)
                    {
                        Teacher teacher = GetTeacherComplete(person.PersonID);
                        if (teacher != null)
                            teachers.Add(teacher);
                    }
                    return teachers.OrderBy(p => p.Name).ToList();
                }
                else if (role == "Admin")
                {
                    List<Person> admins = new List<Person>();
                    foreach (var person in people)
                    {
                        Admin admin = GetAdminComplete(person.PersonID);
                        if (admin != null)
                            admins.Add(admin);
                    }
                    return admins.OrderBy(p => p.Name).ToList();
                }
                else if (role == "Student")
                {
                    List<Person> students = new List<Person>();
                    foreach (var person in people)
                    {
                        Student student = GetStudentComplete(person.PersonID);
                        if (student != null)
                            students.Add(student);
                    }
                    return students.OrderBy(p => p.Name).ToList();
                }

                return people;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error retrieving users by role '{role}': {ex.Message}");
                throw;
            }
        }

        /// <summary>
        /// Gets a specific user by PersonID.
        /// Returns base Person object (not role-specific).
        /// </summary>
        /// <param name="personId">PersonID to retrieve</param>
        /// <returns>Person object if found, null if not found</returns>
        public Person GetUserById(int personId)
        {
            try
            {
                if (personId <= 0)
                    throw new ArgumentException("PersonID must be greater than 0");

                return _personDataAccess.GetPersonById(personId);
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error retrieving user {personId}: {ex.Message}");
                throw;
            }
        }

        // =====================================================================
        // Private Methods - Get Role-Specific Complete Data
        // =====================================================================

        /// <summary>
        /// Gets a teacher with all data loaded (person data + subjects).
        /// Private helper method used by GetUsersByRole().
        /// </summary>
        private Teacher GetTeacherComplete(int personId)
        {
            try
            {
                Person person = _personDataAccess.GetPersonById(personId);
                if (person == null)
                    return null;

                Teacher teacher = _teacherDataAccess.GetTeacherByPersonId(personId);
                if (teacher == null)
                    return null;

                // Load person data into teacher
                teacher.Name = person.Name;
                teacher.Telephone = person.Telephone;
                teacher.Email = person.Email;
                teacher.CreatedDate = person.CreatedDate;
                teacher.ModifiedDate = person.ModifiedDate;

                // Load subjects
                teacher.Subjects = _userSubjectManager.GetUserSubjects(personId);

                return teacher;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error loading complete teacher data for PersonID {personId}: {ex.Message}");
                throw;
            }
        }

        /// <summary>
        /// Gets an admin with all data loaded (person data only, admins have no subjects).
        /// Private helper method used by GetUsersByRole().
        /// </summary>
        private Admin GetAdminComplete(int personId)
        {
            try
            {
                Person person = _personDataAccess.GetPersonById(personId);
                if (person == null)
                    return null;

                Admin admin = _adminDataAccess.GetAdminByPersonId(personId);
                if (admin == null)
                    return null;

                // Load person data into admin
                admin.Name = person.Name;
                admin.Telephone = person.Telephone;
                admin.Email = person.Email;
                admin.CreatedDate = person.CreatedDate;
                admin.ModifiedDate = person.ModifiedDate;

                return admin;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error loading complete admin data for PersonID {personId}: {ex.Message}");
                throw;
            }
        }

        /// <summary>
        /// Gets a student with all data loaded (person data + subjects).
        /// Private helper method used by GetUsersByRole().
        /// </summary>
        private Student GetStudentComplete(int personId)
        {
            try
            {
                Person person = _personDataAccess.GetPersonById(personId);
                if (person == null)
                    return null;

                Student student = _studentDataAccess.GetStudentByPersonId(personId);
                if (student == null)
                    return null;

                // Load person data into student
                student.Name = person.Name;
                student.Telephone = person.Telephone;
                student.Email = person.Email;
                student.CreatedDate = person.CreatedDate;
                student.ModifiedDate = person.ModifiedDate;

                // Load subjects
                student.Subjects = _userSubjectManager.GetUserSubjects(personId);

                return student;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error loading complete student data for PersonID {personId}: {ex.Message}");
                throw;
            }
        }

        // =====================================================================
        // Public Methods - Update Users
        // =====================================================================

        /// <summary>
        /// Updates a person's basic information.
        /// Updates: Name, Telephone, Email.
        /// Does NOT update role-specific data (use role-specific managers).
        /// </summary>
        /// <param name="personId">PersonID to update</param>
        /// <param name="name">New name</param>
        /// <param name="telephone">New telephone</param>
        /// <param name="email">New email</param>
        /// <returns>True if update successful, false if person not found</returns>
        public bool UpdatePersonBasicInfo(int personId, string name, string telephone, string email)
        {
            try
            {
                if (personId <= 0)
                    throw new ArgumentException("PersonID must be greater than 0");

                // Get current person to preserve role
                Person current = _personDataAccess.GetPersonById(personId);
                if (current == null)
                    return false;

                // Validate individual fields separately
                var nameValidation = ValidationHelper.ValidateName(name);
                if (!nameValidation.IsValid)
                    throw new ArgumentException(nameValidation.ErrorMessage);

                var telValidation = ValidationHelper.ValidateTelephone(telephone);
                if (!telValidation.IsValid)
                    throw new ArgumentException(telValidation.ErrorMessage);

                var emailValidation = ValidationHelper.ValidateEmail(email);
                if (!emailValidation.IsValid)
                    throw new ArgumentException(emailValidation.ErrorMessage);

                // Create person object with updates, preserving role
                Person person = new Person
                {
                    PersonID = personId,
                    Name = name,
                    Telephone = telephone,
                    Email = email,
                    Role = current.Role,
                    CreatedDate = current.CreatedDate,
                    ModifiedDate = DateTime.Now
                };

                // Update in database
                int rowsAffected = _personDataAccess.UpdatePerson(person);
                return rowsAffected > 0;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error updating person {personId}: {ex.Message}");
                throw;
            }
        }

        /// <summary>
        /// Updates a teacher's salary.
        /// </summary>
        /// <param name="personId">PersonID of teacher to update</param>
        /// <param name="newSalary">New salary value</param>
        /// <returns>True if update successful, false if teacher not found</returns>
        public bool UpdateTeacherSalary(int personId, decimal newSalary)
        {
            try
            {
                if (personId <= 0)
                    throw new ArgumentException("PersonID must be greater than 0");

                var validation = ValidationHelper.ValidateSalary(newSalary);
                if (!validation.IsValid)
                    throw new ArgumentException(validation.ErrorMessage);

                int rowsAffected = _teacherDataAccess.UpdateTeacher(personId, newSalary);
                return rowsAffected > 0;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error updating teacher salary for PersonID {personId}: {ex.Message}");
                throw;
            }
        }

        /// <summary>
        /// Updates an admin's employment information.
        /// </summary>
        /// <param name="personId">PersonID of admin to update</param>
        /// <param name="newSalary">New salary</param>
        /// <param name="employmentType">New employment type</param>
        /// <param name="workingHours">New working hours</param>
        /// <returns>True if update successful, false if admin not found</returns>
        public bool UpdateAdminInfo(int personId, decimal newSalary, string employmentType, decimal workingHours)
        {
            try
            {
                if (personId <= 0)
                    throw new ArgumentException("PersonID must be greater than 0");

                // Validate individual fields being updated
                var salaryValidation = ValidationHelper.ValidateSalary(newSalary);
                if (!salaryValidation.IsValid)
                    throw new ArgumentException(salaryValidation.ErrorMessage);

                var employmentTypeValidation = ValidationHelper.ValidateEmploymentType(employmentType);
                if (!employmentTypeValidation.IsValid)
                    throw new ArgumentException(employmentTypeValidation.ErrorMessage);

                var hoursValidation = ValidationHelper.ValidateWorkingHours(workingHours);
                if (!hoursValidation.IsValid)
                    throw new ArgumentException(hoursValidation.ErrorMessage);

                int rowsAffected = _adminDataAccess.UpdateAdmin(personId, newSalary, employmentType, workingHours);
                return rowsAffected > 0;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error updating admin info for PersonID {personId}: {ex.Message}");
                throw;
            }
        }

        // =====================================================================
        // Public Methods - Delete Users
        // =====================================================================

        /// <summary>
        /// Deletes a user from the system.
        /// Database CASCADE DELETE automatically removes:
        /// - Teacher/Admin/Student record
        /// - All UserSubjects assignments
        /// </summary>
        /// <param name="personId">PersonID to delete</param>
        /// <returns>True if deletion successful, false if user not found</returns>
        public bool DeleteUser(int personId)
        {
            try
            {
                if (personId <= 0)
                    throw new ArgumentException("PersonID must be greater than 0");

                // Verify user exists
                Person person = _personDataAccess.GetPersonById(personId);
                if (person == null)
                    return false;

                // Delete person (CASCADE DELETE handles related records)
                int rowsAffected = _personDataAccess.DeletePerson(personId);
                return rowsAffected > 0;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error deleting user {personId}: {ex.Message}");
                throw;
            }
        }

        // =====================================================================
        // Public Methods - User Count and Stats
        // =====================================================================

        /// <summary>
        /// Gets total number of users in system.
        /// </summary>
        /// <returns>Total user count</returns>
        public int GetTotalUserCount()
        {
            try
            {
                return GetAllUsers().Count;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error getting total user count: {ex.Message}");
                throw;
            }
        }

        /// <summary>
        /// Gets count of users by role.
        /// </summary>
        /// <param name="role">Role to count</param>
        /// <returns>Number of users with specified role</returns>
        public int GetRoleCount(string role)
        {
            try
            {
                var validation = ValidationHelper.ValidateRole(role);
                if (!validation.IsValid)
                    throw new ArgumentException(validation.ErrorMessage);

                return GetUsersByRole(role).Count;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error getting count for role '{role}': {ex.Message}");
                throw;
            }
        }

        /// <summary>
        /// Checks if email is already in use.
        /// Used for validation before adding or updating users.
        /// </summary>
        /// <param name="email">Email to check</param>
        /// <param name="excludePersonId">PersonID to exclude from check (use -1 for new users)</param>
        /// <returns>True if email exists (excluding specified person), false otherwise</returns>
        public bool IsEmailInUse(string email, int excludePersonId = -1)
        {
            try
            {
                if (excludePersonId == -1)
                    return _personDataAccess.EmailExists(email);
                else
                    return _personDataAccess.EmailExistsForOtherPerson(email, excludePersonId);
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error checking email '{email}': {ex.Message}");
                throw;
            }
        }
    }
}
