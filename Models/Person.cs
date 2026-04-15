using System;

namespace EducationCentreSystem.Models
{
    /// <summary>
    /// Base class representing a Person in the system.
    /// Implements the base of the class hierarchy with common properties for all user types.
    /// Can be Teacher, Admin, or Student (determined by Role and associated table).
    /// </summary>
    public class Person
    {
        // =====================================================================
        // Properties
        // =====================================================================

        /// <summary>
        /// Unique identifier for the person in the database (Auto-increment primary key).
        /// </summary>
        public int PersonID { get; set; }

        /// <summary>
        /// Full name of the person (2-100 characters).
        /// Validation: Letters and spaces only, not empty.
        /// </summary>
        public string Name { get; set; }

        /// <summary>
        /// Contact telephone number (7-20 characters).
        /// Validation: Numeric format with optional country code prefix.
        /// </summary>
        public string Telephone { get; set; }

        /// <summary>
        /// Email address (unique, 1-100 characters).
        /// Validation: Valid format with @ and domain extension.
        /// </summary>
        public string Email { get; set; }

        /// <summary>
        /// User role/type: "Teacher", "Admin", or "Student".
        /// Determined by which derived table the person is associated with.
        /// </summary>
        public string Role { get; set; }

        /// <summary>
        /// Timestamp when the record was created in the database.
        /// Set automatically by database (GETDATE()).
        /// </summary>
        public DateTime CreatedDate { get; set; }

        /// <summary>
        /// Timestamp when the record was last modified in the database.
        /// Set automatically by database (GETDATE()).
        /// </summary>
        public DateTime ModifiedDate { get; set; }

        // =====================================================================
        // Constructors
        // =====================================================================

        /// <summary>
        /// Default constructor for creating a new Person instance.
        /// Used for user input collection before saving to database.
        /// </summary>
        public Person()
        {
            CreatedDate = DateTime.Now;
            ModifiedDate = DateTime.Now;
        }

        /// <summary>
        /// Parameterized constructor for creating a Person with known values.
        /// Used when loading from database or tests.
        /// </summary>
        public Person(int personId, string name, string telephone, string email, string role, DateTime createdDate, DateTime modifiedDate)
        {
            PersonID = personId;
            Name = name;
            Telephone = telephone;
            Email = email;
            Role = role;
            CreatedDate = createdDate;
            ModifiedDate = modifiedDate;
        }

        // =====================================================================
        // Virtual Methods - Can be overridden by derived classes
        // =====================================================================

        /// <summary>
        /// Gets formatted person information.
        /// Overridden by derived classes (Teacher, Admin, Student) to include role-specific data.
        /// Implements polymorphism - single call returns appropriate information for actual type.
        /// </summary>
        public virtual string GetPersonInfo()
        {
            return $"ID: {PersonID}, Name: {Name}, Email: {Email}, Role: {Role}";
        }

        /// <summary>
        /// Gets a display-friendly string representation of the person.
        /// </summary>
        public override string ToString()
        {
            return GetPersonInfo();
        }

        // =====================================================================
        // Validation Methods
        // =====================================================================

        /// <summary>
        /// Checks if the person's data is valid for database operations.
        /// </summary>
        public virtual bool IsValid()
        {
            return !string.IsNullOrWhiteSpace(Name) &&
                   !string.IsNullOrWhiteSpace(Telephone) &&
                   !string.IsNullOrWhiteSpace(Email) &&
                   !string.IsNullOrWhiteSpace(Role);
        }
    }
}
