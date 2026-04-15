using System;
using System.Collections.Generic;
using System.Data;
using Microsoft.Data.SqlClient;
using EducationCentreSystem.Models;

namespace EducationCentreSystem.DataAccess
{
    /// <summary>
    /// UserSubjectDataAccess - Data Access for User-Subject mapping.
    /// Handles all database operations related to the UserSubjects junction table.
    /// Manages many-to-many relationships between People and Subjects.
    /// Enables unlimited subjects per user (not limited to 2 or 3).
    /// Single Responsibility: CRUD operations for UserSubjects table only.
    /// </summary>
    public class UserSubjectDataAccess
    {
        // =====================================================================
        // Query Constants
        // =====================================================================

        private const string ASSIGN_SUBJECT_QUERY = "INSERT INTO dbo.UserSubjects (PersonID, SubjectID) VALUES (@PersonID, @SubjectID)";
        private const string REMOVE_SUBJECT_QUERY = "DELETE FROM dbo.UserSubjects WHERE PersonID = @PersonID AND SubjectID = @SubjectID";
        private const string GET_USER_SUBJECTS_QUERY = "SELECT us.SubjectID, s.SubjectName, us.CreatedDate FROM dbo.UserSubjects us INNER JOIN dbo.Subjects s ON us.SubjectID = s.SubjectID WHERE us.PersonID = @PersonID ORDER BY s.SubjectName ASC";
        private const string GET_USERS_FOR_SUBJECT_QUERY = "SELECT us.PersonID, p.Name, p.Role, us.CreatedDate FROM dbo.UserSubjects us INNER JOIN dbo.Subjects s ON us.SubjectID = s.SubjectID INNER JOIN dbo.Person p ON us.PersonID = p.PersonID WHERE s.SubjectID = @SubjectID ORDER BY p.Name ASC";
        private const string CHECK_ASSIGNMENT_EXISTS_QUERY = "SELECT COUNT(*) FROM dbo.UserSubjects WHERE PersonID = @PersonID AND SubjectID = @SubjectID";
        private const string GET_ALL_USER_SUBJECTS_QUERY = "SELECT PersonID, SubjectID, CreatedDate FROM dbo.UserSubjects ORDER BY PersonID ASC, SubjectID ASC";

        // =====================================================================
        // CRUD Operations
        // =====================================================================

        /// <summary>
        /// Assigns a subject to a user (Teacher or Student).
        /// Creates a new row in the UserSubjects junction table.
        /// Prevents duplicate assignments (composite PK).
        /// </summary>
        /// <param name="personId">PersonID of user (Teacher or Student)</param>
        /// <param name="subjectId">SubjectID to assign</param>
        /// <returns>Number of rows affected (should be 1)</returns>
        public int AssignSubjectToUser(int personId, int subjectId)
        {
            try
            {
                if (personId <= 0)
                    throw new ArgumentException("PersonID must be greater than 0");

                if (subjectId <= 0)
                    throw new ArgumentException("SubjectID must be greater than 0");

                // Check for duplicate assignment (prevent if it exists)
                if (CheckSubjectAssignment(personId, subjectId))
                    throw new Exception($"Subject {subjectId} is already assigned to user {personId}");

                SqlParameter[] parameters = new[]
                {
                    DatabaseHelper.CreateParameter("@PersonID", personId),
                    DatabaseHelper.CreateParameter("@SubjectID", subjectId)
                };

                return DatabaseHelper.ExecuteNonQuery(ASSIGN_SUBJECT_QUERY, parameters);
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error assigning subject {subjectId} to user {personId}: {ex.Message}");
                throw;
            }
        }

        /// <summary>
        /// Removes a subject assignment from a user.
        /// Deletes a row from the UserSubjects junction table.
        /// </summary>
        /// <param name="personId">PersonID of user</param>
        /// <param name="subjectId">SubjectID to remove</param>
        /// <returns>Number of rows affected</returns>
        public int RemoveSubjectFromUser(int personId, int subjectId)
        {
            try
            {
                if (personId <= 0)
                    throw new ArgumentException("PersonID must be greater than 0");

                if (subjectId <= 0)
                    throw new ArgumentException("SubjectID must be greater than 0");

                SqlParameter[] parameters = new[]
                {
                    DatabaseHelper.CreateParameter("@PersonID", personId),
                    DatabaseHelper.CreateParameter("@SubjectID", subjectId)
                };

                return DatabaseHelper.ExecuteNonQuery(REMOVE_SUBJECT_QUERY, parameters);
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error removing subject {subjectId} from user {personId}: {ex.Message}");
                throw;
            }
        }

        /// <summary>
        /// Gets all subjects assigned to a specific user.
        /// Used to load subjects for a Teacher or Student.
        /// Returns list of Subject objects ordered by name.
        /// </summary>
        /// <param name="personId">PersonID to get subjects for</param>
        /// <returns>List of Subject objects</returns>
        public List<Subject> GetUserSubjects(int personId)
        {
            List<Subject> subjects = new List<Subject>();

            try
            {
                if (personId <= 0)
                    throw new ArgumentException("PersonID must be greater than 0");

                SqlParameter[] parameters = new[]
                {
                    DatabaseHelper.CreateParameter("@PersonID", personId)
                };

                DataTable dt = DatabaseHelper.ExecuteQuery(GET_USER_SUBJECTS_QUERY, parameters);

                foreach (DataRow row in dt.Rows)
                {
                    subjects.Add(new Subject(
                        subjectId: (int)row["SubjectID"],
                        subjectName: row["SubjectName"].ToString(),
                        createdDate: (DateTime)row["CreatedDate"]
                    ));
                }

                return subjects;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error retrieving subjects for user {personId}: {ex.Message}");
                throw;
            }
        }

        /// <summary>
        /// Gets all users (Teachers or Students) assigned to a specific subject.
        /// Returns list of Person objects with their role information.
        /// </summary>
        /// <param name="subjectId">SubjectID to get users for</param>
        /// <returns>List of Person objects</returns>
        public List<Person> GetUsersForSubject(int subjectId)
        {
            List<Person> users = new List<Person>();

            try
            {
                if (subjectId <= 0)
                    throw new ArgumentException("SubjectID must be greater than 0");

                SqlParameter[] parameters = new[]
                {
                    DatabaseHelper.CreateParameter("@SubjectID", subjectId)
                };

                DataTable dt = DatabaseHelper.ExecuteQuery(GET_USERS_FOR_SUBJECT_QUERY, parameters);

                foreach (DataRow row in dt.Rows)
                {
                    users.Add(new Person(
                        personId: (int)row["PersonID"],
                        name: row["Name"].ToString(),
                        telephone: "",  // Not loaded in this query
                        email: "",  // Not loaded in this query
                        role: row["Role"].ToString(),
                        createdDate: (DateTime)row["CreatedDate"],
                        modifiedDate: DateTime.Now
                    ));
                }

                return users;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error retrieving users for subject {subjectId}: {ex.Message}");
                throw;
            }
        }

        /// <summary>
        /// Gets all user-subject assignments from the database.
        /// </summary>
        /// <returns>List of all UserSubject objects</returns>
        public List<UserSubject> GetAllUserSubjects()
        {
            List<UserSubject> assignments = new List<UserSubject>();

            try
            {
                DataTable dt = DatabaseHelper.ExecuteQuery(GET_ALL_USER_SUBJECTS_QUERY);

                foreach (DataRow row in dt.Rows)
                {
                    assignments.Add(new UserSubject(
                        personId: (int)row["PersonID"],
                        subjectId: (int)row["SubjectID"],
                        createdDate: (DateTime)row["CreatedDate"]
                    ));
                }

                return assignments;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error retrieving all user-subject assignments: {ex.Message}");
                throw;
            }
        }

        // =====================================================================
        // Utility Methods
        // =====================================================================

        /// <summary>
        /// Checks if a specific subject is already assigned to a user.
        /// Used to prevent duplicate assignments.
        /// Composite PK (PersonID, SubjectID) in database prevents duplicates,
        /// but this method provides early detection.
        /// </summary>
        /// <param name="personId">PersonID to check</param>
        /// <param name="subjectId">SubjectID to check</param>
        /// <returns>True if assignment exists, false otherwise</returns>
        public bool CheckSubjectAssignment(int personId, int subjectId)
        {
            try
            {
                if (personId <= 0 || subjectId <= 0)
                    return false;

                SqlParameter[] parameters = new[]
                {
                    DatabaseHelper.CreateParameter("@PersonID", personId),
                    DatabaseHelper.CreateParameter("@SubjectID", subjectId)
                };

                int count = DatabaseHelper.ExecuteScalar<int>(CHECK_ASSIGNMENT_EXISTS_QUERY, parameters);
                return count > 0;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error checking subject assignment: {ex.Message}");
                throw;
            }
        }

        /// <summary>
        /// Gets count of users assigned to a specific subject.
        /// Useful for display purposes.
        /// </summary>
        /// <param name="subjectId">SubjectID to count</param>
        /// <returns>Number of users assigned to subject</returns>
        public int GetSubjectUserCount(int subjectId)
        {
            try
            {
                if (subjectId <= 0)
                    throw new ArgumentException("SubjectID must be greater than 0");

                string query = "SELECT COUNT(*) FROM dbo.UserSubjects WHERE SubjectID = @SubjectID";
                SqlParameter[] parameters = new[]
                {
                    DatabaseHelper.CreateParameter("@SubjectID", subjectId)
                };

                return DatabaseHelper.ExecuteScalar<int>(query, parameters);
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error getting user count for subject {subjectId}: {ex.Message}");
                throw;
            }
        }

        /// <summary>
        /// Gets count of subjects assigned to a specific user.
        /// Useful for validation and display purposes.
        /// </summary>
        /// <param name="personId">PersonID to count</param>
        /// <returns>Number of subjects assigned to user</returns>
        public int GetUserSubjectCount(int personId)
        {
            try
            {
                if (personId <= 0)
                    throw new ArgumentException("PersonID must be greater than 0");

                string query = "SELECT COUNT(*) FROM dbo.UserSubjects WHERE PersonID = @PersonID";
                SqlParameter[] parameters = new[]
                {
                    DatabaseHelper.CreateParameter("@PersonID", personId)
                };

                return DatabaseHelper.ExecuteScalar<int>(query, parameters);
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error getting subject count for user {personId}: {ex.Message}");
                throw;
            }
        }
    }
}
