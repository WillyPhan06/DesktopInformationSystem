using System;
using System.Collections.Generic;
using System.Data;
using Microsoft.Data.SqlClient;
using EducationCentreSystem.Models;

namespace EducationCentreSystem.DataAccess
{
    /// <summary>
    /// PersonDataAccess - Data Access for Person management.
    /// Handles all database operations related to the Person table.
    /// Base class for all user types (Teacher, Admin, Student).
    /// Single Responsibility: CRUD operations for Person table only.
    /// </summary>
    public class PersonDataAccess
    {
        // =====================================================================
        // Query Constants
        // =====================================================================

        private const string GET_ALL_PEOPLE_QUERY = "SELECT PersonID, Name, Telephone, Email, Role, CreatedDate, ModifiedDate FROM dbo.Person ORDER BY PersonID ASC";
        private const string GET_PERSON_BY_ID_QUERY = "SELECT PersonID, Name, Telephone, Email, Role, CreatedDate, ModifiedDate FROM dbo.Person WHERE PersonID = @PersonID";
        private const string GET_PEOPLE_BY_ROLE_QUERY = "SELECT PersonID, Name, Telephone, Email, Role, CreatedDate, ModifiedDate FROM dbo.Person WHERE Role = @Role ORDER BY Name ASC";
        private const string ADD_PERSON_QUERY = "INSERT INTO dbo.Person (Name, Telephone, Email, Role) VALUES (@Name, @Telephone, @Email, @Role); SELECT SCOPE_IDENTITY();";
        private const string UPDATE_PERSON_QUERY = "UPDATE dbo.Person SET Name = @Name, Telephone = @Telephone, Email = @Email, ModifiedDate = GETDATE() WHERE PersonID = @PersonID";
        private const string DELETE_PERSON_QUERY = "DELETE FROM dbo.Person WHERE PersonID = @PersonID";
        private const string CHECK_EMAIL_EXISTS_QUERY = "SELECT COUNT(*) FROM dbo.Person WHERE LOWER(Email) = LOWER(@Email) AND PersonID != @PersonID";
        private const string CHECK_EMAIL_EXISTS_NEW_QUERY = "SELECT COUNT(*) FROM dbo.Person WHERE LOWER(Email) = LOWER(@Email)";

        // =====================================================================
        // CRUD Operations
        // =====================================================================

        /// <summary>
        /// Gets all people from the database.
        /// Returns all users regardless of role (Teacher, Admin, Student).
        /// Note: Does not load role-specific data (subjects, salary, etc.).
        /// Use role-specific data access classes for that.
        /// </summary>
        /// <returns>List of all Person objects</returns>
        public List<Person> GetAllPeople()
        {
            List<Person> people = new List<Person>();

            try
            {
                DataTable dt = DatabaseHelper.ExecuteQuery(GET_ALL_PEOPLE_QUERY);

                foreach (DataRow row in dt.Rows)
                {
                    people.Add(MapDataRowToPerson(row));
                }

                return people;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error retrieving all people: {ex.Message}");
                throw;
            }
        }

        /// <summary>
        /// Gets a specific person by PersonID.
        /// </summary>
        /// <param name="personId">PersonID to retrieve</param>
        /// <returns>Person object if found, null if not found</returns>
        public Person GetPersonById(int personId)
        {
            try
            {
                if (personId <= 0)
                    throw new ArgumentException("PersonID must be greater than 0");

                SqlParameter[] parameters = new[]
                {
                    DatabaseHelper.CreateParameter("@PersonID", personId)
                };

                DataTable dt = DatabaseHelper.ExecuteQuery(GET_PERSON_BY_ID_QUERY, parameters);

                if (dt.Rows.Count > 0)
                {
                    return MapDataRowToPerson(dt.Rows[0]);
                }

                return null;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error retrieving person with ID {personId}: {ex.Message}");
                throw;
            }
        }

        /// <summary>
        /// Gets all people with a specific role.
        /// Used to filter people by role (Teacher, Admin, or Student).
        /// </summary>
        /// <param name="role">Role to filter by: "Teacher", "Admin", or "Student"</param>
        /// <returns>List of Person objects with matching role</returns>
        public List<Person> GetPeopleByRole(string role)
        {
            List<Person> people = new List<Person>();

            try
            {
                if (string.IsNullOrWhiteSpace(role))
                    throw new ArgumentException("Role cannot be empty");

                // Validate role
                if (role != "Teacher" && role != "Admin" && role != "Student")
                    throw new ArgumentException("Role must be 'Teacher', 'Admin', or 'Student'");

                SqlParameter[] parameters = new[]
                {
                    DatabaseHelper.CreateParameter("@Role", role)
                };

                DataTable dt = DatabaseHelper.ExecuteQuery(GET_PEOPLE_BY_ROLE_QUERY, parameters);

                foreach (DataRow row in dt.Rows)
                {
                    people.Add(MapDataRowToPerson(row));
                }

                return people;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error retrieving people by role '{role}': {ex.Message}");
                throw;
            }
        }

        /// <summary>
        /// Adds a new person to the database.
        /// Returns the newly created PersonID.
        /// Note: Does not add role-specific data (use TeacherDataAccess, AdminDataAccess, etc.).
        /// </summary>
        /// <param name="person">Person object to add</param>
        /// <returns>PersonID of newly created person</returns>
        public int AddPerson(Person person)
        {
            try
            {
                if (person == null)
                    throw new ArgumentNullException(nameof(person));

                if (!ValidatePerson(person))
                    throw new ArgumentException("Person data is invalid");

                // Check for duplicate email
                if (EmailExists(person.Email))
                    throw new Exception($"Email '{person.Email}' already exists in the database");

                SqlParameter[] parameters = new[]
                {
                    DatabaseHelper.CreateParameter("@Name", person.Name),
                    DatabaseHelper.CreateParameter("@Telephone", person.Telephone),
                    DatabaseHelper.CreateParameter("@Email", person.Email),
                    DatabaseHelper.CreateParameter("@Role", person.Role)
                };

                int newPersonId = (int)DatabaseHelper.ExecuteScalar<int>(ADD_PERSON_QUERY, parameters);
                return newPersonId;
            }
            catch (SqlException ex) when (ex.Number == 2601 || ex.Number == 2627) // Unique constraint violation
            {
                throw new Exception($"Email '{person.Email}' already exists in the database", ex);
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error adding person '{person.Name}': {ex.Message}");
                throw;
            }
        }

        /// <summary>
        /// Updates an existing person's information.
        /// Updates common fields: Name, Telephone, Email.
        /// Role-specific data should be updated through role-specific data access classes.
        /// </summary>
        /// <param name="person">Person object with updated values</param>
        /// <returns>Number of rows affected (should be 1)</returns>
        public int UpdatePerson(Person person)
        {
            try
            {
                if (person == null)
                    throw new ArgumentNullException(nameof(person));

                if (person.PersonID <= 0)
                    throw new ArgumentException("PersonID must be greater than 0");

                if (!ValidatePerson(person))
                    throw new ArgumentException("Person data is invalid");

                // Check for duplicate email (excluding current person)
                if (EmailExistsForOtherPerson(person.Email, person.PersonID))
                    throw new Exception($"Email '{person.Email}' is already used by another person");

                SqlParameter[] parameters = new[]
                {
                    DatabaseHelper.CreateParameter("@Name", person.Name),
                    DatabaseHelper.CreateParameter("@Telephone", person.Telephone),
                    DatabaseHelper.CreateParameter("@Email", person.Email),
                    DatabaseHelper.CreateParameter("@PersonID", person.PersonID)
                };

                return DatabaseHelper.ExecuteNonQuery(UPDATE_PERSON_QUERY, parameters);
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error updating person {person.PersonID}: {ex.Message}");
                throw;
            }
        }

        /// <summary>
        /// Deletes a person from the database.
        /// Note: Database CASCADE DELETE automatically removes:
        /// - Teacher/Admin/Student record
        /// - All UserSubjects assignments
        /// </summary>
        /// <param name="personId">PersonID to delete</param>
        /// <returns>Number of rows affected</returns>
        public int DeletePerson(int personId)
        {
            try
            {
                if (personId <= 0)
                    throw new ArgumentException("PersonID must be greater than 0");

                SqlParameter[] parameters = new[]
                {
                    DatabaseHelper.CreateParameter("@PersonID", personId)
                };

                return DatabaseHelper.ExecuteNonQuery(DELETE_PERSON_QUERY, parameters);
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error deleting person {personId}: {ex.Message}");
                throw;
            }
        }

        // =====================================================================
        // Utility Methods
        // =====================================================================

        /// <summary>
        /// Checks if an email already exists in the database (case-insensitive).
        /// Used for duplicate detection when adding new people.
        /// </summary>
        /// <param name="email">Email to check</param>
        /// <returns>True if email exists, false otherwise</returns>
        public bool EmailExists(string email)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(email))
                    return false;

                SqlParameter[] parameters = new[]
                {
                    DatabaseHelper.CreateParameter("@Email", email.Trim())
                };

                int count = DatabaseHelper.ExecuteScalar<int>(CHECK_EMAIL_EXISTS_NEW_QUERY, parameters);
                return count > 0;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error checking email existence for '{email}': {ex.Message}");
                throw;
            }
        }

        /// <summary>
        /// Checks if an email exists for a different person.
        /// Used during updates to allow person to keep their own email but prevent duplicates.
        /// </summary>
        /// <param name="email">Email to check</param>
        /// <param name="excludePersonId">PersonID to exclude from check</param>
        /// <returns>True if email exists for different person, false otherwise</returns>
        public bool EmailExistsForOtherPerson(string email, int excludePersonId)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(email))
                    return false;

                SqlParameter[] parameters = new[]
                {
                    DatabaseHelper.CreateParameter("@Email", email.Trim()),
                    DatabaseHelper.CreateParameter("@PersonID", excludePersonId)
                };

                int count = DatabaseHelper.ExecuteScalar<int>(CHECK_EMAIL_EXISTS_QUERY, parameters);
                return count > 0;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error checking email for other person: {ex.Message}");
                throw;
            }
        }

        /// <summary>
        /// Validates person data before database operations.
        /// Checks for required fields and valid values.
        /// </summary>
        /// <param name="person">Person to validate</param>
        /// <returns>True if valid, false if invalid</returns>
        public bool ValidatePerson(Person person)
        {
            if (person == null)
                return false;

            // Check required fields
            if (string.IsNullOrWhiteSpace(person.Name) || person.Name.Length > 100)
                return false;

            if (string.IsNullOrWhiteSpace(person.Telephone) || person.Telephone.Length > 20)
                return false;

            if (string.IsNullOrWhiteSpace(person.Email) || person.Email.Length > 100)
                return false;

            if (string.IsNullOrWhiteSpace(person.Role))
                return false;

            // Validate role
            if (person.Role != "Teacher" && person.Role != "Admin" && person.Role != "Student")
                return false;

            return true;
        }

        // =====================================================================
        // Data Mapping
        // =====================================================================

        /// <summary>
        /// Maps a DataRow from database query to a Person object.
        /// Private helper method used by all query methods.
        /// Note: Creates base Person object, not specialized Teacher/Admin/Student.
        /// Use role-specific data access to load complete role data.
        /// </summary>
        private Person MapDataRowToPerson(DataRow row)
        {
            return new Person(
                personId: (int)row["PersonID"],
                name: row["Name"].ToString(),
                telephone: row["Telephone"].ToString(),
                email: row["Email"].ToString(),
                role: row["Role"].ToString(),
                createdDate: (DateTime)row["CreatedDate"],
                modifiedDate: (DateTime)row["ModifiedDate"]
            );
        }
    }
}
