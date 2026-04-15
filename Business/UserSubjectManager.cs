using System;
using System.Collections.Generic;
using System.Linq;
using EducationCentreSystem.DataAccess;
using EducationCentreSystem.Models;

namespace EducationCentreSystem.Business
{
    /// <summary>
    /// UserSubjectManager - Business logic for user-subject assignments.
    /// Orchestrates UserSubjectDataAccess and SubjectManager calls.
    /// Manages the many-to-many relationship between users and subjects.
    /// Handles case-insensitive subject matching and duplicate prevention.
    /// Single Responsibility: User-subject assignment business logic.
    /// </summary>
    public class UserSubjectManager
    {
        // =====================================================================
        // Dependencies - Data Access and Business Layer
        // =====================================================================

        private readonly UserSubjectDataAccess _userSubjectDataAccess;
        private readonly SubjectManager _subjectManager;

        /// <summary>
        /// Constructor - Injects dependencies.
        /// </summary>
        public UserSubjectManager()
        {
            _userSubjectDataAccess = new UserSubjectDataAccess();
            _subjectManager = new SubjectManager();
        }

        // =====================================================================
        // Public Methods - Subject Assignment
        // =====================================================================

        /// <summary>
        /// Assigns a subject to a user (Teacher or Student).
        /// Creates entry in UserSubjects junction table.
        /// Prevents duplicate assignments.
        /// </summary>
        /// <param name="personId">PersonID of user (Teacher or Student)</param>
        /// <param name="subjectId">SubjectID to assign</param>
        /// <returns>True if assignment successful, false if already assigned</returns>
        /// <exception cref="ArgumentException">Throws if IDs invalid or user/subject not found</exception>
        public bool AssignSubjectToUser(int personId, int subjectId)
        {
            try
            {
                if (personId <= 0)
                    throw new ArgumentException("PersonID must be greater than 0");

                if (subjectId <= 0)
                    throw new ArgumentException("SubjectID must be greater than 0");

                // Check if already assigned (prevent duplicate)
                if (_userSubjectDataAccess.CheckSubjectAssignment(personId, subjectId))
                    return false;

                // Assign subject to user
                int rowsAffected = _userSubjectDataAccess.AssignSubjectToUser(personId, subjectId);
                return rowsAffected > 0;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error assigning subject {subjectId} to user {personId}: {ex.Message}");
                throw;
            }
        }

        /// <summary>
        /// Assigns multiple subjects to a user (Teacher or Student).
        /// Creates new UserSubjects entries for each subject.
        /// Handles subject names case-insensitively.
        /// Creates new subjects if they don't exist.
        /// </summary>
        /// <param name="personId">PersonID of user</param>
        /// <param name="subjectNames">List of subject names to assign</param>
        /// <returns>List of newly assigned Subject objects</returns>
        public List<Subject> AssignSubjectsToUser(int personId, List<string> subjectNames)
        {
            try
            {
                if (personId <= 0)
                    throw new ArgumentException("PersonID must be greater than 0");

                if (subjectNames == null || subjectNames.Count == 0)
                    throw new ArgumentException("Subject list cannot be empty");

                // Validate subject list
                var validationResult = _subjectManager.ValidateSubjectList(subjectNames);
                if (!validationResult.IsValid)
                    throw new ArgumentException(validationResult.ErrorMessage);

                // Check subject limits based on user role
                List<Subject> currentSubjects = GetUserSubjects(personId);
                int totalSubjectsAfterAdd = currentSubjects.Count + subjectNames.Count;

                // Get user to determine role
                var personDataAccess = new PersonDataAccess();
                var person = personDataAccess.GetPersonById(personId);
                
                if (person != null)
                {
                    // Teachers: max 2 subjects
                    if (person.Role == "Teacher" && totalSubjectsAfterAdd > 2)
                        throw new ArgumentException($"Teachers can have at most 2 subjects. Current: {currentSubjects.Count}, Trying to add: {subjectNames.Count}");
                    
                    // Students: max 3 subjects
                    if (person.Role == "Student" && totalSubjectsAfterAdd > 3)
                        throw new ArgumentException($"Students can have at most 3 subjects. Current: {currentSubjects.Count}, Trying to add: {subjectNames.Count}");
                }

                List<Subject> assignedSubjects = new List<Subject>();

                // Assign each subject (case-insensitive handling)
                foreach (var subjectName in subjectNames)
                {
                    // Get or create subject (case-insensitive)
                    Subject subject = _subjectManager.GetOrCreateSubject(subjectName);

                    // Assign to user (avoid duplicates)
                    if (!_userSubjectDataAccess.CheckSubjectAssignment(personId, subject.SubjectID))
                    {
                        _userSubjectDataAccess.AssignSubjectToUser(personId, subject.SubjectID);
                        assignedSubjects.Add(subject);
                    }
                    else
                    {
                        // Already assigned, but still include in results
                        assignedSubjects.Add(subject);
                    }
                }

                return assignedSubjects;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error assigning subjects to user {personId}: {ex.Message}");
                throw;
            }
        }

        /// <summary>
        /// Removes a subject from a user.
        /// Deletes entry from UserSubjects table.
        /// </summary>
        /// <param name="personId">PersonID of user</param>
        /// <param name="subjectId">SubjectID to remove</param>
        /// <returns>True if removal successful, false if assignment didn't exist</returns>
        public bool RemoveSubjectFromUser(int personId, int subjectId)
        {
            try
            {
                if (personId <= 0)
                    throw new ArgumentException("PersonID must be greater than 0");

                if (subjectId <= 0)
                    throw new ArgumentException("SubjectID must be greater than 0");

                int rowsAffected = _userSubjectDataAccess.RemoveSubjectFromUser(personId, subjectId);
                return rowsAffected > 0;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error removing subject {subjectId} from user {personId}: {ex.Message}");
                throw;
            }
        }

        /// <summary>
        /// Removes a subject from a user using subject name.
        /// Handles case-insensitive subject lookup.
        /// </summary>
        /// <param name="personId">PersonID of user</param>
        /// <param name="subjectName">Name of subject to remove</param>
        /// <returns>True if removal successful, false if subject not found or not assigned</returns>
        public bool RemoveSubjectFromUserByName(int personId, string subjectName)
        {
            try
            {
                if (personId <= 0)
                    throw new ArgumentException("PersonID must be greater than 0");

                if (string.IsNullOrWhiteSpace(subjectName))
                    throw new ArgumentException("Subject name cannot be empty");

                // Find subject (case-insensitive)
                Subject subject = _subjectManager.FindSubjectCaseInsensitive(subjectName);
                if (subject == null)
                    return false;

                return RemoveSubjectFromUser(personId, subject.SubjectID);
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error removing subject '{subjectName}' from user {personId}: {ex.Message}");
                throw;
            }
        }

        // =====================================================================
        // Query Methods - Subject and User Retrieval
        // =====================================================================

        /// <summary>
        /// Gets all subjects assigned to a specific user.
        /// Returns Subject objects ordered by name.
        /// </summary>
        /// <param name="personId">PersonID to get subjects for</param>
        /// <returns>List of Subject objects for user</returns>
        public List<Subject> GetUserSubjects(int personId)
        {
            try
            {
                if (personId <= 0)
                    throw new ArgumentException("PersonID must be greater than 0");

                List<Subject> subjects = _userSubjectDataAccess.GetUserSubjects(personId);
                return subjects.OrderBy(s => s.SubjectName).ToList();
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error getting subjects for user {personId}: {ex.Message}");
                throw;
            }
        }



        /// <summary>
        /// Gets all users (Teachers/Students) assigned to a specific subject.
        /// Returns Person objects with their role information.
        /// </summary>
        /// <param name="subjectId">SubjectID to get users for</param>
        /// <returns>List of Person objects for subject</returns>
        public List<Person> GetUsersForSubject(int subjectId)
        {
            try
            {
                if (subjectId <= 0)
                    throw new ArgumentException("SubjectID must be greater than 0");

                List<Person> users = _userSubjectDataAccess.GetUsersForSubject(subjectId);
                return users.OrderBy(p => p.Name).ToList();
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error getting users for subject {subjectId}: {ex.Message}");
                throw;
            }
        }

        /// <summary>
        /// Gets all users for a subject using subject name.
        /// Handles case-insensitive subject lookup.
        /// </summary>
        /// <param name="subjectName">Name of subject</param>
        /// <returns>List of Person objects for subject</returns>
        public List<Person> GetUsersForSubjectByName(string subjectName)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(subjectName))
                    throw new ArgumentException("Subject name cannot be empty");

                // Find subject (case-insensitive)
                Subject subject = _subjectManager.FindSubjectCaseInsensitive(subjectName);
                if (subject == null)
                    return new List<Person>();

                return GetUsersForSubject(subject.SubjectID);
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error getting users for subject '{subjectName}': {ex.Message}");
                throw;
            }
        }

        /// <summary>
        /// Gets count of subjects assigned to a user.
        /// Useful for validation and display.
        /// </summary>
        /// <param name="personId">PersonID to count subjects for</param>
        /// <returns>Number of subjects assigned to user</returns>
        public int GetUserSubjectCount(int personId)
        {
            try
            {
                if (personId <= 0)
                    throw new ArgumentException("PersonID must be greater than 0");

                return _userSubjectDataAccess.GetUserSubjectCount(personId);
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error getting subject count for user {personId}: {ex.Message}");
                throw;
            }
        }

        /// <summary>
        /// Gets count of users assigned to a subject.
        /// Useful for display (e.g., "Mathematics: 5 users").
        /// </summary>
        /// <param name="subjectId">SubjectID to count users for</param>
        /// <returns>Number of users assigned to subject</returns>
        public int GetSubjectUserCount(int subjectId)
        {
            try
            {
                if (subjectId <= 0)
                    throw new ArgumentException("SubjectID must be greater than 0");

                return _userSubjectDataAccess.GetSubjectUserCount(subjectId);
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error getting user count for subject {subjectId}: {ex.Message}");
                throw;
            }
        }

        // =====================================================================
        // Update Methods - Replace Subject Assignments
        // =====================================================================

        /// <summary>
        /// Replaces all subjects for a user with a new list.
        /// Removes all current assignments and creates new ones.
        /// Useful for bulk subject updates.
        /// </summary>
        /// <param name="personId">PersonID to update</param>
        /// <param name="subjectNames">New list of subject names</param>
        /// <returns>List of assigned Subject objects</returns>
        public List<Subject> UpdateUserSubjects(int personId, List<string> subjectNames)
        {
            try
            {
                if (personId <= 0)
                    throw new ArgumentException("PersonID must be greater than 0");

                // Get current subjects
                List<Subject> currentSubjects = GetUserSubjects(personId);

                // Remove all current assignments
                foreach (var subject in currentSubjects)
                {
                    RemoveSubjectFromUser(personId, subject.SubjectID);
                }

                // Assign new subjects
                return AssignSubjectsToUser(personId, subjectNames);
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error updating subjects for user {personId}: {ex.Message}");
                throw;
            }
        }

        // =====================================================================
        // Validation Methods
        // =====================================================================

        /// <summary>
        /// Checks if a user has a specific subject assigned.
        /// Case-insensitive subject lookup.
        /// </summary>
        /// <param name="personId">PersonID to check</param>
        /// <param name="subjectName">Subject name to check for</param>
        /// <returns>True if user has subject assigned, false otherwise</returns>
        public bool UserHasSubject(int personId, string subjectName)
        {
            try
            {
                if (personId <= 0 || string.IsNullOrWhiteSpace(subjectName))
                    return false;

                List<Subject> userSubjects = GetUserSubjects(personId);
                return userSubjects.Any(s => s.IsSameAs(subjectName));
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error checking if user {personId} has subject '{subjectName}': {ex.Message}");
                throw;
            }
        }

        /// <summary>
        /// Validates that user has minimum required subjects.
        /// Teachers and Students need at least 1 subject.
        /// </summary>
        /// <param name="personId">PersonID to check</param>
        /// <returns>True if user has at least 1 subject, false otherwise</returns>
        public bool UserHasRequiredSubjects(int personId)
        {
            try
            {
                int subjectCount = GetUserSubjectCount(personId);
                return subjectCount >= 1;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error validating required subjects for user {personId}: {ex.Message}");
                throw;
            }
        }

        // =====================================================================
        // Display Methods - For UI/Console Output
        // =====================================================================

        /// <summary>
        /// Gets formatted string of user's subjects for display.
        /// Format: "Subject1, Subject2, Subject3"
        /// </summary>
        /// <param name="personId">PersonID to get subjects for</param>
        /// <returns>Comma-separated string of subject names</returns>
        public string GetFormattedUserSubjects(int personId)
        {
            try
            {
                List<Subject> subjects = GetUserSubjects(personId);
                return _subjectManager.FormatSubjectList(subjects);
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error formatting subjects for user {personId}: {ex.Message}");
                throw;
            }
        }

        /// <summary>
        /// Gets formatted subject list with IDs for user selection.
        /// Used when removing subjects from user.
        /// </summary>
        /// <param name="personId">PersonID to get subjects for</param>
        /// <returns>List of formatted strings like "1. Mathematics"</returns>
        public List<string> GetFormattedUserSubjectsWithIds(int personId)
        {
            try
            {
                List<Subject> subjects = GetUserSubjects(personId);
                return _subjectManager.FormatSubjectListWithIds(subjects);
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error formatting subjects with IDs for user {personId}: {ex.Message}");
                throw;
            }
        }
    }
}
