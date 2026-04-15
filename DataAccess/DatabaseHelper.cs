using System;
using System.Data;
using Microsoft.Data.SqlClient;
using System.Configuration;
using Microsoft.Extensions.Configuration;

namespace EducationCentreSystem.DataAccess
{
    /// <summary>
    /// DatabaseHelper - Foundation of the Data Access Layer.
    /// Manages SQL Server connections and provides generic methods for executing queries.
    /// Handles all low-level database operations.
    /// Single Responsibility: Connection management and query execution.
    /// </summary>
    public static class DatabaseHelper
    {
        // =====================================================================
        // Connection String Management
        // =====================================================================

        /// <summary>
        /// Gets the database connection string from appsettings.json.
        /// Hardcoded fallback for development.
        /// Connection string: EducationCentreDB on localhost\SQLEXPRESS
        /// </summary>
        private static string GetConnectionString()
        {
            // Try to read from configuration file
            try
            {
                var config = new ConfigurationBuilder()
                    .AddJsonFile("appsettings.json", optional: false, reloadOnChange: true)
                    .Build();
                
                string connStr = config.GetConnectionString("DefaultConnection");
                if (!string.IsNullOrEmpty(connStr))
                    return connStr;
            }
            catch
            {
                // Fall back to hardcoded string if config fails
            }

            // Hardcoded fallback for .NET 10 development
            return "Data Source=localhost\\SQLEXPRESS;Initial Catalog=EducationCentreDB;Integrated Security=True;Persist Security Info=False;Pooling=False;MultipleActiveResultSets=False;Encrypt=True;TrustServerCertificate=True;Command Timeout=0";
        }

        /// <summary>
        /// Connection string property - Static initialization.
        /// </summary>
        public static string ConnectionString { get; } = GetConnectionString();

        // =====================================================================
        // Connection Management
        // =====================================================================

        /// <summary>
        /// Creates and returns a new SQL Server connection.
        /// Caller is responsible for disposing the connection.
        /// </summary>
        /// <returns>Open SqlConnection to EducationCentreDB</returns>
        /// <exception cref="Exception">Throws if connection cannot be opened</exception>
        public static SqlConnection GetConnection()
        {
            try
            {
                SqlConnection connection = new SqlConnection(ConnectionString);
                connection.Open();
                return connection;
            }
            catch (SqlException ex)
            {
                throw new Exception($"Database connection failed: {ex.Message}", ex);
            }
            catch (Exception ex)
            {
                throw new Exception($"Unexpected error connecting to database: {ex.Message}", ex);
            }
        }

        /// <summary>
        /// Tests if the database connection is working.
        /// Called during application startup to verify database is available.
        /// </summary>
        /// <returns>True if connection successful, False otherwise</returns>
        public static bool TestConnection()
        {
            try
            {
                using (SqlConnection conn = GetConnection())
                {
                    return conn.State == ConnectionState.Open;
                }
            }
            catch
            {
                return false;
            }
        }

        // =====================================================================
        // Query Execution Methods
        // =====================================================================

        /// <summary>
        /// Executes a SELECT query and returns a DataTable.
        /// Generic method for all SELECT operations.
        /// </summary>
        /// <param name="query">SQL SELECT query</param>
        /// <param name="parameters">Optional SqlParameters for parameterized query</param>
        /// <returns>DataTable with query results</returns>
        public static DataTable ExecuteQuery(string query, SqlParameter[] parameters = null)
        {
            try
            {
                using (SqlConnection conn = GetConnection())
                {
                    using (SqlCommand cmd = new SqlCommand(query, conn))
                    {
                        cmd.CommandTimeout = 30;
                        
                        if (parameters != null && parameters.Length > 0)
                        {
                            cmd.Parameters.AddRange(parameters);
                        }

                        using (SqlDataAdapter adapter = new SqlDataAdapter(cmd))
                        {
                            DataTable dt = new DataTable();
                            adapter.Fill(dt);
                            return dt;
                        }
                    }
                }
            }
            catch (SqlException ex)
            {
                Console.WriteLine($"SQL Error in ExecuteQuery: {ex.Message}");
                throw;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error in ExecuteQuery: {ex.Message}");
                throw;
            }
        }

        /// <summary>
        /// Executes an INSERT, UPDATE, or DELETE query.
        /// Returns the number of rows affected.
        /// </summary>
        /// <param name="query">SQL INSERT/UPDATE/DELETE query</param>
        /// <param name="parameters">Optional SqlParameters for parameterized query</param>
        /// <returns>Number of rows affected</returns>
        public static int ExecuteNonQuery(string query, SqlParameter[] parameters = null)
        {
            try
            {
                using (SqlConnection conn = GetConnection())
                {
                    using (SqlCommand cmd = new SqlCommand(query, conn))
                    {
                        cmd.CommandTimeout = 30;

                        if (parameters != null && parameters.Length > 0)
                        {
                            cmd.Parameters.AddRange(parameters);
                        }

                        return cmd.ExecuteNonQuery();
                    }
                }
            }
            catch (SqlException ex)
            {
                Console.WriteLine($"SQL Error in ExecuteNonQuery: {ex.Message}");
                throw;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error in ExecuteNonQuery: {ex.Message}");
                throw;
            }
        }

        /// <summary>
        /// Executes a query that returns a single value (scalar).
        /// Used for COUNT, SUM, MAX, MIN queries and identity retrieval.
        /// Generic method - works with any return type.
        /// </summary>
        /// <typeparam name="T">Expected return type (int, string, decimal, etc.)</typeparam>
        /// <param name="query">SQL query returning single value</param>
        /// <param name="parameters">Optional SqlParameters</param>
        /// <returns>Single value of type T, or default if NULL</returns>
        public static T ExecuteScalar<T>(string query, SqlParameter[] parameters = null)
        {
            try
            {
                using (SqlConnection conn = GetConnection())
                {
                    using (SqlCommand cmd = new SqlCommand(query, conn))
                    {
                        cmd.CommandTimeout = 30;

                        if (parameters != null && parameters.Length > 0)
                        {
                            cmd.Parameters.AddRange(parameters);
                        }

                        object result = cmd.ExecuteScalar();

                        if (result == null || result == DBNull.Value)
                        {
                            return default(T);
                        }

                        // Convert result to expected type
                        if (typeof(T) == typeof(int))
                            return (T)(object)Convert.ToInt32(result);
                        else if (typeof(T) == typeof(decimal))
                            return (T)(object)Convert.ToDecimal(result);
                        else if (typeof(T) == typeof(string))
                            return (T)(object)result.ToString();
                        else if (typeof(T) == typeof(double))
                            return (T)(object)Convert.ToDouble(result);
                        else
                            return (T)Convert.ChangeType(result, typeof(T));
                    }
                }
            }
            catch (SqlException ex)
            {
                Console.WriteLine($"SQL Error in ExecuteScalar: {ex.Message}");
                throw;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error in ExecuteScalar: {ex.Message}");
                throw;
            }
        }

        /// <summary>
        /// Executes a stored procedure.
        /// Used to call database stored procedures.
        /// </summary>
        /// <param name="procedureName">Name of the stored procedure (e.g., "sp_AddTeacher")</param>
        /// <param name="parameters">Output and input parameters for the procedure</param>
        /// <returns>Dictionary of output parameter values</returns>
        public static Dictionary<string, object> ExecuteProcedure(string procedureName, SqlParameter[] parameters = null)
        {
            try
            {
                Dictionary<string, object> outputParams = new Dictionary<string, object>();

                using (SqlConnection conn = GetConnection())
                {
                    using (SqlCommand cmd = new SqlCommand(procedureName, conn))
                    {
                        cmd.CommandType = CommandType.StoredProcedure;
                        cmd.CommandTimeout = 30;

                        if (parameters != null && parameters.Length > 0)
                        {
                            cmd.Parameters.AddRange(parameters);
                        }

                        cmd.ExecuteNonQuery();

                        // Collect output parameter values
                        foreach (SqlParameter param in cmd.Parameters)
                        {
                            if (param.Direction == ParameterDirection.Output)
                            {
                                outputParams[param.ParameterName] = param.Value ?? DBNull.Value;
                            }
                        }

                        return outputParams;
                    }
                }
            }
            catch (SqlException ex)
            {
                Console.WriteLine($"SQL Error in ExecuteProcedure '{procedureName}': {ex.Message}");
                throw;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error in ExecuteProcedure '{procedureName}': {ex.Message}");
                throw;
            }
        }

        // =====================================================================
        // Utility Methods
        // =====================================================================

        /// <summary>
        /// Creates a parameterized SQL parameter for safe query execution.
        /// Prevents SQL injection attacks.
        /// </summary>
        /// <param name="paramName">Parameter name (e.g., "@PersonID")</param>
        /// <param name="value">Parameter value</param>
        /// <returns>SqlParameter ready for query execution</returns>
        public static SqlParameter CreateParameter(string paramName, object value)
        {
            return new SqlParameter(paramName, value ?? DBNull.Value);
        }

        /// <summary>
        /// Creates an output parameter for stored procedure calls.
        /// </summary>
        /// <param name="paramName">Parameter name</param>
        /// <param name="sqlType">SqlDbType of the parameter</param>
        /// <returns>SqlParameter configured for output</returns>
        public static SqlParameter CreateOutputParameter(string paramName, SqlDbType sqlType)
        {
            SqlParameter param = new SqlParameter(paramName, sqlType);
            param.Direction = ParameterDirection.Output;
            return param;
        }
    }
}
