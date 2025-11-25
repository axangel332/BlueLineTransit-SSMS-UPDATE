using System;
using System.Data;
using System.Data.SqlClient;
using System.Threading.Tasks;



namespace BlueLineTransit_FinalProject.Services
{
    public static class SqlServerConnectionService
    {
        // Connection object
        public static SqlConnection? Connection;

        // Command object
        public static SqlCommand? Command;

        // Connection string - replace with your server name
        private static readonly string ConnectionString =
            @"Server=DESKTOP-103J5BQ\SQLEXPRESS;Database=DB_IT13;Trusted_Connection=True;";

        /// <summary>
        /// Open SQL Server connection
        /// </summary>
        public static void Connect()
        {
            try
            {
                Connection = new SqlConnection(ConnectionString);
                Connection.Open();
                Console.WriteLine("SQL Server connection opened successfully.");
            }
            catch (SqlException ex)
            {
                Console.WriteLine("Database connection failed: " + ex.Message);
            }
        }

        /// <summary>
        /// Close SQL Server connection
        /// </summary>
        public static void Disconnect()
        {
            try
            {
                if (Connection != null && Connection.State == ConnectionState.Open)
                {
                    Connection.Close();
                    Console.WriteLine("SQL Server connection closed.");
                }
            }
            catch (SqlException ex)
            {
                Console.WriteLine("Error closing connection: " + ex.Message);
            }
        }

        /// <summary>
        /// Create a SqlCommand object
        /// </summary>
        public static SqlCommand CreateCommand(string query)
        {
            if (Connection == null || Connection.State != ConnectionState.Open)
            {
                Connect();
            }

            Command = new SqlCommand(query, Connection);
            return Command;
        }

        /// <summary>
        /// Execute a query without returning results (INSERT, UPDATE, DELETE)
        /// </summary>
        public static async Task ExecuteNonQueryAsync(string query)
        {
            try
            {
                var cmd = CreateCommand(query);
                await cmd.ExecuteNonQueryAsync();
            }
            catch (SqlException ex)
            {
                Console.WriteLine("Query execution failed: " + ex.Message);
            }
        }

        /// <summary>
        /// Execute a query and return a DataTable (SELECT)
        /// </summary>
        public static async Task<DataTable> ExecuteQueryAsync(string query)
        {
            var dt = new DataTable();
            try
            {
                var cmd = CreateCommand(query);
                using var reader = await cmd.ExecuteReaderAsync();
                dt.Load(reader);
            }
            catch (SqlException ex)
            {
                Console.WriteLine("Query execution failed: " + ex.Message);
            }

            return dt;
        }
    }
}
