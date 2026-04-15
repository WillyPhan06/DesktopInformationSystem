using System;

namespace EducationCentreSystem.Models
{
    /// <summary>
    /// Represents an Administrator in the system.
    /// Inherits from Person and adds admin-specific properties.
    /// Demonstrates inheritance in the OOP hierarchy.
    /// </summary>
    public class Admin : Person
    {
        /// <summary>
        /// Unique identifier for the Admin record (auto-increment).
        /// Links to the Admin table in the database.
        /// </summary>
        public int AdminID { get; set; }

        /// <summary>
        /// Annual salary of the administrator.
        /// Validation: Must be non-negative (>= 0).
        /// Data type: DECIMAL(10,2) in database.
        /// </summary>
        public decimal Salary { get; set; }

        /// <summary>
        /// Type of employment: "Full-time" or "Part-time".
        /// Validation: Must be one of the two allowed values.
        /// </summary>
        public string EmploymentType { get; set; }

        /// <summary>
        /// Hours worked per week.
        /// Validation: Must be greater than 0 and less than or equal to 40.
        /// Data type: DECIMAL(5,2) in database.
        /// </summary>
        public decimal WorkingHours { get; set; }

        // =====================================================================
        // Constructors
        // =====================================================================

        public Admin()
        {
            Role = "Admin";
        }

        public Admin(int personId, string name, string telephone, string email,
                    int adminId, decimal salary, string employmentType, decimal workingHours)
            : base(personId, name, telephone, email, "Admin", DateTime.Now, DateTime.Now)
        {
            AdminID = adminId;
            Salary = salary;
            EmploymentType = employmentType;
            WorkingHours = workingHours;
        }

        // =====================================================================
        // Overridden Methods
        // =====================================================================

        /// <summary>
        /// Gets formatted admin information including employment details.
        /// Overrides base Person.GetPersonInfo() to include admin-specific data.
        /// Demonstrates polymorphism.
        /// </summary>
        public override string GetPersonInfo()
        {
            return $"ID: {PersonID}, Name: {Name}, Email: {Email}, Role: {Role}, " +
                   $"Salary: ${Salary:F2}, Employment: {EmploymentType}, Hours: {WorkingHours}";
        }

        /// <summary>
        /// Gets a brief admin summary for display.
        /// </summary>
        public string GetBriefInfo()
        {
            return $"[Admin] {Name} ({Email}) - {EmploymentType}, {WorkingHours}hrs/week";
        }

        /// <summary>
        /// Validates admin-specific data.
        /// </summary>
        public override bool IsValid()
        {
            return base.IsValid() &&
                   Salary >= 0 &&
                   (EmploymentType == "Full-time" || EmploymentType == "Part-time") &&
                   WorkingHours > 0 && WorkingHours <= 40;
        }
    }
}
