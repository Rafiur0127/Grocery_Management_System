using System;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;

namespace Grocery_Management_System
{
    /// <summary>
    /// Thin data-access layer.  All SQL is executed here so that:
    ///   • The connection string lives in one place (App.config).
    ///   • Every connection / command is disposed via using-blocks.
    ///   • Callers pass <see cref="SqlParameter"/> arrays to prevent SQL injection.
    /// </summary>
    internal static class Access
    {
        // Read once from App.config — never hard-coded, never duplicated.
        private static readonly string ConnectionString =
            ConfigurationManager.ConnectionStrings["GroceryDB"].ConnectionString;

        // ------------------------------------------------------------------ //
        //  Public API
        // ------------------------------------------------------------------ //

        /// <summary>
        /// Executes a SELECT query and returns the result as a <see cref="DataTable"/>.
        /// Returns <c>null</c> and logs to Debug output on failure.
        /// </summary>
        public static DataTable GetData(string query, params SqlParameter[] parameters)
        {
            try
            {
                using (SqlConnection con = new SqlConnection(ConnectionString))
                using (SqlCommand cmd = BuildCommand(query, con, parameters))
                {
                    con.Open();
                    DataTable dt = new DataTable();
                    using (SqlDataAdapter adapter = new SqlDataAdapter(cmd))
                        adapter.Fill(dt);
                    return dt;
                }
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"[Access.GetData] {ex.Message}");
                return null;
            }
        }

        /// <summary>
        /// Executes a scalar query (e.g. SELECT of a single binary column).
        /// Returns <c>null</c> on failure.
        /// </summary>
        public static object GetScalar(string query, params SqlParameter[] parameters)
        {
            try
            {
                using (SqlConnection con = new SqlConnection(ConnectionString))
                using (SqlCommand cmd = BuildCommand(query, con, parameters))
                {
                    con.Open();
                    object result = cmd.ExecuteScalar();
                    return result == DBNull.Value ? null : result;
                }
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"[Access.GetScalar] {ex.Message}");
                return null;
            }
        }

        /// <summary>
        /// Executes an INSERT / UPDATE / DELETE statement.
        /// Returns the number of rows affected, or -1 on failure.
        /// </summary>
        public static int ExecuteNonQuery(string query, params SqlParameter[] parameters)
        {
            try
            {
                using (SqlConnection con = new SqlConnection(ConnectionString))
                using (SqlCommand cmd = BuildCommand(query, con, parameters))
                {
                    con.Open();
                    return cmd.ExecuteNonQuery();
                }
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"[Access.ExecuteNonQuery] {ex.Message}");
                return -1;
            }
        }

        // ------------------------------------------------------------------ //
        //  Private helpers
        // ------------------------------------------------------------------ //

        private static SqlCommand BuildCommand(
            string query, SqlConnection con, SqlParameter[] parameters)
        {
            SqlCommand cmd = new SqlCommand(query, con);
            if (parameters != null)
                cmd.Parameters.AddRange(parameters);
            return cmd;
        }
    }
}
