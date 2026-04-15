using System;
using System.Collections.Generic;
using System.Linq;
using EducationCentreSystem.DataAccess;
using EducationCentreSystem.Models;

namespace EducationCentreSystem.Business
{
    /// <summary>
    /// SubjectManager - Business logic for Subject management.
    /// Orchestrates SubjectDataAccess calls with validation and business rules.
    /// Implements case-insensitive subject handling.
    /// Prevents duplicate subjects from being created.
    /// Single Responsibility: Subject management business logic.
    /// </summary>
    public class SubjectManager
    {
        // =====================================================================
        // Dependencies - Data Access Layer
        // =====================================================================

        private readonly SubjectDataAccess _subjectDataAccess;

        /// <summary>
        /// Constructor - Injects SubjectDataAccess dependency.
        /// </summary>
        public SubjectManager()
        {
            _subjectDataAccess = new SubjectDataAccess();
        }

        // =====================================================================
        // Public Methods - Subject Management
        // =====================================================================

        /// <summary>
        /// Gets all subjects from the database.
        /// Sorted alphabetically by subject name.
        /// </summary>
        /// <returns>List of all Subject objects</returns>
        public List<Subject> GetAllSubjects()
        {
            try
            {
                List<Subject> subjects = _subjectDataAccess.GetAllSubjects();
                return subjects.OrderBy(s => s.SubjectName).ToList();
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error getting all subjects: {ex.Message}");
                throw;
            }
        }

        /// <summary>
        /// Gets a subject by ID.
        /// </summary>
        /// <param name="subjectId">SubjectID to retrieve</param>
        /// <returns>Subject object or null if not found</returns>
        public Subject GetSubjectById(int subjectId)
        {
            try
            {
                if (subjectId <= 0)
                    throw new ArgumentException("SubjectID must be greater than 0");

                return _subjectDataAccess.GetSubjectById(subjectId);
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error getting subject by ID {subjectId}: {ex.Message}");
                throw;
            }
        }

        /// <summary>
        /// Gets a subject by name - CASE-INSENSITIVE.
        /// "Mathematics" = "mathematics" = "MATHEMATICS".
        /// Uses database case-insensitive collation + code-level LOWER() comparison.
        /// </summary>
        /// <param name="subjectName">Name of subject to find</param>
        /// <returns>Subject object (preserves original casing from database) or null if not found</returns>
        public Subject GetSubjectByName(string subjectName)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(subjectName))
                    return null;

                return _subjectDataAccess.GetSubjectByName(subjectName.Trim());
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error getting subject by name '{subjectName}': {ex.Message}");
                throw;
            }
        }

        /// <summary>
        /// Adds a new subject to the database.
        /// Validates subject name and prevents duplicates (case-insensitive).
        /// Formats subject name for consistent storage (Title Case).
        /// </summary>
        /// <param name="subjectName">Name of subject to add</param>
        /// <returns>Newly created Subject object with SubjectID</returns>
        /// <exception cref="Exception">Throws if validation fails or subject already exists</exception>
        public Subject AddSubject(string subjectName)
        {
            try
            {
                // Validate subject name
                var validationResult = ValidationHelper.ValidateSubjectName(subjectName);
                if (!validationResult.IsValid)
                    throw new ArgumentException(validationResult.ErrorMessage);

                // Format subject name (Title Case)
                subjectName = ValidationHelper.FormatSubjectName(subjectName);

                // Check if subject exists (case-insensitive)
                Subject existing = GetSubjectByName(subjectName);
                if (existing != null)
                    throw new Exception($"Subject '{subjectName}' already exists in the database (case-insensitive check)");

                // Add to database
                int newSubjectId = _subjectDataAccess.AddSubject(subjectName);
                
                // Return newly created subject
                return GetSubjectById(newSubjectId);
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error adding subject '{subjectName}': {ex.Message}");
                throw;
            }
        }

        /// <summary>
        /// Gets or creates a subject by name.
        /// If subject exists (case-insensitive), returns existing subject.
        /// If not found, creates new subject and returns it.
        /// Prevents duplicate subjects.
        /// </summary>
        /// <param name="subjectName">Name of subject</param>
        /// <returns>Existing or newly created Subject object</returns>
        public Subject GetOrCreateSubject(string subjectName)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(subjectName))
                    throw new ArgumentException("Subject name cannot be empty");

                // Try to get existing subject (case-insensitive)
                Subject existing = GetSubjectByName(subjectName);
                if (existing != null)
                    return existing;

                // Subject doesn't exist, create it
                return AddSubject(subjectName);
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error in GetOrCreateSubject for '{subjectName}': {ex.Message}");
                throw;
            }
        }

        /// <summary>
        /// Deletes a subject from the database.
        /// Database CASCADE DELETE automatically removes all UserSubjects assignments.
        /// </summary>
        /// <param name="subjectId">SubjectID to delete</param>
        /// <returns>True if deletion successful, false if subject not found</returns>
        public bool DeleteSubject(int subjectId)
        {
            try
            {
                if (subjectId <= 0)
                    throw new ArgumentException("SubjectID must be greater than 0");

                // Verify subject exists
                Subject subject = GetSubjectById(subjectId);
                if (subject == null)
                    return false;

                // Delete subject (CASCADE DELETE handles UserSubjects automatically)
                int rowsAffected = _subjectDataAccess.DeleteSubject(subjectId);
                return rowsAffected > 0;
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
        /// Validates that new name is valid and doesn't create a duplicate.
        /// </summary>
        /// <param name="subjectId">SubjectID to update</param>
        /// <param name="newSubjectName">New subject name</param>
        /// <returns>True if update successful, false if subject not found</returns>
        /// <exception cref="Exception">Throws if validation fails</exception>
        public bool UpdateSubject(int subjectId, string newSubjectName)
        {
            try
            {
                if (subjectId <= 0)
                    throw new ArgumentException("SubjectID must be greater than 0");

                // Validate new subject name
                var validationResult = ValidationHelper.ValidateSubjectName(newSubjectName);
                if (!validationResult.IsValid)
                    throw new ArgumentException(validationResult.ErrorMessage);

                // Format subject name (Title Case)
                newSubjectName = ValidationHelper.FormatSubjectName(newSubjectName);

                // Verify subject exists
                Subject existing = GetSubjectById(subjectId);
                if (existing == null)
                    return false;

                // Check that new name is different (case-insensitive)
                if (existing.SubjectName.Equals(newSubjectName, StringComparison.OrdinalIgnoreCase))
                    throw new ArgumentException($"New subject name is the same as current name: '{existing.SubjectName}'");

                // Check for duplicate (another subject with the new name)
                if (SubjectExists(newSubjectName))
                    throw new ArgumentException($"Subject '{newSubjectName}' already exists in the database");

                // Update subject
                int rowsAffected = _subjectDataAccess.UpdateSubject(subjectId, newSubjectName);
                return rowsAffected > 0;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error updating subject {subjectId}: {ex.Message}");
                throw;
            }
        }


        // =====================================================================
        // Utility Methods - Subject Queries and Searches
        // =====================================================================

        /// <summary>
        /// Searches for subjects matching a search term.
        /// Case-insensitive search.
        /// Partial name matching (e.g., "Math" finds "Mathematics").
        /// </summary>
        /// <param name="searchTerm">Term to search for (can be partial name)</param>
        /// <returns>List of matching subjects sorted by name</returns>
        public List<Subject> SearchSubjects(string searchTerm)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(searchTerm))
                    return GetAllSubjects();

                List<Subject> results = _subjectDataAccess.SearchSubjects(searchTerm.Trim());
                return results.OrderBy(s => s.SubjectName).ToList();
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error searching subjects for '{searchTerm}': {ex.Message}");
                throw;
            }
        }

        /// <summary>
        /// Checks if a subject exists by name (case-insensitive).
        /// Used to prevent duplicate subject creation.
        /// </summary>
        /// <param name="subjectName">Name to check</param>
        /// <returns>True if subject exists, false otherwise</returns>
        public bool SubjectExists(string subjectName)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(subjectName))
                    return false;

                return _subjectDataAccess.SubjectExists(subjectName);
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error checking subject existence for '{subjectName}': {ex.Message}");
                throw;
            }
        }

        /// <summary>
        /// Gets count of subjects in database.
        /// Useful for validation and UI display.
        /// </summary>
        /// <returns>Number of subjects</returns>
        public int GetSubjectCount()
        {
            try
            {
                return GetAllSubjects().Count;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error getting subject count: {ex.Message}");
                throw;
            }
        }

        // =====================================================================
        // Case-Insensitive Subject Handling
        // =====================================================================

        /// <summary>
        /// Finds subject by name with case-insensitive comparison.
        /// Used internally and by UserSubjectManager for subject assignment.
        /// Demonstrates case-insensitive subject comparison.
        /// </summary>
        /// <param name="subjectName">Name to search for</param>
        /// <returns>Subject if found (case-insensitive), null otherwise</returns>
        public Subject FindSubjectCaseInsensitive(string subjectName)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(subjectName))
                    return null;

                // Use database case-insensitive lookup
                return GetSubjectByName(subjectName.Trim());
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error finding subject case-insensitive: {ex.Message}");
                throw;
            }
        }

        /// <summary>
        /// Validates multiple subject names for a user.
        /// Ensures no duplicate subject names provided (case-insensitive).
        /// </summary>
        /// <param name="subjectNames">List of subject names to validate</param>
        /// <returns>Validation result with error message if invalid</returns>
        public ValidationHelper.ValidationResult ValidateSubjectList(List<string> subjectNames)
        {
            if (subjectNames == null || subjectNames.Count == 0)
                return ValidationHelper.ValidationResult.Failure("Subject list cannot be empty");

            // Check for duplicates (case-insensitive)
            var normalizedNames = subjectNames.Select(s => s.Trim().ToLower()).ToList();
            var uniqueNames = normalizedNames.Distinct().ToList();

            if (uniqueNames.Count < normalizedNames.Count)
                return ValidationHelper.ValidationResult.Failure("Duplicate subjects detected (case-insensitive comparison)");

            // Validate each subject name
            foreach (var subjectName in subjectNames)
            {
                var validationResult = ValidationHelper.ValidateSubjectName(subjectName);
                if (!validationResult.IsValid)
                    return validationResult;
            }

            return ValidationHelper.ValidationResult.Success();
        }

        // =====================================================================
        // Display Methods - For UI/Console Output
        // =====================================================================

        /// <summary>
        /// Gets a formatted string of all subjects for display.
        /// Format: "Subject1, Subject2, Subject3"
        /// Used when displaying user's subjects in a list.
        /// </summary>
        /// <param name="subjects">List of Subject objects</param>
        /// <returns>Comma-separated string of subject names</returns>
        public string FormatSubjectList(List<Subject> subjects)
        {
            if (subjects == null || subjects.Count == 0)
                return "No subjects assigned";

            return string.Join(", ", subjects.Select(s => s.SubjectName));
        }

        /// <summary>
        /// Gets formatted subject list with IDs for selection menu.
        /// Used in subject selection UI.
        /// </summary>
        /// <param name="subjects">List of Subject objects</param>
        /// <returns>List of formatted strings like "1. Mathematics"</returns>
        public List<string> FormatSubjectListWithIds(List<Subject> subjects)
        {
            if (subjects == null || subjects.Count == 0)
                return new List<string>();

            return subjects.Select((s, index) => $"{index + 1}. {s.SubjectName}").ToList();
        }
    }
}
