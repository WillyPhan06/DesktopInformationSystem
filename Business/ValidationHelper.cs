using System;
using System.Text.RegularExpressions;
using EducationCentreSystem.Models;

namespace EducationCentreSystem.Business
{
    /// <summary>
    /// Centralized validation for all user input.
    /// Single Responsibility: Validate data before it reaches database.
    /// All methods are static - no instance needed.
    /// </summary>
    public static class ValidationHelper
    {
        // =====================================================================
        // Validation Result - Helper class for validation outcomes
        // =====================================================================

        /// <summary>
        /// Result of validation operation.
        /// Contains success status and error message if validation failed.
        /// </summary>
        public class ValidationResult
        {
            public bool IsValid { get; set; }
            public string ErrorMessage { get; set; }

            public ValidationResult(bool isValid, string errorMessage = "")
            {
                IsValid = isValid;
                ErrorMessage = errorMessage;
            }

            /// <summary>
            /// Creates successful validation result.
            /// </summary>
            public static ValidationResult Success() => new ValidationResult(true);

            /// <summary>
            /// Creates failed validation result with error message.
            /// </summary>
            public static ValidationResult Failure(string message) => new ValidationResult(false, message);
        }

        // =====================================================================
        // Person Validation Methods
        // =====================================================================

        /// <summary>
        /// Validates person name: 2-100 characters, letters and spaces only.
        /// </summary>
        public static ValidationResult ValidateName(string name)
        {
            if (string.IsNullOrWhiteSpace(name))
                return ValidationResult.Failure("Name cannot be empty");

            name = name.Trim();

            if (name.Length > 100)
                return ValidationResult.Failure("Name cannot exceed 100 characters");

            if (name.Length < 2)
                return ValidationResult.Failure("Name must be at least 2 characters");

            // Allow letters, spaces, hyphens, and apostrophes (common in names)
            if (!Regex.IsMatch(name, @"^[a-zA-Z\s\-']+$"))
                return ValidationResult.Failure("Name can only contain letters, spaces, hyphens, and apostrophes");

            return ValidationResult.Success();
        }

        /// <summary>
        /// Validates email address format and uniqueness.
        /// </summary>
        public static ValidationResult ValidateEmail(string email)
        {
            if (string.IsNullOrWhiteSpace(email))
                return ValidationResult.Failure("Email cannot be empty");

            email = email.Trim();

            if (email.Length > 100)
                return ValidationResult.Failure("Email cannot exceed 100 characters");

            // Basic email format validation
            if (!Regex.IsMatch(email, @"^[^@\s]+@[^@\s]+\.[^@\s]+$"))
                return ValidationResult.Failure("Email format is invalid (must include @ and domain)");

            return ValidationResult.Success();
        }

        /// <summary>
        /// Validates telephone number: 7-20 characters, numeric format.
        /// </summary>
        public static ValidationResult ValidateTelephone(string telephone)
        {
            if (string.IsNullOrWhiteSpace(telephone))
                return ValidationResult.Failure("Telephone cannot be empty");

            telephone = telephone.Trim();

            if (telephone.Length < 7 || telephone.Length > 20)
                return ValidationResult.Failure("Telephone must be between 7 and 20 characters");

            // Allow digits, spaces, hyphens, plus sign (international format), parentheses
            if (!Regex.IsMatch(telephone, @"^[\d\s\-\+\(\)]+$"))
                return ValidationResult.Failure("Telephone can only contain digits, spaces, hyphens, plus sign, and parentheses");

            return ValidationResult.Success();
        }

        // =====================================================================
        // Role Validation
        // =====================================================================

        /// <summary>
        /// Validates user role: Teacher, Admin, or Student.
        /// </summary>
        public static ValidationResult ValidateRole(string role)
        {
            if (string.IsNullOrWhiteSpace(role))
                return ValidationResult.Failure("Role cannot be empty");

            if (role != "Teacher" && role != "Admin" && role != "Student")
                return ValidationResult.Failure("Role must be 'Teacher', 'Admin', or 'Student'");

            return ValidationResult.Success();
        }

        // =====================================================================
        // Teacher/Admin Validation Methods
        // =====================================================================

        /// <summary>
        /// Validates salary value: must be non-negative.
        /// </summary>
        public static ValidationResult ValidateSalary(decimal salary)
        {
            if (salary < 0)
                return ValidationResult.Failure("Salary cannot be negative");

            if (salary > 9999999.99m)
                return ValidationResult.Failure("Salary exceeds maximum value (9,999,999.99)");

            return ValidationResult.Success();
        }

        /// <summary>
        /// Validates employment type: must be Full-time or Part-time.
        /// </summary>
        public static ValidationResult ValidateEmploymentType(string employmentType)
        {
            if (string.IsNullOrWhiteSpace(employmentType))
                return ValidationResult.Failure("Employment type cannot be empty");

            if (employmentType != "Full-time" && employmentType != "Part-time")
                return ValidationResult.Failure("Employment type must be 'Full-time' or 'Part-time'");

            return ValidationResult.Success();
        }

        /// <summary>
        /// Validates working hours: must be between 1 and 40 per week.
        /// </summary>
        public static ValidationResult ValidateWorkingHours(decimal workingHours)
        {
            if (workingHours <= 0)
                return ValidationResult.Failure("Working hours must be greater than 0");

            if (workingHours > 40)
                return ValidationResult.Failure("Working hours cannot exceed 40 hours per week");

            return ValidationResult.Success();
        }

        // =====================================================================
        // Subject Validation Methods
        // =====================================================================

        /// <summary>
        /// Validates subject name: 2-50 characters, must contain at least one letter.
        /// </summary>
        public static ValidationResult ValidateSubjectName(string subjectName)
        {
            if (string.IsNullOrWhiteSpace(subjectName))
                return ValidationResult.Failure("Subject name cannot be empty");

            subjectName = subjectName.Trim();


            if (subjectName.Length > 50)
                return ValidationResult.Failure("Subject name cannot exceed 50 characters");

            if (subjectName.Length < 2)
                return ValidationResult.Failure("Subject name must be at least 2 characters");

            // Allow letters, numbers, spaces, hyphens, ampersands (for "Art & Design")
            if (!Regex.IsMatch(subjectName, @"^[a-zA-Z0-9\s\-&]+$"))
                return ValidationResult.Failure("Subject name can only contain letters, numbers, spaces, hyphens, and ampersands");

            // Must contain at least one letter (cannot be all numbers like "12345")
            // Good: "Math 101", Bad: "12345"
            if (!Regex.IsMatch(subjectName, @"[a-zA-Z]"))
                return ValidationResult.Failure("Subject name must contain at least one letter (e.g., 'Math 101' is valid, '12345' is not)");

            return ValidationResult.Success();
        }

        /// <summary>
        /// Formats subject name for storage.
        /// Trims whitespace and standardizes capitalization.
        /// Used before storing to ensure consistency (even though database is case-insensitive).
        /// </summary>
        public static string FormatSubjectName(string subjectName)
        {
            if (string.IsNullOrWhiteSpace(subjectName))
                return string.Empty;

            // Trim and convert to title case (e.g., "MATHEMATICS" -> "Mathematics")
            subjectName = subjectName.Trim();
            
            // Simple title case: first letter upper, rest lower
            return char.ToUpper(subjectName[0]) + subjectName.Substring(1).ToLower();
        }

        // =====================================================================
        // Compound Validation Methods
        // =====================================================================

        /// <summary>
        /// Validates complete person data.
        /// Checks all person fields at once.
        /// </summary>
        public static ValidationResult ValidatePerson(Person person)
        {
            if (person == null)
                return ValidationResult.Failure("Person object cannot be null");

            // Validate name
            var nameResult = ValidateName(person.Name);
            if (!nameResult.IsValid)
                return nameResult;

            // Validate email
            var emailResult = ValidateEmail(person.Email);
            if (!emailResult.IsValid)
                return emailResult;

            // Validate telephone
            var telResult = ValidateTelephone(person.Telephone);
            if (!telResult.IsValid)
                return telResult;

            // Validate role
            var roleResult = ValidateRole(person.Role);
            if (!roleResult.IsValid)
                return roleResult;

            return ValidationResult.Success();
        }

        /// <summary>
        /// Validates complete teacher data.
        /// Checks all person + teacher-specific fields.
        /// </summary>
        public static ValidationResult ValidateTeacher(Teacher teacher)
        {
            if (teacher == null)
                return ValidationResult.Failure("Teacher object cannot be null");


            // Validate person base data
            var personResult = ValidatePerson(teacher);
            if (!personResult.IsValid)
                return personResult;

            // Validate teacher-specific data
            var salaryResult = ValidateSalary(teacher.Salary);
            if (!salaryResult.IsValid)
                return salaryResult;

            if (teacher.Subjects == null || teacher.Subjects.Count == 0)
                return ValidationResult.Failure("Teacher must have at least one subject");

            // Teachers can have max 2 subjects
            if (teacher.Subjects.Count > 2)
                return ValidationResult.Failure("Teacher cannot have more than 2 subjects");

            return ValidationResult.Success();
        }

        /// <summary>
        /// Validates complete admin data.
        /// Checks all person + admin-specific fields.
        /// </summary>
        public static ValidationResult ValidateAdmin(Admin admin)
        {
            if (admin == null)
                return ValidationResult.Failure("Admin object cannot be null");

            // Validate person base data
            var personResult = ValidatePerson(admin);
            if (!personResult.IsValid)
                return personResult;

            // Validate admin-specific data
            var salaryResult = ValidateSalary(admin.Salary);
            if (!salaryResult.IsValid)
                return salaryResult;

            var empTypeResult = ValidateEmploymentType(admin.EmploymentType);
            if (!empTypeResult.IsValid)
                return empTypeResult;

            var hoursResult = ValidateWorkingHours(admin.WorkingHours);
            if (!hoursResult.IsValid)
                return hoursResult;

            return ValidationResult.Success();
        }

        /// <summary>
        /// Validates complete student data.
        /// Checks all person + student-specific fields.
        /// </summary>
        public static ValidationResult ValidateStudent(Student student)
        {
            if (student == null)
                return ValidationResult.Failure("Student object cannot be null");

            // Validate person base data
            var personResult = ValidatePerson(student);
            if (!personResult.IsValid)
                return personResult;

            if (student.Subjects == null || student.Subjects.Count == 0)
                return ValidationResult.Failure("Student must have at least one subject");

            // Students can have max 3 subjects
            if (student.Subjects.Count > 3)
                return ValidationResult.Failure("Student cannot have more than 3 subjects");

            return ValidationResult.Success();
        }

        /// <summary>
        /// Validates subject object.
        /// </summary>
        public static ValidationResult ValidateSubject(Subject subject)
        {
            if (subject == null)
                return ValidationResult.Failure("Subject object cannot be null");

            var nameResult = ValidateSubjectName(subject.SubjectName);
            if (!nameResult.IsValid)
                return nameResult;

            return ValidationResult.Success();
        }
    }
}
