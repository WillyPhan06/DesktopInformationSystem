using System;

namespace EducationCentreSystem.Models
{
    /// <summary>
    /// Represents a Subject in the Education Centre system.
    /// Normalized design: All subjects stored in a single Subjects table.
    /// Case-insensitive: "Mathematics" = "mathematics" = "MATHEMATICS" (same subject).
    /// Prevents duplicates and enables unlimited subjects per user.
    /// </summary>
    public class Subject
    {
        /// <summary>
        /// Unique identifier for the subject (auto-increment).
        /// Primary key in the Subjects table.
        /// </summary>
        public int SubjectID { get; set; }

        /// <summary>
        /// Name of the subject (1-50 characters).
        /// Validation: Not empty, max 50 characters.
        /// Case-insensitive: Database collation ensures "Math" = "math".
        /// Unique constraint prevents duplicates.
        /// </summary>
        public string SubjectName { get; set; }

        /// <summary>
        /// Timestamp when the subject was created in the database.
        /// Set automatically by database (GETDATE()).
        /// </summary>
        public DateTime CreatedDate { get; set; }

        // =====================================================================
        // Constructors
        // =====================================================================

        public Subject()
        {
            CreatedDate = DateTime.Now;
        }

        public Subject(int subjectId, string subjectName)
        {
            SubjectID = subjectId;
            SubjectName = subjectName;
            CreatedDate = DateTime.Now;
        }

        public Subject(int subjectId, string subjectName, DateTime createdDate)
        {
            SubjectID = subjectId;
            SubjectName = subjectName;
            CreatedDate = createdDate;
        }

        // =====================================================================
        // Methods
        // =====================================================================

        /// <summary>
        /// Gets formatted subject information.
        /// </summary>
        public string GetSubjectInfo()
        {
            return $"ID: {SubjectID}, Name: {SubjectName}";
        }

        /// <summary>
        /// Gets display-friendly string representation.
        /// </summary>
        public override string ToString()
        {
            return SubjectName;
        }

        /// <summary>
        /// Checks if two subjects are the same (case-insensitive).
        /// Used for duplicate detection and case-insensitive matching.
        /// </summary>
        public bool IsSameAs(string otherSubjectName)
        {
            return string.Equals(this.SubjectName, otherSubjectName, StringComparison.OrdinalIgnoreCase);
        }

        /// <summary>
        /// Validates subject data.
        /// </summary>
        public bool IsValid()
        {
            return !string.IsNullOrWhiteSpace(SubjectName) &&
                   SubjectName.Length > 0 && SubjectName.Length <= 50;
        }
    }
}
