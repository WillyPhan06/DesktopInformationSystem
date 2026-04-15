using System;
using System.Collections.Generic;
using System.Data;
using Microsoft.Data.SqlClient;
using EducationCentreSystem.Models;

namespace EducationCentreSystem.DataAccess
{
    /// <summary>
    /// AdminDataAccess - Data Access for Admin-specific data.
    /// Handles all database operations related to the Admin table.
    /// Works in conjunction with PersonDataAccess for complete admin information.
    /// Single Responsibility: CRUD operations for Admin table only.
    /// </summary>
    public class AdminDataAccess
    {
        // =====================================================================
        // Query Constants
        // =====================================================================

        private const string ADD_ADMIN_QUERY = "INSERT INTO dbo.Admin (PersonID, Salary, EmploymentType, WorkingHours) VALUES (@PersonID, @Salary, @EmploymentType, @WorkingHours)";
        private const string GET_ADMIN_BY_PERSON_ID_QUERY = "SELECT AdminID, PersonID, Salary, EmploymentType, WorkingHours, CreatedDate, ModifiedDate FROM dbo.Admin WHERE PersonID = @PersonID";
        private const string UPDATE_ADMIN_QUERY = "UPDATE dbo.Admin SET Salary = @Salary, EmploymentType = @EmploymentType, WorkingHours = @WorkingHours, ModifiedDate = GETDATE() WHERE PersonID = @PersonID";
        private const string GET_ALL_ADMINS_QUERY = "SELECT AdminID, PersonID, Salary, EmploymentType, WorkingHours, CreatedDate, ModifiedDate FROM dbo.Admin ORDER BY PersonID ASC";

        // =====================================================================
        // CRUD Operations
        // =====================================================================

        /// <summary>
        /// Adds a new admin record to the database.
        /// Note: Person record must be created first via PersonDataAccess.
        /// </summary>
        /// <param name="personId">PersonID of the admin (from Person table)</param>
        /// <param name="salary">Annual salary (must be >= 0)</param>
        /// <param name="employmentType">"Full-time" or "Part-time"</param>
        /// <param name="workingHours">Hours per week (must be > 0 and <= 40)</param>
        /// <returns>Number of rows affected (should be 1)</returns>
        public int AddAdmin(int personId, decimal salary, string employmentType, decimal workingHours)
        {
            try
            {
                ValidateAdminData(personId, salary, employmentType, workingHours);

                SqlParameter[] parameters = new[]
                {
                    DatabaseHelper.CreateParameter("@PersonID", personId),
                    DatabaseHelper.CreateParameter("@Salary", salary),
                    DatabaseHelper.CreateParameter("@EmploymentType", employmentType),
                    DatabaseHelper.CreateParameter("@WorkingHours", workingHours)
                };

                return DatabaseHelper.ExecuteNonQuery(ADD_ADMIN_QUERY, parameters);
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error adding admin for PersonID {personId}: {ex.Message}");
                throw;
            }
        }

        /// <summary>
        /// Gets admin data by PersonID.
        /// </summary>
        /// <param name="personId">PersonID to retrieve</param>
        /// <returns>Admin object if found, null if not found</returns>
        public Admin GetAdminByPersonId(int personId)
        {
            try
            {
                if (personId <= 0)
                    throw new ArgumentException("PersonID must be greater than 0");

                SqlParameter[] parameters = new[]
                {
                    DatabaseHelper.CreateParameter("@PersonID", personId)
                };

                DataTable dt = DatabaseHelper.ExecuteQuery(GET_ADMIN_BY_PERSON_ID_QUERY, parameters);

                if (dt.Rows.Count > 0)
                {
                    return MapDataRowToAdmin(dt.Rows[0]);
                }

                return null;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error retrieving admin for PersonID {personId}: {ex.Message}");
                throw;
            }
        }

        /// <summary>
        /// Updates admin information.
        /// Can update salary, employment type, and working hours.
        /// AdminID and PersonID are immutable.
        /// </summary>
        /// <param name="personId">PersonID of admin to update</param>
        /// <param name="salary">New salary</param>
        /// <param name="employmentType">New employment type</param>
        /// <param name="workingHours">New working hours</param>
        /// <returns>Number of rows affected</returns>
        public int UpdateAdmin(int personId, decimal salary, string employmentType, decimal workingHours)
        {
            try
            {
                ValidateAdminData(personId, salary, employmentType, workingHours);

                SqlParameter[] parameters = new[]
                {
                    DatabaseHelper.CreateParameter("@PersonID", personId),
                    DatabaseHelper.CreateParameter("@Salary", salary),
                    DatabaseHelper.CreateParameter("@EmploymentType", employmentType),
                    DatabaseHelper.CreateParameter("@WorkingHours", workingHours)
                };

                return DatabaseHelper.ExecuteNonQuery(UPDATE_ADMIN_QUERY, parameters);
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error updating admin for PersonID {personId}: {ex.Message}");
                throw;
            }
        }

        /// <summary>
        /// Gets all admins from the database.
        /// </summary>
        /// <returns>List of all Admin objects</returns>
        public List<Admin> GetAllAdmins()
        {
            List<Admin> admins = new List<Admin>();

            try
            {
                DataTable dt = DatabaseHelper.ExecuteQuery(GET_ALL_ADMINS_QUERY);

                foreach (DataRow row in dt.Rows)
                {
                    admins.Add(MapDataRowToAdmin(row));
                }

                return admins;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error retrieving all admins: {ex.Message}");
                throw;
            }
        }

        // =====================================================================
        // Validation
        // =====================================================================

        /// <summary>
        /// Validates admin-specific data.
        /// Checks constraints from the database schema.
        /// </summary>
        private void ValidateAdminData(int personId, decimal salary, string employmentType, decimal workingHours)
        {
            if (personId <= 0)
                throw new ArgumentException("PersonID must be greater than 0");

            if (salary < 0)
                throw new ArgumentException("Salary cannot be negative");

            if (string.IsNullOrWhiteSpace(employmentType))
                throw new ArgumentException("Employment type cannot be empty");

            if (employmentType != "Full-time" && employmentType != "Part-time")
                throw new ArgumentException("Employment type must be 'Full-time' or 'Part-time'");

            if (workingHours <= 0 || workingHours > 40)
                throw new ArgumentException("Working hours must be greater than 0 and not exceed 40");
        }

        // =====================================================================
        // Data Mapping
        // =====================================================================

        /// <summary>
        /// Maps a DataRow to an Admin object.
        /// </summary>
        private Admin MapDataRowToAdmin(DataRow row)
        {
            return new Admin(
                personId: (int)row["PersonID"],
                name: "",  // Populated by PersonDataAccess
                telephone: "",  // Populated by PersonDataAccess
                email: "",  // Populated by PersonDataAccess
                adminId: (int)row["AdminID"],
                salary: (decimal)row["Salary"],
                employmentType: row["EmploymentType"].ToString(),
                workingHours: (decimal)row["WorkingHours"]
            );
        }
    }
}
