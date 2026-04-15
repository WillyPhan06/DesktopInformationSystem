using System;
using System.Collections.Generic;

namespace EducationCentreSystem.Models
{
    /// <summary>
    /// Represents a Student in the system.
    /// Inherits from Person and adds student-specific properties.
    /// Demonstrates inheritance in the OOP hierarchy.
    /// </summary>
    public class Student : Person
    {
        /// <summary>
        /// Unique identifier for the Student record (auto-increment).
        /// Links to the Student table in the database.
        /// </summary>
        public int StudentID { get; set; }

        /// <summary>
        /// List of subjects enrolled by this student.
        /// Loaded from UserSubjects + Subjects tables via join.
        /// Can be unlimited subjects (normalized design).
        /// Students can enroll in 3+ subjects (not limited to old Subject1, Subject2, Subject3).
        /// </summary>
        public List<Subject> Subjects { get; set; }

        // =====================================================================
        // Constructors
        // =====================================================================

        public Student()
        {
            Subjects = new List<Subject>();
            Role = "Student";
        }

        public Student(int personId, string name, string telephone, string email, int studentId)
            : base(personId, name, telephone, email, "Student", DateTime.Now, DateTime.Now)
        {
            StudentID = studentId;
            Subjects = new List<Subject>();
        }

        // =====================================================================
        // Overridden Methods
        // =====================================================================

        /// <summary>
        /// Gets formatted student information including enrolled subjects.
        /// Overrides base Person.GetPersonInfo() to include student-specific data.
        /// Demonstrates polymorphism - calling GetPersonInfo() on Student instance
        /// returns student-specific formatted string.
        /// </summary>
        public override string GetPersonInfo()
        {
            string subjectsStr = Subjects != null && Subjects.Count > 0
                ? string.Join(", ", Subjects.Select(s => s.SubjectName))
                : "No subjects enrolled";

            return $"ID: {PersonID}, Name: {Name}, Email: {Email}, Role: {Role}, " +
                   $"Subjects: {subjectsStr}";
        }

        /// <summary>
        /// Gets a brief student summary for display.
        /// </summary>
        public string GetBriefInfo()
        {
            int subjectCount = Subjects?.Count ?? 0;
            return $"[Student] {Name} ({Email}) - Enrolled in {subjectCount} subject(s)";
        }

        /// <summary>
        /// Validates student data.
        /// </summary>
        public override bool IsValid()
        {
            return base.IsValid();
        }
    }
}
