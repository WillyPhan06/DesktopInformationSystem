using System;
using System.Collections.Generic;
using System.Data;
using Microsoft.Data.SqlClient;
using EducationCentreSystem.Models;

namespace EducationCentreSystem.DataAccess
{
    /// <summary>
    /// SubjectDataAccess - Data Access for Subject Management.
    /// Handles all database operations related to Subjects table.
    /// Implements case-insensitive subject handling.
    /// Prevents duplicate subjects from being created.
    /// Single Responsibility: CRUD operations for Subjects table only.
    /// </summary>
    public class SubjectDataAccess
    {
        // =====================================================================
        // Query Constants - SQL queries used by this class
        // =====================================================================

        private const string GET_ALL_SUBJECTS_QUERY = "SELECT SubjectID, SubjectName, CreatedDate FROM dbo.Subjects ORDER BY SubjectName ASC";
        private const string GET_SUBJECT_BY_ID_QUERY = "SELECT SubjectID, SubjectName, CreatedDate FROM dbo.Subjects WHERE SubjectID = @SubjectID";
        private const string GET_SUBJECT_BY_NAME_QUERY = "SELECT SubjectID, SubjectName, CreatedDate FROM dbo.Subjects WHERE LOWER(SubjectName) = LOWER(@SubjectName)";
        private const string ADD_SUBJECT_QUERY = "INSERT INTO dbo.Subjects (SubjectName) VALUES (@SubjectName); SELECT SCOPE_IDENTITY();";
        private const string UPDATE_SUBJECT_QUERY = "UPDATE dbo.Subjects SET SubjectName = @NewSubjectName WHERE SubjectID = @SubjectID";
        private const string DELETE_SUBJECT_QUERY = "DELETE FROM dbo.Subjects WHERE SubjectID = @SubjectID";
        private const string CHECK_SUBJECT_EXISTS_QUERY = "SELECT COUNT(*) FROM dbo.Subjects WHERE LOWER(SubjectName) = LOWER(@SubjectName)";

        // =====================================================================
        // CRUD Operations
        // =====================================================================

        /// <summary>
        /// Gets all subjects from the database.
        /// Returns subjects sorted alphabetically by name.
        /// </summary>
        /// <returns>List of all Subject objects</returns>
        public List<Subject> GetAllSubjects()
        {
            List<Subject> subjects = new List<Subject>();

            try
            {
                DataTable dt = DatabaseHelper.ExecuteQuery(GET_ALL_SUBJECTS_QUERY);

                foreach (DataRow row in dt.Rows)
                {
                    subjects.Add(MapDataRowToSubject(row));
                }

                return subjects;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error retrieving all subjects: {ex.Message}");
                throw;
            }
        }

        /// <summary>
        /// Gets a subject by its ID.
        /// </summary>
        /// <param name="subjectId">SubjectID to retrieve</param>
        /// <returns>Subject object if found, null if not found</returns>
        public Subject GetSubjectById(int subjectId)
        {
            try
            {
                SqlParameter[] parameters = new[]
                {
                    DatabaseHelper.CreateParameter("@SubjectID", subjectId)
                };

                DataTable dt = DatabaseHelper.ExecuteQuery(GET_SUBJECT_BY_ID_QUERY, parameters);

                if (dt.Rows.Count > 0)
                {
                    return MapDataRowToSubject(dt.Rows[0]);
                }

                return null;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error retrieving subject by ID {subjectId}: {ex.Message}");
                throw;
            }
        }

        /// <summary>
        /// Gets a subject by its name - CASE-INSENSITIVE.
        /// Important: Uses LOWER() function for case-insensitive matching.
        /// "Mathematics" = "mathematics" = "MATHEMATICS" (all refer to same subject).
        /// </summary>
        /// <param name="subjectName">Name of subject to retrieve</param>
        /// <returns>Subject object if found (case-insensitive), null if not found</returns>
        public Subject GetSubjectByName(string subjectName)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(subjectName))
                    return null;

                SqlParameter[] parameters = new[]
                {
                    DatabaseHelper.CreateParameter("@SubjectName", subjectName.Trim())
                };

                DataTable dt = DatabaseHelper.ExecuteQuery(GET_SUBJECT_BY_NAME_QUERY, parameters);

                if (dt.Rows.Count > 0)
                {
                    return MapDataRowToSubject(dt.Rows[0]);
                }

                return null;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error retrieving subject by name '{subjectName}': {ex.Message}");
                throw;
            }
        }

        /// <summary>
        /// Adds a new subject to the database.
        /// Returns the newly created SubjectID.
        /// Note: Database UNIQUE constraint with case-insensitive collation prevents duplicates.
        /// </summary>
        /// <param name="subjectName">Name of the subject to add</param>
        /// <returns>SubjectID of the newly created subject</returns>
        /// <exception cref="Exception">Throws if subject name is invalid or duplicate</exception>
        public int AddSubject(string subjectName)
        {
            try
            {
                // Validate input
                if (string.IsNullOrWhiteSpace(subjectName))
                    throw new ArgumentException("Subject name cannot be empty");

                if (subjectName.Length > 50)
                    throw new ArgumentException("Subject name cannot exceed 50 characters");

                // Trim whitespace
                subjectName = subjectName.Trim();

                // Check for duplicates (case-insensitive)
                if (SubjectExists(subjectName))
                    throw new Exception($"Subject '{subjectName}' already exists in the database (case-insensitive check)");

                SqlParameter[] parameters = new[]
                {
                    DatabaseHelper.CreateParameter("@SubjectName", subjectName)
                };

                int newSubjectId = (int)DatabaseHelper.ExecuteScalar<int>(ADD_SUBJECT_QUERY, parameters);
                return newSubjectId;
            }
            catch (SqlException ex) when (ex.Number == 2627) // Unique constraint violation
            {
                throw new Exception($"Subject '{subjectName}' already exists in the database", ex);
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error adding subject '{subjectName}': {ex.Message}");
                throw;
            }
        }

        /// <summary>
        /// Gets or creates a subject.
        /// If subject exists (case-insensitive), returns existing subject.
        /// If not found, creates new subject and returns it.
        /// Prevents duplicate subjects from being created.
        /// </summary>
        /// <param name="subjectName">Name of subject</param>
        /// <returns>Existing or newly created Subject object</returns>
        public Subject GetOrCreateSubject(string subjectName)
        {
            try
            {
                // Try to get existing subject (case-insensitive)
                Subject existing = GetSubjectByName(subjectName);
                if (existing != null)
                    return existing;

                // Subject doesn't exist, create it
                int newSubjectId = AddSubject(subjectName);
                return GetSubjectById(newSubjectId);
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error in GetOrCreateSubject for '{subjectName}': {ex.Message}");
                throw;
            }
        }

        /// <summary>
        /// Deletes a subject from the database.
        /// Note: Database FK with CASCADE DELETE automatically removes all UserSubjects assignments.
        /// </summary>
        /// <param name="subjectId">SubjectID to delete</param>
        /// <returns>Number of rows affected (should be 1)</returns>
        public int DeleteSubject(int subjectId)
        {
            try
            {
                SqlParameter[] parameters = new[]
                {
                    DatabaseHelper.CreateParameter("@SubjectID", subjectId)
                };

                return DatabaseHelper.ExecuteNonQuery(DELETE_SUBJECT_QUERY, parameters);
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error deleting subject {subjectId}: {ex.Message}");
                throw;
            }
        }

        /// <summary>
        /// Updates an existing subject's name in the database.
        /// Allows renaming subjects (e.g., "Muth" ? "Math") even when assigned to multiple people.
        /// Validates that new name is not empty and doesn't create a duplicate.
        /// </summary>
        /// <param name="subjectId">SubjectID to update</param>
        /// <param name="newSubjectName">New subject name</param>
        /// <returns>Number of rows affected (should be 1)</returns>
        /// <exception cref="Exception">Throws if subject not found or new name is invalid</exception>
        public int UpdateSubject(int subjectId, string newSubjectName)
        {
            try
            {
                // Validate input
                if (string.IsNullOrWhiteSpace(newSubjectName))
                    throw new ArgumentException("Subject name cannot be empty");

                if (newSubjectName.Length > 50)
                    throw new ArgumentException("Subject name cannot exceed 50 characters");

                newSubjectName = newSubjectName.Trim();

                // Check if subject exists
                Subject existing = GetSubjectById(subjectId);
                if (existing == null)
                    throw new Exception($"Subject with ID {subjectId} not found");

                // Don't allow update if it's the same name (case-insensitive)
                if (existing.SubjectName.Equals(newSubjectName, StringComparison.OrdinalIgnoreCase))
                    throw new Exception($"New subject name is the same as current name: '{existing.SubjectName}'");

                // Check for duplicate (another subject with the new name)
                if (SubjectExists(newSubjectName))
                    throw new Exception($"Subject '{newSubjectName}' already exists in the database (case-insensitive check)");

                SqlParameter[] parameters = new[]
                {
                    DatabaseHelper.CreateParameter("@SubjectID", subjectId),
                    DatabaseHelper.CreateParameter("@NewSubjectName", newSubjectName)
                };

                return DatabaseHelper.ExecuteNonQuery(UPDATE_SUBJECT_QUERY, parameters);
            }
            catch (SqlException ex) when (ex.Number == 2627) // Unique constraint violation
            {
                throw new Exception($"Subject name update failed: A subject with that name already exists", ex);
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error updating subject {subjectId}: {ex.Message}");
                throw;
            }
        }


        // =====================================================================
        // Utility Methods
        // =====================================================================

        /// <summary>
        /// Checks if a subject exists in the database (case-insensitive).
        /// Used for duplicate detection before adding new subjects.
        /// </summary>
        /// <param name="subjectName">Name to check</param>
        /// <returns>True if subject exists (case-insensitive), false otherwise</returns>
        public bool SubjectExists(string subjectName)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(subjectName))
                    return false;

                SqlParameter[] parameters = new[]
                {
                    DatabaseHelper.CreateParameter("@SubjectName", subjectName.Trim())
                };

                int count = DatabaseHelper.ExecuteScalar<int>(CHECK_SUBJECT_EXISTS_QUERY, parameters);
                return count > 0;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error checking subject existence for '{subjectName}': {ex.Message}");
                throw;
            }
        }

        /// <summary>
        /// Searches for subjects matching a search term.
        /// Case-insensitive search using LIKE operator.
        /// </summary>
        /// <param name="searchTerm">Search term (partial subject name)</param>
        /// <returns>List of matching subjects</returns>
        public List<Subject> SearchSubjects(string searchTerm)
        {
            List<Subject> results = new List<Subject>();

            try
            {
                if (string.IsNullOrWhiteSpace(searchTerm))
                    return GetAllSubjects();

                string query = $"SELECT SubjectID, SubjectName, CreatedDate FROM dbo.Subjects WHERE LOWER(SubjectName) LIKE LOWER(@SearchTerm) ORDER BY SubjectName ASC";
                
                SqlParameter[] parameters = new[]
                {
                    DatabaseHelper.CreateParameter("@SearchTerm", $"%{searchTerm.Trim()}%")
                };

                DataTable dt = DatabaseHelper.ExecuteQuery(query, parameters);

                foreach (DataRow row in dt.Rows)
                {
                    results.Add(MapDataRowToSubject(row));
                }

                return results;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error searching subjects for '{searchTerm}': {ex.Message}");
                throw;
            }
        }

        // =====================================================================
        // Data Mapping - Convert DataRow to Subject object
        // =====================================================================

        /// <summary>
        /// Maps a DataRow from database query to a Subject object.
        /// Private helper method used by all query methods.
        /// </summary>
        private Subject MapDataRowToSubject(DataRow row)
        {
            return new Subject(
                subjectId: (int)row["SubjectID"],
                subjectName: row["SubjectName"].ToString(),
                createdDate: (DateTime)row["CreatedDate"]
            );
        }
    }
}
