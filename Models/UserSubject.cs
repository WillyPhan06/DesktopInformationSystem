using System;

namespace EducationCentreSystem.Models
{
    /// <summary>
    /// Represents a User-Subject assignment (junction table).
    /// Enables many-to-many relationship between People and Subjects.
    /// Allows unlimited subjects per user (no hard limit like old Subject1/2/3).
    /// Composite primary key (PersonID, SubjectID) prevents duplicate assignments.
    /// </summary>
    public class UserSubject
    {
        /// <summary>
        /// PersonID - References the Person table.
        /// Part of composite primary key.
        /// Links to a Teacher or Student (via Role).
        /// Cascade delete: Deleting person removes all their subject assignments.
        /// </summary>
        public int PersonID { get; set; }

        /// <summary>
        /// SubjectID - References the Subjects table.
        /// Part of composite primary key.
        /// Identifies which subject is assigned to the person.
        /// Cascade delete: Deleting subject removes all assignments.
        /// </summary>
        public int SubjectID { get; set; }

        /// <summary>
        /// Timestamp when the assignment was created.
        /// Set automatically by database (GETDATE()).
        /// </summary>
        public DateTime CreatedDate { get; set; }

        // =====================================================================
        // Navigation Properties (for easier object loading from database)
        // =====================================================================

        /// <summary>
        /// Related Person object (optional, loaded when needed).
        /// Used when loading UserSubject with complete person details.
        /// </summary>
        public Person Person { get; set; }

        /// <summary>
        /// Related Subject object (optional, loaded when needed).
        /// Used when loading UserSubject with complete subject details.
        /// </summary>
        public Subject Subject { get; set; }

        // =====================================================================
        // Constructors
        // =====================================================================

        public UserSubject()
        {
            CreatedDate = DateTime.Now;
        }

        public UserSubject(int personId, int subjectId)
        {
            PersonID = personId;
            SubjectID = subjectId;
            CreatedDate = DateTime.Now;
        }

        public UserSubject(int personId, int subjectId, DateTime createdDate)
        {
            PersonID = personId;
            SubjectID = subjectId;
            CreatedDate = createdDate;
        }

        // =====================================================================
        // Methods
        // =====================================================================

        /// <summary>
        /// Gets formatted user-subject assignment information.
        /// </summary>
        public string GetAssignmentInfo()
        {
            string personName = Person?.Name ?? "Unknown";
            string subjectName = Subject?.SubjectName ?? "Unknown";
            return $"Person: {personName} ({PersonID}) -> Subject: {subjectName} ({SubjectID})";
        }

        /// <summary>
        /// Gets display-friendly string representation.
        /// </summary>
        public override string ToString()
        {
            return $"PersonID: {PersonID}, SubjectID: {SubjectID}";
        }

        /// <summary>
        /// Validates user-subject assignment data.
        /// </summary>
        public bool IsValid()
        {
            return PersonID > 0 && SubjectID > 0;
        }
    }
}
