using System;
using System.Collections.Generic;
using System.Data;
using Microsoft.Data.SqlClient;
using EducationCentreSystem.Models;

namespace EducationCentreSystem.DataAccess
{
    /// <summary>
    /// TeacherDataAccess - Data Access for Teacher-specific data.
    /// Handles all database operations related to the Teacher table.
    /// Works in conjunction with PersonDataAccess for complete teacher information.
    /// Single Responsibility: CRUD operations for Teacher table only.
    /// </summary>
    public class TeacherDataAccess
    {
        // =====================================================================
        // Query Constants
        // =====================================================================

        private const string ADD_TEACHER_QUERY = "INSERT INTO dbo.Teacher (PersonID, Salary) VALUES (@PersonID, @Salary)";
        private const string GET_TEACHER_BY_PERSON_ID_QUERY = "SELECT TeacherID, PersonID, Salary, CreatedDate, ModifiedDate FROM dbo.Teacher WHERE PersonID = @PersonID";
        private const string UPDATE_TEACHER_QUERY = "UPDATE dbo.Teacher SET Salary = @Salary, ModifiedDate = GETDATE() WHERE PersonID = @PersonID";
        private const string DELETE_TEACHER_QUERY = "DELETE FROM dbo.Teacher WHERE PersonID = @PersonID";
        private const string GET_ALL_TEACHERS_QUERY = "SELECT TeacherID, PersonID, Salary, CreatedDate, ModifiedDate FROM dbo.Teacher ORDER BY PersonID ASC";

        // =====================================================================
        // CRUD Operations
        // =====================================================================

        /// <summary>
        /// Adds a new teacher record to the database.
        /// Note: Person record must be created first via PersonDataAccess.
        /// </summary>
        /// <param name="personId">PersonID of the teacher (from Person table)</param>
        /// <param name="salary">Annual salary (must be >= 0)</param>
        /// <returns>Number of rows affected (should be 1)</returns>
        public int AddTeacher(int personId, decimal salary)
        {
            try
            {
                if (personId <= 0)
                    throw new ArgumentException("PersonID must be greater than 0");

                if (salary < 0)
                    throw new ArgumentException("Salary cannot be negative");

                SqlParameter[] parameters = new[]
                {
                    DatabaseHelper.CreateParameter("@PersonID", personId),
                    DatabaseHelper.CreateParameter("@Salary", salary)
                };

                return DatabaseHelper.ExecuteNonQuery(ADD_TEACHER_QUERY, parameters);
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error adding teacher for PersonID {personId}: {ex.Message}");
                throw;
            }
        }

        /// <summary>
        /// Gets teacher data by PersonID.
        /// </summary>
        /// <param name="personId">PersonID to retrieve</param>
        /// <returns>Teacher object if found, null if not found</returns>
        public Teacher GetTeacherByPersonId(int personId)
        {
            try
            {
                if (personId <= 0)
                    throw new ArgumentException("PersonID must be greater than 0");

                SqlParameter[] parameters = new[]
                {
                    DatabaseHelper.CreateParameter("@PersonID", personId)
                };

                DataTable dt = DatabaseHelper.ExecuteQuery(GET_TEACHER_BY_PERSON_ID_QUERY, parameters);

                if (dt.Rows.Count > 0)
                {
                    return MapDataRowToTeacher(dt.Rows[0]);
                }

                return null;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error retrieving teacher for PersonID {personId}: {ex.Message}");
                throw;
            }
        }

        /// <summary>
        /// Updates teacher salary.
        /// Other teacher fields (TeacherID, PersonID) are immutable after creation.
        /// </summary>
        /// <param name="personId">PersonID of teacher to update</param>
        /// <param name="salary">New salary value</param>
        /// <returns>Number of rows affected</returns>
        public int UpdateTeacher(int personId, decimal salary)
        {
            try
            {
                if (personId <= 0)
                    throw new ArgumentException("PersonID must be greater than 0");

                if (salary < 0)
                    throw new ArgumentException("Salary cannot be negative");

                SqlParameter[] parameters = new[]
                {
                    DatabaseHelper.CreateParameter("@PersonID", personId),
                    DatabaseHelper.CreateParameter("@Salary", salary)
                };

                return DatabaseHelper.ExecuteNonQuery(UPDATE_TEACHER_QUERY, parameters);
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error updating teacher for PersonID {personId}: {ex.Message}");
                throw;
            }
        }

        /// <summary>
        /// Gets all teachers from the database.
        /// Does not include subjects - those are in UserSubjects/Subjects tables.
        /// </summary>
        /// <returns>List of all Teacher objects</returns>
        public List<Teacher> GetAllTeachers()
        {
            List<Teacher> teachers = new List<Teacher>();

            try
            {
                DataTable dt = DatabaseHelper.ExecuteQuery(GET_ALL_TEACHERS_QUERY);

                foreach (DataRow row in dt.Rows)
                {
                    teachers.Add(MapDataRowToTeacher(row));
                }

                return teachers;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error retrieving all teachers: {ex.Message}");
                throw;
            }
        }

        // =====================================================================
        // Data Mapping
        // =====================================================================

        /// <summary>
        /// Maps a DataRow to a Teacher object.
        /// Note: Does not load subjects - those come from UserSubjectDataAccess.
        /// </summary>
        private Teacher MapDataRowToTeacher(DataRow row)
        {
            return new Teacher(
                personId: (int)row["PersonID"],
                name: "",  // Populated by PersonDataAccess
                telephone: "",  // Populated by PersonDataAccess
                email: "",  // Populated by PersonDataAccess
                teacherId: (int)row["TeacherID"],
                salary: (decimal)row["Salary"]
            );
        }
    }
}
