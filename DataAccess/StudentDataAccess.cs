using System;
using System.Collections.Generic;
using System.Data;
using Microsoft.Data.SqlClient;
using EducationCentreSystem.Models;

namespace EducationCentreSystem.DataAccess
{
    /// <summary>
    /// StudentDataAccess - Data Access for Student-specific data.
    /// Handles all database operations related to the Student table.
    /// Works in conjunction with PersonDataAccess for complete student information.
    /// Single Responsibility: CRUD operations for Student table only.
    /// </summary>
    public class StudentDataAccess
    {
        // =====================================================================
        // Query Constants
        // =====================================================================

        private const string ADD_STUDENT_QUERY = "INSERT INTO dbo.Student (PersonID) VALUES (@PersonID)";
        private const string GET_STUDENT_BY_PERSON_ID_QUERY = "SELECT StudentID, PersonID, CreatedDate, ModifiedDate FROM dbo.Student WHERE PersonID = @PersonID";
        private const string GET_ALL_STUDENTS_QUERY = "SELECT StudentID, PersonID, CreatedDate, ModifiedDate FROM dbo.Student ORDER BY PersonID ASC";

        // =====================================================================
        // CRUD Operations
        // =====================================================================

        /// <summary>
        /// Adds a new student record to the database.
        /// Note: Person record must be created first via PersonDataAccess.
        /// Student table has minimal data - subjects are stored in UserSubjects table.
        /// </summary>
        /// <param name="personId">PersonID of the student (from Person table)</param>
        /// <returns>Number of rows affected (should be 1)</returns>
        public int AddStudent(int personId)
        {
            try
            {
                if (personId <= 0)
                    throw new ArgumentException("PersonID must be greater than 0");

                SqlParameter[] parameters = new[]
                {
                    DatabaseHelper.CreateParameter("@PersonID", personId)
                };

                return DatabaseHelper.ExecuteNonQuery(ADD_STUDENT_QUERY, parameters);
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error adding student for PersonID {personId}: {ex.Message}");
                throw;
            }
        }

        /// <summary>
        /// Gets student data by PersonID.
        /// </summary>
        /// <param name="personId">PersonID to retrieve</param>
        /// <returns>Student object if found, null if not found</returns>
        public Student GetStudentByPersonId(int personId)
        {
            try
            {
                if (personId <= 0)
                    throw new ArgumentException("PersonID must be greater than 0");

                SqlParameter[] parameters = new[]
                {
                    DatabaseHelper.CreateParameter("@PersonID", personId)
                };

                DataTable dt = DatabaseHelper.ExecuteQuery(GET_STUDENT_BY_PERSON_ID_QUERY, parameters);

                if (dt.Rows.Count > 0)
                {
                    return MapDataRowToStudent(dt.Rows[0]);
                }

                return null;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error retrieving student for PersonID {personId}: {ex.Message}");
                throw;
            }
        }

        /// <summary>
        /// Gets all students from the database.
        /// Does not include subjects - those are in UserSubjects/Subjects tables.
        /// </summary>
        /// <returns>List of all Student objects</returns>
        public List<Student> GetAllStudents()
        {
            List<Student> students = new List<Student>();

            try
            {
                DataTable dt = DatabaseHelper.ExecuteQuery(GET_ALL_STUDENTS_QUERY);

                foreach (DataRow row in dt.Rows)
                {
                    students.Add(MapDataRowToStudent(row));
                }

                return students;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error retrieving all students: {ex.Message}");
                throw;
            }
        }

        // =====================================================================
        // Data Mapping
        // =====================================================================

        /// <summary>
        /// Maps a DataRow to a Student object.
        /// Note: Does not load subjects - those come from UserSubjectDataAccess.
        /// </summary>
        private Student MapDataRowToStudent(DataRow row)
        {
            return new Student(
                personId: (int)row["PersonID"],
                name: "",  // Populated by PersonDataAccess
                telephone: "",  // Populated by PersonDataAccess
                email: "",  // Populated by PersonDataAccess
                studentId: (int)row["StudentID"]
            );
        }
    }
}
