using System;
using System.Collections.Generic;

namespace EducationCentreSystem.Models
{
    /// <summary>
    /// Represents a Teacher in the system.
    /// Inherits from Person and adds teacher-specific properties: Salary and Subjects.
    /// Demonstrates inheritance in the OOP hierarchy.
    /// </summary>
    public class Teacher : Person
    {
        /// <summary>
        /// Unique identifier for the Teacher record (auto-increment).
        /// Links to the Teacher table in the database.
        /// </summary>
        public int TeacherID { get; set; }

        /// <summary>
        /// Annual salary of the teacher.
        /// Validation: Must be non-negative (>= 0).
        /// Data type: DECIMAL(10,2) in database.
        /// </summary>
        public decimal Salary { get; set; }

        /// <summary>
        /// List of subjects taught by this teacher.
        /// Loaded from UserSubjects + Subjects tables via join.
        /// Can be unlimited subjects (normalized design).
        /// </summary>
        public List<Subject> Subjects { get; set; }

        // =====================================================================
        // Constructors
        // =====================================================================

        public Teacher()
        {
            Subjects = new List<Subject>();
            Role = "Teacher";
        }

        public Teacher(int personId, string name, string telephone, string email, 
                      int teacherId, decimal salary) 
            : base(personId, name, telephone, email, "Teacher", DateTime.Now, DateTime.Now)
        {
            TeacherID = teacherId;
            Salary = salary;
            Subjects = new List<Subject>();
        }

        // =====================================================================
        // Overridden Methods
        // =====================================================================

        /// <summary>
        /// Gets formatted teacher information including salary and subjects.
        /// Overrides base Person.GetPersonInfo() to include teacher-specific data.
        /// Demonstrates polymorphism - calling GetPersonInfo() on Teacher instance
        /// returns teacher-specific formatted string.
        /// </summary>
        public override string GetPersonInfo()
        {
            string subjectsStr = Subjects != null && Subjects.Count > 0
                ? string.Join(", ", Subjects.Select(s => s.SubjectName))
                : "No subjects assigned";

            return $"ID: {PersonID}, Name: {Name}, Email: {Email}, Role: {Role}, " +
                   $"Salary: ${Salary:F2}, Subjects: {subjectsStr}";
        }

        /// <summary>
        /// Gets a brief teacher summary for display.
        /// </summary>
        public string GetBriefInfo()
        {
            return $"[Teacher] {Name} ({Email}) - Salary: ${Salary:F2}";
        }

        /// <summary>
        /// Validates teacher-specific data.
        /// </summary>
        public override bool IsValid()
        {
            return base.IsValid() && Salary >= 0;
        }
    }
}
