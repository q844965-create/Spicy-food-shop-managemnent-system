using MySql.Data.MySqlClient;
using System;
using System.Configuration;

namespace nawab_sweets.Data
{
    internal class DatabaseHandler
    {
        private const string ConnectionStringName = "NawabSweetsDb";

        public static MySqlConnection Create()
        {
            string connString = BuildFromEnvironment() ?? BuildFromConfig();

            if (string.IsNullOrWhiteSpace(connString))
                throw new ConfigurationErrorsException(
                    "No database connection configured. Set DB_HOST, DB_USER, DB_PASSWORD " +
                    "environment variables or add a connection string in App.config.");

            return new MySqlConnection(connString);
        }

      
        private static string BuildFromEnvironment()
        {
            string host = Environment.GetEnvironmentVariable("DB_HOST");
            string user = Environment.GetEnvironmentVariable("DB_USER");
            string password = Environment.GetEnvironmentVariable("DB_PASSWORD");
            string database = Environment.GetEnvironmentVariable("DB_NAME") ?? "nawab_sweets";

            if (string.IsNullOrWhiteSpace(host) ||
                string.IsNullOrWhiteSpace(user) ||
                string.IsNullOrWhiteSpace(password))
                return null;

            return $"server={host};database={database};user={user};password={password};";
        }


        private static string BuildFromConfig()
        {
            return ConfigurationManager
                .ConnectionStrings[ConnectionStringName]?
                .ConnectionString;
        }
    }
}
